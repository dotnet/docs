Imports System.Buffers
Imports System.Net.Sockets
Imports System.Runtime.CompilerServices
Imports System.Threading

' <PreferTokenAwareApis>
Public Module StreamExamples
    Public Async Function ReadOnceAsync(
        stream As NetworkStream,
        buffer As Byte(),
        cancellationToken As CancellationToken) As Task(Of Integer)

        Return Await stream.ReadAsync(
            buffer.AsMemory(0, buffer.Length),
            cancellationToken)
    End Function
End Module
' </PreferTokenAwareApis>

' <WithCancellation>
Public Module TaskCancellationExtensions
    <Extension()>
    Public Async Function WithCancellation(Of T)(
        operationTask As Task(Of T),
        cancellationToken As CancellationToken) As Task(Of T)

        If operationTask.IsCompleted Then
            Return Await operationTask
        End If

        Dim cancellationTaskSource =
            New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)

        Using registration = cancellationToken.Register(
            Sub(state)
                DirectCast(state, TaskCompletionSource(Of Boolean)).TrySetResult(True)
            End Sub,
            cancellationTaskSource)

            Dim completed = Await Task.WhenAny(operationTask, cancellationTaskSource.Task)

            If completed IsNot operationTask Then
                Throw New OperationCanceledException(cancellationToken)
            End If
        End Using

        Return Await operationTask
    End Function
End Module
' </WithCancellation>

' <CancelBoth>
Public Module CancelBothDemo
    Public Async Function FetchDataAsync(cancellationToken As CancellationToken) As Task(Of String)
        Await Task.Delay(500, cancellationToken)
        Return "payload"
    End Function

    Public Async Function RunAsync() As Task
        Using cts = New CancellationTokenSource()
            cts.CancelAfter(100)

            Try
                Dim payload = Await FetchDataAsync(cts.Token).WaitAsync(cts.Token)
                Console.WriteLine(payload)
            Catch ex As OperationCanceledException
                Console.WriteLine("Canceled operation and wait.")
            End Try
        End Using
    End Function
End Module
' </CancelBoth>

' <ObserveLateFault>
Public Module ObserveLateFaultDemo
    Private Async Function FaultLaterAsync() As Task(Of Integer)
        Await Task.Delay(250)
        Throw New InvalidOperationException("Background operation failed.")
    End Function

    Public Async Function RunAsync() As Task
        Dim operation As Task(Of Integer) = FaultLaterAsync()

        Using cts = New CancellationTokenSource(50)
            Try
                Await operation.WaitAsync(cts.Token)
            Catch ex As OperationCanceledException
                Console.WriteLine("Stopped waiting; operation still running.")
            End Try
        End Using

        Dim observed = operation.ContinueWith(
            Sub(t)
                Dim [error] = t.Exception
                If [error] IsNot Nothing Then
                    Console.WriteLine($"Observed late fault: {[error].InnerException.Message}")
                End If
            End Sub,
            TaskScheduler.Default)

        Await observed
    End Function
End Module
' </ObserveLateFault>

' <PooledBuffer>
Public Module PooledBufferDemo
    Private Async Function FillAsync(destination As Memory(Of Byte), delayMilliseconds As Integer) As Task(Of Integer)
        Await Task.Delay(delayMilliseconds)
        destination.Span.Fill(1)
        Return destination.Length
    End Function

    Public Async Function ReadWithTimeoutAsync(
        length As Integer,
        delayMilliseconds As Integer,
        timeout As TimeSpan,
        cancellationToken As CancellationToken) As Task(Of Integer)

        ' Rent can return a larger array, so pass only the requested length.
        Dim buffer As Byte() = ArrayPool(Of Byte).Shared.Rent(length)
        Dim operation As Task(Of Integer) = Nothing

        Try
            operation = FillAsync(buffer.AsMemory(0, length), delayMilliseconds)
            Dim bytesWritten = Await operation.WaitAsync(timeout, cancellationToken)

            Dim sum = 0
            For i = 0 To bytesWritten - 1
                sum += buffer(i)
            Next
            Return sum
        Finally
            If operation Is Nothing Then
                ArrayPool(Of Byte).Shared.Return(buffer)
            Else
                ' Observe completion even if the operation finished just after the wait was canceled.
                Dim cleanup = operation.ContinueWith(
                    Sub(completed)
                        ArrayPool(Of Byte).Shared.Return(buffer)
                        Dim [error] = completed.Exception
                        If [error] IsNot Nothing Then
                            Console.Error.WriteLine($"Buffer operation failed: {[error]}")
                        End If
                    End Sub,
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default)
            End If
        End Try
    End Function
End Module
' </PooledBuffer>

Module Program
    Sub Main()
        Console.WriteLine("=== Cancel both operation and wait ===")
        CancelBothDemo.RunAsync().Wait()

        Console.WriteLine()
        Console.WriteLine("=== Cancel wait only and observe late fault ===")
        ObserveLateFaultDemo.RunAsync().Wait()

        Console.WriteLine()
        Console.WriteLine("=== Wait for pooled buffer with timeout ===")
        Console.WriteLine(PooledBufferDemo.ReadWithTimeoutAsync(4, 10, TimeSpan.FromSeconds(5), CancellationToken.None).Result)
        Try
            PooledBufferDemo.ReadWithTimeoutAsync(4, 250, TimeSpan.FromMilliseconds(50), CancellationToken.None).Wait()
        Catch ex As AggregateException When TypeOf ex.InnerException Is TimeoutException
            Console.WriteLine("Timed out; buffer returned after the operation completes.")
        End Try
        Thread.Sleep(300)

        Console.WriteLine()
        Console.WriteLine("Done.")
    End Sub
End Module
