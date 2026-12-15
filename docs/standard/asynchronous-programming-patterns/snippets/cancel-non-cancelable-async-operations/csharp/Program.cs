using System.Buffers;
using System.Net.Sockets;

// <PreferTokenAwareApis>
public static class StreamExamples
{
    public static async Task<int> ReadOnceAsync(
        NetworkStream stream,
        byte[] buffer,
        CancellationToken cancellationToken)
    {
        return await stream.ReadAsync(
            buffer.AsMemory(0, buffer.Length),
            cancellationToken);
    }
}
// </PreferTokenAwareApis>

// <WithCancellation>
public static class TaskCancellationExtensions
{
    public static async Task<T> WithCancellation<T>(
        this Task<T> task,
        CancellationToken cancellationToken)
    {
        if (task.IsCompleted)
            return await task.ConfigureAwait(false);

        var cancellationTaskSource = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        using var registration = cancellationToken.Register(
            static state =>
                ((TaskCompletionSource<bool>)state!).TrySetResult(true),
            cancellationTaskSource);

        Task completed = await Task.WhenAny(task, cancellationTaskSource.Task)
            .ConfigureAwait(false);

        if (completed != task)
            throw new OperationCanceledException(cancellationToken);

        return await task.ConfigureAwait(false);
    }
}
// </WithCancellation>

// <CancelBoth>
public static class CancelBothDemo
{
    public static async Task<string> FetchDataAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(500, cancellationToken);
        return "payload";
    }

    public static async Task RunAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(100);

        try
        {
            string payload = await FetchDataAsync(cts.Token)
                .WaitAsync(cts.Token);
            Console.WriteLine(payload);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Canceled operation and wait.");
        }
    }
}
// </CancelBoth>

// <ObserveLateFault>
public static class ObserveLateFaultDemo
{
    private static async Task<int> FaultLaterAsync()
    {
        await Task.Delay(250);
        throw new InvalidOperationException("Background operation failed.");
    }

    public static async Task RunAsync()
    {
        Task<int> operation = FaultLaterAsync();

        using var cts = new CancellationTokenSource(50);

        try
        {
            await operation.WaitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Stopped waiting; operation still running.");
        }

        Task observation = operation.ContinueWith(t =>
        {
            if (t.Exception is { } error)
            {
                Console.WriteLine($"Observed late fault: {error.InnerException!.Message}");
            }
        }, TaskScheduler.Default);

        await observation;
    }
}
// </ObserveLateFault>

// <PooledBuffer>
public static class PooledBufferDemo
{
    private static async Task<int> FillAsync(Memory<byte> destination, int delayMilliseconds)
    {
        await Task.Delay(delayMilliseconds);
        destination.Span.Fill(1);
        return destination.Length;
    }

    public static async Task<int> ReadWithTimeoutAsync(
        int length,
        int delayMilliseconds,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        // Rent can return a larger array, so pass only the requested length.
        byte[] buffer = ArrayPool<byte>.Shared.Rent(length);
        Task<int>? operation = null;

        try
        {
            operation = FillAsync(buffer.AsMemory(0, length), delayMilliseconds);
            int bytesWritten = await operation.WaitAsync(timeout, cancellationToken);

            int sum = 0;
            for (int i = 0; i < bytesWritten; i++)
            {
                sum += buffer[i];
            }
            return sum;
        }
        finally
        {
            if (operation is null)
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
            else
            {
                // Observe completion even if the operation finished just after the wait was canceled.
                _ = operation.ContinueWith(completed =>
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                    if (completed.Exception is { } error)
                    {
                        Console.Error.WriteLine($"Buffer operation failed: {error}");
                    }
                }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            }
        }
    }
}
// </PooledBuffer>

public class Program
{
    public static async Task Main()
    {
        Console.WriteLine("=== Cancel both operation and wait ===");
        await CancelBothDemo.RunAsync();

        Console.WriteLine();
        Console.WriteLine("=== Cancel wait only and observe late fault ===");
        await ObserveLateFaultDemo.RunAsync();

        Console.WriteLine();
        Console.WriteLine("=== Wait for pooled buffer with timeout ===");
        Console.WriteLine(await PooledBufferDemo.ReadWithTimeoutAsync(4, 10, TimeSpan.FromSeconds(5), CancellationToken.None));
        try
        {
            await PooledBufferDemo.ReadWithTimeoutAsync(4, 250, TimeSpan.FromMilliseconds(50), CancellationToken.None);
        }
        catch (TimeoutException)
        {
            Console.WriteLine("Timed out; buffer returned after the operation completes.");
        }
        await Task.Delay(300);

        Console.WriteLine();
        Console.WriteLine("Done.");
    }
}
