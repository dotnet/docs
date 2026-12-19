---
title: Add distributed tracing instrumentation - .NET
description: A tutorial to instrument distributed traces in .NET applications
ms.topic: tutorial
ms.date: 12/08/2026
ms.custom: sfi-image-nochange
---

# Adding distributed tracing instrumentation

**This article applies to: ✔️** .NET Core 2.1 and later versions **✔️** .NET Framework 4.5 and later versions

.NET applications can be instrumented using the <xref:System.Diagnostics.Activity?displayProperty=nameWithType> API to produce
distributed tracing telemetry. Some instrumentation is built into standard .NET libraries, but you may want to add more to make
your code more easily diagnosable. In this tutorial, you will add new custom distributed tracing instrumentation. See
[the collection tutorial](distributed-tracing-collection-walkthroughs.md) to learn more about recording the telemetry
produced by this instrumentation.

## Prerequisites

- [.NET Core 2.1 SDK](https://dotnet.microsoft.com/download/dotnet) or a later version

## Create initial app

First you will create a sample app that collects telemetry using OpenTelemetry, but doesn't yet have any instrumentation.

```dotnetcli
dotnet new console
```

Applications that target .NET 5 and later already have the necessary distributed tracing APIs included. For apps targeting older
.NET versions, add the [System.Diagnostics.DiagnosticSource NuGet package](https://www.nuget.org/packages/System.Diagnostics.DiagnosticSource/)
version 5 or greater. For libraries targeting netstandard, we recommend referencing the oldest version of the package which is still supported and contains the APIs your library needs.

```dotnetcli
dotnet add package System.Diagnostics.DiagnosticSource
```

Add the [OpenTelemetry](https://www.nuget.org/packages/OpenTelemetry/) and
[OpenTelemetry.Exporter.Console](https://www.nuget.org/packages/OpenTelemetry.Exporter.Console/) NuGet packages, which will be used to collect the telemetry.

```dotnetcli
dotnet add package OpenTelemetry
dotnet add package OpenTelemetry.Exporter.Console
```

Replace the contents of the generated Program.cs with this example source:

```csharp
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System;
using System.Threading.Tasks;

namespace Sample.DistributedTracing
{
    class Program
    {
        static async Task Main(string[] args)
        {
            using var tracerProvider = Sdk.CreateTracerProviderBuilder()
                .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("MySample"))
                .AddSource("Sample.DistributedTracing")
                .AddConsoleExporter()
                .Build();

            await DoSomeWork("banana", 8);
            Console.WriteLine("Example work done");
        }

        // All the functions below simulate doing some arbitrary work
        static async Task DoSomeWork(string foo, int bar)
        {
            await StepOne();
            await StepTwo();
        }

        static async Task StepOne()
        {
            await Task.Delay(500);
        }

        static async Task StepTwo()
        {
            await Task.Delay(1000);
        }
    }
}
```

The app has no instrumentation yet so there is no trace information to display:

```dotnetcli
> dotnet run
Example work done
```

### Best practices

Only app developers need to reference an optional third-party library for collecting the
distributed trace telemetry, such as OpenTelemetry in this example. .NET library
authors can exclusively rely on APIs in System.Diagnostics.DiagnosticSource, which is part
of .NET runtime. This ensures that libraries will run in a wide range of .NET apps, regardless
of the app developer's preferences about which library or vendor to use for collecting
telemetry.

## Add basic instrumentation

Applications and libraries add distributed tracing instrumentation using the
<xref:System.Diagnostics.ActivitySource?displayProperty=nameWithType> and
<xref:System.Diagnostics.Activity?displayProperty=nameWithType> classes.

### ActivitySource

First create an instance of ActivitySource. ActivitySource provides APIs to create and
start Activity objects. Add the static ActivitySource variable above `Main()` and
`using System.Diagnostics;` to the `using` directives.

```csharp
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Sample.DistributedTracing
{
    class Program
    {
        private static ActivitySource source = new ActivitySource("Sample.DistributedTracing", "1.0.0");

        static async Task Main(string[] args)
        {
            // ...
```

#### Best practices

- Create the ActivitySource once, store it in a static variable and use that instance as long as needed.
Each library or library subcomponent can (and often should) create its own source. Consider creating a new
source rather than reusing an existing one if you anticipate app developers would appreciate being able to
enable and disable the Activity telemetry in the sources independently.

- The source name passed to the constructor has to be unique to avoid the conflicts with any other sources.
If
there are multiple sources within the same assembly, use a hierarchical name that contains the assembly name and optionally a component name, for example, `Microsoft.AspNetCore.Hosting`. If an assembly
is adding instrumentation for code in a second, independent assembly, the name should be based on the
assembly that defines the ActivitySource, not the assembly whose code is being instrumented.

- The version parameter is optional. We recommend that you provide the version in case you release multiple
versions of the library and make changes to the instrumented telemetry.

> [!NOTE]
> OpenTelemetry uses alternate terms 'Tracer' and 'Span'. In .NET 'ActivitySource' is the implementation
> of Tracer and Activity is the implementation of 'Span'. .NET's Activity type long pre-dates
> the OpenTelemetry specification and the original .NET naming has been preserved for
> consistency within the .NET ecosystem and .NET application compatibility.

### Activity

Use the ActivitySource object to Start and Stop Activity objects around meaningful units of work. Update
DoSomeWork() with the code shown here:

```csharp
static async Task DoSomeWork(string foo, int bar)
{
    using (Activity? activity = source.StartActivity("SomeWork"))
    {
        await StepOne();
        await StepTwo();
    }
}
```

Running the app now shows the new Activity being logged. The IDs, timestamps, durations, and resource values in your output will differ:

```dotnetcli
> dotnet run
Activity.TraceId:            63a6d42d4f2a6cd10618bfbb22dead8f
Activity.SpanId:             860bc1fb31f4a2d7
Activity.TraceFlags:         Recorded, RandomTraceId
Activity.DisplayName:        SomeWork
Activity.Kind:               Internal
Activity.StartTime:          2026-12-07T19:21:22.9554844Z
Activity.Duration:           00:00:01.5192523
Instrumentation scope (ActivitySource):
    Name: Sample.DistributedTracing
    Version: 1.0.0
Resource associated with Activity:
    service.name: MySample
    service.instance.id: 85a368c1-ee4b-4e2e-988b-1c534fb3d9ff
    telemetry.sdk.name: opentelemetry
    telemetry.sdk.language: dotnet
    telemetry.sdk.version: 1.21.0
    Schema URL: https://opentelemetry.io/schemas/1.45.0

Example work done
```

#### Notes

- <xref:System.Diagnostics.ActivitySource.StartActivity*?displayProperty=nameWithType> creates and starts
the activity at the same time. The listed code pattern is using the `using` block, which automatically disposes
the created Activity object after executing the block. Disposing the Activity object will stop it so the code
doesn't need to explicitly call <xref:System.Diagnostics.Activity.Stop?displayProperty=nameWithType>.
That simplifies the coding pattern.

- <xref:System.Diagnostics.ActivitySource.StartActivity*?displayProperty=nameWithType> internally determines if there are any listeners recording the Activity. If there are no registered listeners or there are listeners that are not interested, `StartActivity()` will return `null` and avoid creating the Activity object. This is a performance optimization so that the code pattern can still be used in functions that are called frequently.

## Optional: Populate tags

Activities support key-value data called Tags, commonly used to store any parameters of the work that may be useful for diagnostics. Update `DoSomeWork()` to include them:

```csharp
static async Task DoSomeWork(string foo, int bar)
{
    using (Activity? activity = source.StartActivity("SomeWork"))
    {
        activity?.SetTag("foo", foo);
        activity?.SetTag("bar", bar);
        await StepOne();
        await StepTwo();
    }
}
```

```dotnetcli
> dotnet run
Activity.TraceId:            ae01a6b70ea4de0f2dc1cce0d0e2296d
Activity.SpanId:             deb91b79480fb759
Activity.TraceFlags:         Recorded, RandomTraceId
Activity.DisplayName:        SomeWork
Activity.Kind:               Internal
Activity.StartTime:          2026-12-07T19:21:25.6697810Z
Activity.Duration:           00:00:01.5283203
Activity.Tags:
    foo: banana
    bar: 8
Instrumentation scope (ActivitySource):
    Name: Sample.DistributedTracing
    Version: 1.0.0
Resource associated with Activity:
    service.name: MySample
    service.instance.id: 71330a87-b706-47d7-9ebc-626a9e0d8c39
    telemetry.sdk.name: opentelemetry
    telemetry.sdk.language: dotnet
    telemetry.sdk.version: 1.21.0
    Schema URL: https://opentelemetry.io/schemas/1.45.0

Example work done
```

### Best practices

- As mentioned above, `activity` returned by <xref:System.Diagnostics.ActivitySource.StartActivity*?displayProperty=nameWithType>
may be null. The null-conditional operator `?.` in C# is a convenient short-hand to only invoke
<xref:System.Diagnostics.Activity.SetTag*?displayProperty=nameWithType> if `activity` is not null. The behavior is identical to
writing:

```csharp
if(activity != null)
{
    activity.SetTag("foo", foo);
}
```

- OpenTelemetry provides a set of recommended
[conventions](https://github.com/open-telemetry/semantic-conventions/blob/main/docs/general/trace.md)
for setting Tags on Activities that represent common types of application work.

- If you're instrumenting functions with high-performance requirements,
<xref:System.Diagnostics.Activity.IsAllDataRequested?displayProperty=nameWithType> is a hint that indicates whether any
of the code listening to Activities intends to read auxiliary information such as Tags. If no listener will read it, then there
is no need for the instrumented code to spend CPU cycles populating it. For simplicity, this sample doesn't apply that
optimization.

## Optional: Add events

Events are timestamped messages that can attach an arbitrary stream of additional diagnostic data to Activities. Add
some events to the Activity:

```csharp
static async Task DoSomeWork(string foo, int bar)
{
    using (Activity? activity = source.StartActivity("SomeWork"))
    {
        activity?.SetTag("foo", foo);
        activity?.SetTag("bar", bar);
        await StepOne();
        activity?.AddEvent(new ActivityEvent("Part way there"));
        await StepTwo();
        activity?.AddEvent(new ActivityEvent("Done now"));
    }
}
```

```dotnetcli
> dotnet run
Activity.TraceId:            bff904e1258869f516b3a1b65c4047cf
Activity.SpanId:             e254eb7757ee5cf9
Activity.TraceFlags:         Recorded, RandomTraceId
Activity.DisplayName:        SomeWork
Activity.Kind:               Internal
Activity.StartTime:          2026-12-07T19:21:28.3803571Z
Activity.Duration:           00:00:01.5286477
Activity.Tags:
    foo: banana
    bar: 8
Activity.Events:
    Part way there [12/7/2026 7:21:28 PM +00:00]
    Done now [12/7/2026 7:21:29 PM +00:00]
Instrumentation scope (ActivitySource):
    Name: Sample.DistributedTracing
    Version: 1.0.0
Resource associated with Activity:
    service.name: MySample
    service.instance.id: a664f107-76d8-4b32-a2e4-d1796e1265e4
    telemetry.sdk.name: opentelemetry
    telemetry.sdk.language: dotnet
    telemetry.sdk.version: 1.21.0
    Schema URL: https://opentelemetry.io/schemas/1.45.0

Example work done
```

### Best practices

- Events are stored in an in-memory list until they can be transmitted which makes this mechanism only suitable for
recording a modest number of events. For a large or unbounded volume of events, it's better to use a logging API focused on this task,
such as [ILogger](/aspnet/core/fundamentals/logging/). ILogger also ensures
that the logging information will be available regardless whether the app developer opts to use distributed tracing.
ILogger supports automatically capturing the active Activity IDs so messages logged via that API can still be correlated
with the distributed trace.

## Optional: Add status

OpenTelemetry allows each Activity to report a
[Status](https://github.com/open-telemetry/opentelemetry-specification/blob/main/specification/trace/api.md#set-status)
that represents the pass/fail result of the work. .NET has a strongly-typed API for this purpose:

The <xref:System.Diagnostics.ActivityStatusCode> values are represented as either, `Unset`, `Ok`, and `Error`.

Update DoSomeWork() to set status:

```csharp
static async Task DoSomeWork(string foo, int bar)
{
    using (Activity? activity = source.StartActivity("SomeWork"))
    {
        activity?.SetTag("foo", foo);
        activity?.SetTag("bar", bar);
        await StepOne();
        activity?.AddEvent(new ActivityEvent("Part way there"));
        await StepTwo();
        activity?.AddEvent(new ActivityEvent("Done now"));

        // Pretend something went wrong
        activity?.SetStatus(ActivityStatusCode.Error, "Use this text to give more information about the error");
    }
}
```

## Optional: Add additional Activities

Activities can be nested to describe portions of a larger unit of work. This can be valuable around
portions of code that might not execute quickly or to better localize failures that come from specific external
dependencies. Although this sample uses an Activity in every method, that is solely because extra code has been
minimized. In a larger and more realistic project, using an Activity in every method would produce extremely
verbose traces, so it's not recommended.

Update StepOne and StepTwo to add more tracing around these separate steps:

```csharp
static async Task StepOne()
{
    using (Activity? activity = source.StartActivity("StepOne"))
    {
        await Task.Delay(500);
    }
}

static async Task StepTwo()
{
    using (Activity? activity = source.StartActivity("StepTwo"))
    {
        await Task.Delay(1000);
    }
}
```

```dotnetcli
> dotnet run
Activity.TraceId:            abc25c4dc0c716a9c3f1fc124158a963
Activity.SpanId:             9d8fbdd5c1f1748f
Activity.TraceFlags:         Recorded, RandomTraceId
Activity.ParentSpanId:       d3fa034e99c13ec5
Activity.DisplayName:        StepOne
Activity.Kind:               Internal
Activity.StartTime:          2026-12-07T19:21:31.0944145Z
Activity.Duration:           00:00:00.5131209
Instrumentation scope (ActivitySource):
    Name: Sample.DistributedTracing
    Version: 1.0.0
Resource associated with Activity:
    service.name: MySample
    service.instance.id: 3da7547a-5af3-408a-a2d8-e99e6a40b09a
    telemetry.sdk.name: opentelemetry
    telemetry.sdk.language: dotnet
    telemetry.sdk.version: 1.21.0
    Schema URL: https://opentelemetry.io/schemas/1.45.0

Activity.TraceId:            abc25c4dc0c716a9c3f1fc124158a963
Activity.SpanId:             996f8be091947165
Activity.TraceFlags:         Recorded, RandomTraceId
Activity.ParentSpanId:       d3fa034e99c13ec5
Activity.DisplayName:        StepTwo
Activity.Kind:               Internal
Activity.StartTime:          2026-12-07T19:21:31.6280059Z
Activity.Duration:           00:00:01.0126755
Instrumentation scope (ActivitySource):
    Name: Sample.DistributedTracing
    Version: 1.0.0
Resource associated with Activity:
    service.name: MySample
    service.instance.id: 3da7547a-5af3-408a-a2d8-e99e6a40b09a
    telemetry.sdk.name: opentelemetry
    telemetry.sdk.language: dotnet
    telemetry.sdk.version: 1.21.0
    Schema URL: https://opentelemetry.io/schemas/1.45.0

Activity.TraceId:            abc25c4dc0c716a9c3f1fc124158a963
Activity.SpanId:             d3fa034e99c13ec5
Activity.TraceFlags:         Recorded, RandomTraceId
Activity.DisplayName:        SomeWork
Activity.Kind:               Internal
Activity.StartTime:          2026-12-07T19:21:31.0931557Z
Activity.Duration:           00:00:01.5486689
Activity.Tags:
    foo: banana
    bar: 8
StatusCode: Error
Activity.StatusDescription:  Use this text to give more information about the error
Activity.Events:
    Part way there [12/7/2026 7:21:31 PM +00:00]
    Done now [12/7/2026 7:21:32 PM +00:00]
Instrumentation scope (ActivitySource):
    Name: Sample.DistributedTracing
    Version: 1.0.0
Resource associated with Activity:
    service.name: MySample
    service.instance.id: 3da7547a-5af3-408a-a2d8-e99e6a40b09a
    telemetry.sdk.name: opentelemetry
    telemetry.sdk.language: dotnet
    telemetry.sdk.version: 1.21.0
    Schema URL: https://opentelemetry.io/schemas/1.45.0

Example work done
```

Notice that both StepOne and StepTwo include a `ParentSpanId` that matches the `SpanId` of SomeWork. The console is
not a great visualization of nested trees of work, but many GUI viewers such as
[Zipkin](https://github.com/open-telemetry/opentelemetry-dotnet/blob/main/src/OpenTelemetry.Exporter.Zipkin/README.md)
can show this as a Gantt chart:

[![Zipkin Gantt chart](media/zipkin-nested-activities.jpg)](media/zipkin-nested-activities.jpg)

## Optional: ActivityKind

Activities have an <xref:System.Diagnostics.Activity.Kind?displayProperty=nameWithType> property, which
describes the relationship between the Activity, its parent, and its children. By default, all new Activities are
set to <xref:System.Diagnostics.ActivityKind.Internal>, which is appropriate for Activities that are an
internal operation within an application with no remote parent or children. Other kinds can be set using the
kind parameter on
<xref:System.Diagnostics.ActivitySource.StartActivity*?displayProperty=nameWithType>. For other options, see
<xref:System.Diagnostics.ActivityKind?displayProperty=nameWithType>.

## Optional: Links

When work occurs in batch processing systems, a single Activity might represent work on behalf of many
different requests simultaneously, each of which has its own trace-id. Although Activity is restricted
to have a single parent, it can link to additional trace-ids using
<xref:System.Diagnostics.ActivityLink?displayProperty=nameWithType>. Each ActivityLink is
populated with an <xref:System.Diagnostics.ActivityContext> that
stores ID information about the Activity being linked to. ActivityContext can be retrieved from in-process
Activity objects using <xref:System.Diagnostics.Activity.Context?displayProperty=nameWithType> or
it can be parsed from serialized ID information using
<xref:System.Diagnostics.ActivityContext.Parse(System.String,System.String)?displayProperty=nameWithType>.

```csharp
void DoBatchWork(ActivityContext[] requestContexts)
{
    // Assume each context in requestContexts encodes the trace-id that was sent with a request
    using (Activity? activity = s_source.StartActivity(name: "BigBatchOfWork",
                                                       kind: ActivityKind.Internal,
                                                       parentContext: default,
                                                       links: requestContexts.Select(ctx => new ActivityLink(ctx))))
    {
        // do the batch of work here
    }
}
```

Unlike events and Tags that can be added on-demand, links must be added during `StartActivity()` and are immutable afterwards.

> [!IMPORTANT]
> As per the [OpenTelemetry specification](https://github.com/open-telemetry/opentelemetry-specification/blob/main/specification/trace/sdk.md#span-limits), the suggested limit for the number of links is 128. However, it's important to note that this limit is not enforced.
