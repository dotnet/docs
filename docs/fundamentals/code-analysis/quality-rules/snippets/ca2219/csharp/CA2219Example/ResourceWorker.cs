using System.Runtime.ExceptionServices;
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
        Exception? cleanupException = null;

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
                // Don't throw here: a new exception would mask any in-flight exception.
                cleanupException = ex;
                TryLogCleanupFailure(ex);
            }
        }

        // This line runs only when PerformPrimaryOperation succeeded.
        // Report the cleanup failure instead of returning success.
        if (cleanupException is not null)
        {
            ExceptionDispatchInfo.Throw(cleanupException);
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
