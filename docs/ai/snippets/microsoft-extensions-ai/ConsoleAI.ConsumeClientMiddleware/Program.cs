using Example.Two;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OllamaSharp;
using System.Threading.RateLimiting;

// <SnippetUse>
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// Register the services that the pipeline gets from the DI container.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSingleton<RateLimiter>(new ConcurrencyLimiter(new()
{
    PermitLimit = 1,
    QueueLimit = int.MaxValue
}));

IChatClient client = new OllamaApiClient(
    new Uri("http://localhost:11434/"),
    "phi3:mini");

builder.Services.AddChatClient(services =>
        client
        .AsBuilder()
        .UseDistributedCache()
        .UseRateLimiting()
        .UseOpenTelemetry()
        .Build(services));
// </SnippetUse>

// Elsewhere in the app
using IHost app = builder.Build();
IChatClient chatClient = app.Services.GetRequiredService<IChatClient>();

Console.WriteLine(await chatClient.GetResponseAsync("What is AI?"));

app.Run();
