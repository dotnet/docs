using Microsoft.Extensions.Logging.Abstractions;

new ResourceWorker(NullLogger<ResourceWorker>.Instance).Run();
