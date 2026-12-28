---
title: Microsoft.Testing.Platform (MTP) retry
description: Learn about retrying failed tests with MTP.
author: evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# Retry

This feature requires the [Microsoft.Testing.Extensions.Retry](https://nuget.org/packages/Microsoft.Testing.Extensions.Retry) NuGet package.

> [!TIP]
> When using [Microsoft.Testing.Platform.MSBuild](https://www.nuget.org/packages/Microsoft.Testing.Platform.MSBuild) (included transitively by MSTest, NUnit, and xUnit runners), this extension is auto-registered when you install its NuGet package — no code changes needed. The manual registration in the following section is only required if you disabled the auto-generated entry point by setting `<GenerateTestingPlatformEntryPoint>false</GenerateTestingPlatformEntryPoint>`.

### Manual registration

```csharp
var builder = await TestApplication.CreateBuilderAsync(args);
builder.AddRetryProvider();
```

## Retry

A .NET test resilience and transient-fault-handling extension.

This extension is intended for integration tests where the test depends heavily on the state of the environment and could experience transient faults.

> [!NOTE]
> The package is shipped with the restrictive Microsoft.Testing.Platform Tools license.
> The full license is available at <https://www.nuget.org/packages/Microsoft.Testing.Extensions.Retry/1.0.0/License>.

### Options

| Option                                | Description                                                                                      |
|---------------------------------------|--------------------------------------------------------------------------------------------------|
| `--retry-failed-tests`                | Reruns any failed tests until they pass or until the maximum number of attempts is reached. Required to activate the extension. |
| `--retry-failed-tests-max-percentage` | Avoids rerunning tests when the percentage of failed test cases crosses the specified threshold. Can't be combined with `--retry-failed-tests-max-tests`. Requires `--retry-failed-tests`. |
| `--retry-failed-tests-max-tests`      | Avoids rerunning tests when the number of failed test cases crosses the specified limit. Can't be combined with `--retry-failed-tests-max-percentage`. Requires `--retry-failed-tests`. |
| `--retry-failed-tests-delay`          | Adds a delay between retries. The delay is expressed as a time value, for example `200`, `500ms`, `1s`, `2.5m`, `1h`, or `1d`. Default unit is milliseconds. Requires `--retry-failed-tests`. Available in MTP starting with version 2.3.0. |

Both threshold options (`--retry-failed-tests-max-percentage` and `--retry-failed-tests-max-tests`) require `--retry-failed-tests` to also be set.

For framework authors, this extension requires stable test node UIDs and correct [request-filter handling](./microsoft-testing-platform-architecture-test-framework.md#honor-request-filters). A retry launches a new test process and selects the failed tests through `--filter-uid`. If your framework ignores `TestNodeUidListFilter`, it can rerun unselected tests instead of only the failures.

Starting with MTP 2.4.0, the retry summary reports separate `flaky` and `retried` counts and lists recovered test names under **Flaky tests**. To avoid misleading totals, MTP doesn't print a full-suite summary for filtered retry attempts after the first attempt. Use the terminal reporter's [`--show-flaky-tests`](microsoft-testing-platform-terminal-output.md#options) option to show or hide flaky details.

Each retry attempt writes its report artifacts under the `Retries` directory. For JUnit, the top-level report represents only the final filtered retry attempt, not the original full suite; collect the earlier attempt reports from `Retries` when your CI requires complete coverage. This layout applies to `--retry-failed-tests`. MSTest's in-process `[Retry]` instead collapses superseded attempts into one final JUnit or TRX result per test.

### Examples

Retry failed tests up to 3 times:

```dotnetcli
dotnet run --project Contoso.MyTests -- --retry-failed-tests 3
```

Retry failed tests up to 2 times, but stop retrying if more than 50% of tests failed:

```dotnetcli
dotnet run --project Contoso.MyTests -- --retry-failed-tests 2 --retry-failed-tests-max-percentage 50
```

Retry failed tests up to 3 times, but stop retrying if more than 10 tests failed:

```dotnetcli
dotnet run --project Contoso.MyTests -- --retry-failed-tests 3 --retry-failed-tests-max-tests 10
```

### Publish retry results to Azure Pipelines

To publish retry attempts together, use the [TRX report extension](microsoft-testing-platform-test-reports.md) and set the `AllowPtrToDetectTestRunRetryFiles` pipeline variable to `true` in the job that runs [`PublishTestResults@2`](/azure/devops/pipelines/tasks/reference/publish-test-results-v2).

| Publisher | Minimum implementation versions |
| --- | --- |
| Default Windows publisher | [`PublishTestResults` 2.264.0](https://github.com/microsoft/azure-pipelines-tasks/pull/21379) |
| Agent-backed publisher used on Linux | [`PublishTestResults` 2.273.0](https://github.com/microsoft/azure-pipelines-tasks/pull/21934) and [Azure Pipelines agent 4.272.0](https://github.com/microsoft/azure-pipelines-agent/releases/tag/v4.272.0) |

These minimums don't guarantee availability in your Azure DevOps Services organization or support in your Azure DevOps Server release. Check the task version in the publish step's log header and the agent version in the job initialization log. For example, task version 2.254.0 can't enable retry detection even if the opt-in variable is set.

Run tests with `--report-trx` and a dedicated `--results-directory`, such as `$(Agent.TempDirectory)/mtp-test-results`. In the publish step, set `searchFolder` to that same directory, `testResultsFormat` to `VSTest` (the value for TRX files), and `testResultsFiles` to `'**/*.trx'`. Use `condition: succeededOrFailed()` to publish even if the test step fails.

If tests run again, the top-level TRX contains the final, filtered attempt. Earlier attempts, including the initial full run, are under `Retries/`. Publishing only the top-level TRX can omit tests that passed before the final attempt. Set `System.Debug` to `true` and check the publish step's matched paths for both the top-level and nested TRX files. On the agent-backed path, also check for `isDetectTestRunRetry=true` in the `results.publish` command. The matched paths show what the task collected; the flag shows whether it requested retry detection.

A publish step inside a matrix creates separate test runs for each leg. `mergeTestResults` combines files matched by one task invocation. It doesn't collect files across agents or enable retry detection. To publish one run for the matrix, upload each leg's complete results tree as a separate artifact, including when tests fail. In a dependent job, download each tree into a separate subdirectory, then publish once from their common parent with `mergeTestResults: true` and retry detection enabled. By default, a dependent job is skipped if any leg fails. To publish results when tests fail, set [`condition: succeededOrFailed()`](/azure/devops/pipelines/process/conditions) on the dependent job and, if it runs in a later stage, on that stage too.

### Limitations

- Not supported on browser platforms.
- Not supported in hot reload mode.
