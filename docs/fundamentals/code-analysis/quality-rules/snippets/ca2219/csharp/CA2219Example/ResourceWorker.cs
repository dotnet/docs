using Microsoft.Extensions.Logging;

public class ResourceWorker
{
    private readonly ILogger _logger;

    public ResourceWorker(ILogger<ResourceWorker> logger)
    {
        _logger = logger;
    }

    // <CleanupExample>
    public void Run()
    {
        bool primarySucceeded = false;

        try
        {
            PerformPrimaryOperation();
            primarySucceeded = true;
        }
        finally
        {
            try
            {
                CleanupResource();
            }
            catch (Exception ex) when (!primarySucceeded)
            {
                // The primary operation already failed. Log on a best-effort basis
                // and swallow the cleanup exception so it doesn't mask the original failure.
                TryLogCleanupFailure(ex);
            }
        }
    }

    public void RunWithBestEffortCleanup()
    {
        try
        {
            PerformPrimaryOperation();
        }
        finally
        {
            try
            {
                CleanupResource();
            }
            catch (Exception ex)
            {
                // Best-effort cleanup: log without throwing so neither success nor
                // an in-flight exception from PerformPrimaryOperation is affected.
                TryLogCleanupFailure(ex);
            }
        }
    }

    private void TryLogCleanupFailure(Exception ex)
    {
        try
        {
            _logger.LogError(ex, "Failed to clean up resource.");
        }
        catch
        {
            // Logging is best effort. A logging failure must not replace the original exception.
        }
    }
    // </CleanupExample>

    private static void PerformPrimaryOperation()
    {
    }

    private static void CleanupResource()
    {
    }
}
