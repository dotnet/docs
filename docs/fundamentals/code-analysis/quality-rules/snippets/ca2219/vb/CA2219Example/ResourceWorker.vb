Imports Microsoft.Extensions.Logging

Public Class ResourceWorker
    Private ReadOnly _logger As ILogger

    Public Sub New(logger As ILogger(Of ResourceWorker))
        _logger = logger
    End Sub

    ' <CleanupExample>
    Public Sub Run()
        Dim primarySucceeded As Boolean = False

        Try
            PerformPrimaryOperation()
            primarySucceeded = True
        Finally
            Try
                CleanupResource()
            Catch ex As Exception When Not primarySucceeded
                ' The primary operation already failed. Log on a best-effort basis
                ' and swallow the cleanup exception so it doesn't mask the original failure.
                TryLogCleanupFailure(ex)
            End Try
        End Try
    End Sub

    Public Sub RunWithBestEffortCleanup()
        Try
            PerformPrimaryOperation()
        Finally
            Try
                CleanupResource()
            Catch ex As Exception
                ' Best-effort cleanup: log without throwing so neither success nor
                ' an in-flight exception from PerformPrimaryOperation is affected.
                TryLogCleanupFailure(ex)
            End Try
        End Try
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
