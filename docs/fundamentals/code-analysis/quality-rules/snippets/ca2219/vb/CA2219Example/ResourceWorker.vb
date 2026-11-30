Imports System.Runtime.ExceptionServices
Imports Microsoft.Extensions.Logging

Public Class ResourceWorker
    Private ReadOnly _logger As ILogger

    Public Sub New(logger As ILogger(Of ResourceWorker))
        _logger = logger
    End Sub

    ' <CleanupExample>
    Public Sub Run()
        Dim cleanupException As Exception = Nothing

        Try
            PerformPrimaryOperation()
        Finally
            Try
                CleanupResource()
            Catch ex As Exception
                ' Don't throw here: a new exception would mask any in-flight exception.
                cleanupException = ex
                TryLogCleanupFailure(ex)
            End Try
        End Try

        ' This line runs only when PerformPrimaryOperation succeeded.
        ' Report the cleanup failure instead of returning success.
        If cleanupException IsNot Nothing Then
            ExceptionDispatchInfo.Throw(cleanupException)
        End If
    End Sub

    Private Sub TryLogCleanupFailure(ex As Exception)
        Try
            _logger.LogError(ex, "Failed to clean up resource.")
        Catch
            ' Logging is best effort. A logging failure must not replace the original exception.
        End Try
    End Sub
    ' </CleanupExample>

    Private Shared Sub PerformPrimaryOperation()
    End Sub

    Private Shared Sub CleanupResource()
    End Sub
End Class
