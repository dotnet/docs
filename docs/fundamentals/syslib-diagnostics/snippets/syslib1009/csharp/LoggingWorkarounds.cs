using Microsoft.Extensions.Logging;

namespace Syslib1009Example;

// <StaticWorkaround>
public static partial class Log
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Processing item {Name}")]
    public static partial void LogProcessingItem(ILogger logger, string name);
}
// </StaticWorkaround>

// <InstanceWorkaround>
public partial class MyService
{
    private readonly ILogger<MyService> _logger;

    public MyService(ILogger<MyService> logger)
    {
        _logger = logger;
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Processing item {Name}")]
    public partial void LogProcessingItem(string name);
}
// </InstanceWorkaround>
