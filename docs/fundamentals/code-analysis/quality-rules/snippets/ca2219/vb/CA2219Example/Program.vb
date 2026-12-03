Imports Microsoft.Extensions.Logging.Abstractions

Module Program
    Sub Main(args As String())
        Dim worker As New ResourceWorker(NullLogger(Of ResourceWorker).Instance)
        worker.Run()
    End Sub
End Module
