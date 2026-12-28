---
title: Migrate from Microsoft.Testing.Platform (MTP) v2 to v3
description: Learn about the breaking changes in MTP v3 and how to migrate test projects, CI pipelines, dashboards, and extensions from MTP v2.
author: Evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-generated
---

# Migrate from Microsoft.Testing.Platform (MTP) v2 to v3

MTP v3 ships alongside MSTest 5. This migration guide describes the breaking changes in MTP v3 and explains how to update your test projects, scripts, dashboards, and extensions.

> [!NOTE]
> MTP v3 is currently in preview. The information in this article might change before the stable release.

To avoid mismatched binaries, update `Microsoft.Testing.Platform` and the extension packages that ship with it, such as TRX report, CrashDump, HangDump, and Retry, to the same MTP v3 version. Some extensions, such as `Microsoft.Testing.Extensions.CodeCoverage`, use their own version numbers. For those extensions, use a release that supports MTP v3. For code coverage, see [Version compatibility](microsoft-testing-platform-code-coverage.md#version-compatibility).

## Source breaking changes

These breaking changes might cause build errors after migration. Except for the target framework change, they affect test framework authors and extension authors, not typical users of test frameworks.

### Target framework changes

MTP and its extensions, including the packaged-app controllers, no longer ship dedicated .NET 8 and .NET 9 assets. The supported modern .NET targets are .NET 10 and .NET 11. Existing .NET Framework and .NET Standard 2.0 assets remain where the packages already provided them.

The modern source slice of the `Microsoft.Testing.Platform.ServerMode.Client.Sources` package now targets .NET 10. Projects that target an earlier .NET version, including .NET 8 and .NET 9, use the Jsonite serializer fallback instead of the in-box System.Text.Json source slice. For more information, see [Server mode](microsoft-testing-platform-server-mode.md#meet-client-requirements).

To use the .NET-specific assets, target .NET 10 or later in your test projects.

### `HasExitedGracefully` is replaced by `HasReceivedTestHostCompletedMessage`

The `ITestHostProcessInformation.HasExitedGracefully` property is replaced by `HasReceivedTestHostCompletedMessage`. The new property reports whether the controller received the test host's completion message, not whether the process terminated successfully. The value can be `true` even if the process crashes afterward, so check `ExitCode` separately.

Update custom implementations, and rebuild extensions that use this interface against MTP v3. For more information, see [The `ITestHostProcessLifetimeHandler` extensions](microsoft-testing-platform-architecture-extensions.md#the-itesthostprocesslifetimehandler-extensions).

### `CancelledTestNodeStateProperty` is removed

The obsolete `CancelledTestNodeStateProperty` result state is removed. To report cancellation, a test framework must throw an <xref:System.OperationCanceledException> with the cancellation token that MTP supplies. Extensions compiled against the removed type must upgrade alongside the platform.

### `CreateServerModeBuilderAsync` is removed

`TestApplication.CreateServerModeBuilderAsync` is removed. Use `TestApplication.CreateBuilderAsync`, and include exactly one `--server` argument in the arguments that you pass to it.

### `AddTestSessionLifetimeHandle` aliases are removed

The obsolete `ITestHostManager.AddTestSessionLifetimeHandle` registration aliases are removed. Use the existing `AddTestSessionLifetimeHandler` overloads instead:

```csharp
// Before
builder.TestHost.AddTestSessionLifetimeHandle(factory);

// After
builder.TestHost.AddTestSessionLifetimeHandler(factory);
```

### Legacy test host orchestrator APIs are removed

The following APIs are removed:

- The `ITestHostOrchestrator` interface, the old orchestrator manager facade, and the concrete `TestApplicationBuilder.TestHostOrchestrator` getter. Register an `ITestHostExecutionOrchestrator` through `ITestApplicationBuilder.TestHostOrchestrator` instead.
- The parameterless `IProcess.WaitForExitAsync()` method. Pass a cancellation token instead, for example `WaitForExitAsync(CancellationToken.None)` for an unbounded wait.

Extensions that were compiled against the removed APIs can fail at run time with type or member resolution errors, such as <xref:System.MissingMethodException>. Rebuild those extensions against MTP v3.

### Compatibility shims and polyfills are removed

MTP v3 removes several compatibility shims that older extension binaries depend on:

- The internal `Helpers.AppVersion.DefaultSemVer` shim is removed. Extensions should use `PlatformVersion.Version` instead.
- The legacy `TestRequestExecutionTimeInfo` shim, used by `Microsoft.Testing.Platform.MSBuild` 2.2.x and earlier, is removed.
- The platform no longer exports its legacy polyfill helpers. Extensions that target .NET Framework or .NET Standard must embed their own helpers or use the corresponding base class library API.
- The retired `Microsoft.Testing.Framework` and `MSTest.Engine` assemblies can no longer access platform internals. Old versions of those engines can fail with <xref:System.MethodAccessException>. Migrate to the current `MSTest.SourceGeneration` package.

As a result, some older extension binaries don't work with MTP v3. For example, CrashDump, HangDump, Retry, and TRX report 2.2.1 binaries depend on the removed shim, and the Telemetry, TRX report, and VSTestBridge 2.0.x assets for legacy targets depend on the removed polyfills. To avoid these failures, update the extensions that ship with MTP to the same MTP v3 version, and update independently versioned extensions to a release that supports MTP v3.

## Behavior breaking changes

These breaking changes affect the behavior at run time.

### `--show-stdout` and `--show-stderr` default to `Failed`

The `--show-stdout` and `--show-stderr` options now default to `Failed` in all environments. Previously, they defaulted to `All` outside AI-agent environments. As a result, the terminal output no longer shows captured output for passing and skipped tests by default.

To keep the previous behavior, pass both options explicitly:

```dotnetcli
dotnet test -- --show-stdout all --show-stderr all
```

For more information, see [Terminal output](microsoft-testing-platform-terminal-output.md).

### `--no-ansi` and `--no-progress` are removed

The test application's `--no-ansi` and `--no-progress` options are removed. Use the following replacements:

| Removed option | Replacement |
|---|---|
| `--no-ansi` | `--ansi off` |
| `--no-progress` | `--progress off` |

The .NET SDK's own `dotnet test --no-ansi` and `dotnet test --no-progress` switches are separate and unaffected. Update build scripts and CI runners that pass the removed options to the test application, for example after `--`.

### HangDump no longer supports the `%p` token

The `--hangdump-filename` option no longer replaces the legacy `%p` token. Use `{pid}` for the process ID instead. CrashDump file names still support the percent tokens that the .NET runtime defines. For more information, see [Crash and hang dumps](microsoft-testing-platform-crash-hang-dumps.md).

### Legacy diagnostic environment variable names are removed

The following diagnostic environment variable aliases are removed and are now ignored:

| Removed name | Replacement |
|---|---|
| `TESTINGPLATFORM_DIAGNOSTIC_OUTPUT_FILEPREFIX` | `TESTINGPLATFORM_DIAGNOSTIC_FILE_PREFIX` |
| `TESTINGPLATFORM_DIAGNOSTIC_FILELOGGER_SYNCHRONOUSWRITE` | `TESTINGPLATFORM_DIAGNOSTIC_SYNCHRONOUS_WRITE` |

For more information, see [Diagnostic logging](microsoft-testing-platform-troubleshooting.md#diagnostic-logging).

### OpenTelemetry uses canonical names only

The OpenTelemetry integration emits only canonical attribute and instrument names. The legacy test attribute aliases, `Extension.*` attributes, `SessionUid` and `RequestType` tags, and `tests.*` instruments are removed. The `TESTINGPLATFORM_OTEL_EMIT_LEGACY_ATTRIBUTES` environment variable is ignored, even when it's set to `1`. The activity source and meter name `Microsoft.Testing.Platform` doesn't change.

Update dashboards, alerts, and queries that use the legacy names. The following table maps legacy span attributes to their replacements:

| Legacy attribute | Replacement |
|---|---|
| `test.name` | `test.case.name` |
| `test.id` | `test.case.id` |
| `test.parent.id` | `test.case.parent.id` |
| `test.method`, `test.class`, `test.namespace` | `code.function.name` (fully qualified) and `test.suite.name` |
| `test.assembly` | `test.assembly.name` |
| `test.file.path` | `code.file.path` |
| `test.line.start` | `code.line.number` |
| `test.line.end` | No replacement |
| `test.result` | `test.case.result.status` |
| `test.result.explanation` | `test.case.result.explanation` |
| `test.result.exception.type` | `error.type` and the `exception.type` attribute of the `exception` event |
| `test.result.exception.message` | The `exception.message` attribute of the `exception` event |
| `test.result.exception.stacktrace` | `code.stacktrace` and the `exception.stacktrace` attribute of the `exception` event |
| `test.result.timeout.ms` | `test.case.timeout` (milliseconds) |
| `test.duration.ms` | `test.case.duration_ms` |
| `test.stdout`, `test.stderr` | `test.output.stdout`, `test.output.stderr` |
| `test.metadataProperty.<key>` | `test.metadata.<key>` |
| `test.step<id>.duration.ms` | `test.step.<id>.duration` (milliseconds) |
| `test.step<id>.description` | `test.step.<id>.description` |
| `Extension.UID`, `Extension.Version`, `Extension.DisplayName` | `test.extension.uid`, `test.extension.version`, `test.extension.display_name` |
| `Extension.Description` | No replacement |
| `SessionUid` | `test.session.id` |
| `RequestType` | `test.run.request_type` |

The `test.case.result.status` attribute uses `pass` and `fail` instead of the legacy `passed` and `failed` values. The other result values don't change.

The following table maps legacy instruments to their replacements:

| Legacy instrument | Replacement |
|---|---|
| `tests.duration` (milliseconds) | `test.case.duration` (seconds). Divide legacy values by 1,000 to compare them. |
| `tests.passed` | `test.case.result.count` filtered to `test.case.result.status` = `pass` |
| `tests.failed` | `test.case.result.count` filtered to `fail`, `error`, `timeout`, or `cancelled` |
| `tests.skipped` | `test.case.result.count` filtered to `skipped` |
| `tests.completed` | The sum of `test.case.result.count` across result statuses |
| `tests.started` | No cumulative replacement. `test.case.active` is an UpDownCounter of running tests. |
| `tests.discovered`, `tests.unknown` | No replacement |

The `test.run.duration` and `test.case.retry.count` instruments don't change. Span durations remain in milliseconds. When you compare data from before and after the upgrade, don't add the legacy and canonical series together. For more information, see [OpenTelemetry](microsoft-testing-platform-open-telemetry.md).

### CTRF reports use schema version 0.3.0

Starting with Microsoft.Testing.Extensions.CtrfReport 3.0, CTRF reports use CTRF schema version 0.3.0 by default, including structured `assertionFailures` entries. The 2.x packages keep CTRF 0.2.0. If you consume CTRF reports with your own tools, make sure that they accept version 0.3.0. For more information, see [CTRF schema versions](microsoft-testing-platform-test-reports.md#ctrf-schema-versions).

## See also

- [Migrate from MTP v1 to v2](microsoft-testing-platform-migration-from-v1-to-v2.md)
- [Microsoft.Testing.Platform overview](microsoft-testing-platform-intro.md)
- [Microsoft.Testing.Platform CLI options reference](microsoft-testing-platform-cli-options.md)
