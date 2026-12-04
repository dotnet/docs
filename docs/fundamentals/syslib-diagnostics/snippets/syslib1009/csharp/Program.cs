using Microsoft.Extensions.Logging.Abstractions;
using Syslib1009Example;

Log.LogProcessingItem(NullLogger.Instance, "SampleItem");

var service = new MyService(NullLogger<MyService>.Instance);
service.LogProcessingItem("SampleItem");
