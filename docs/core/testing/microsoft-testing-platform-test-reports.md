---
title: Microsoft.Testing.Platform (MTP) test reports
description: Learn about the MTP extensions that create test report files (TRX, HTML, JUnit, CTRF, Azure DevOps, GitHub Actions).
author: evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# Test reports

Each report option requires the extension package named in its section. Add the package directly, or use a test SDK configuration or profile that includes it. Report extensions aren't part of MTP core, so an option such as `--report-trx` is unrecognized when the test application doesn't register its extension. Run the test application with `--help`, or run `dotnet test --help` in MTP mode, to confirm that an option is available.

> [!TIP]
> When using [Microsoft.Testing.Platform.MSBuild](https://www.nuget.org/packages/Microsoft.Testing.Platform.MSBuild) (included transitively by MSTest, NUnit, and xUnit runners), these extensions are auto-registered when you install their NuGet packages — no code changes needed. The manual registration specified in this article is only required if you disabled the auto-generated entry point by setting `<GenerateTestingPlatformEntryPoint>false</GenerateTestingPlatformEntryPoint>`.

## Report file names

Every report extension writes its file to the test results directory, which you can set with the [`--results-directory`](microsoft-testing-platform-cli-options.md) option. To override the name, use the matching `--report-*-filename` option. Each report section lists the default name for that report.

To isolate reports with the same relative file name in a multi-module `dotnet test` run, use the SDK's [`--results-directory-layout per-module`](../tools/dotnet-test-mtp.md#options) option before `--`.

A file name can include a relative path that stays within the test results directory, and it can use the following replacement items (placeholders):

| Placeholder | Description |
|---|---|
| `{asm}` | Entry assembly name, or `unknown` when it's unavailable. |
| `{tfm}` | Target framework moniker detected at runtime, such as `net9.0`. |
| `{arch}` | Process architecture, such as `x64`, `x86`, or `arm64`. |
| `{pname}` | Process name. |
| `{pid}` | Process ID. |
| `{time}` | High-precision timestamp. |

For example, `--report-trx-filename "{asm}_{tfm}_{arch}.trx"` reproduces the default TRX name.

If a default or explicit TRX, HTML, or JUnit file name already exists for a test source, the extension warns and overwrites the file. Starting with MTP 2.4, CTRF uses the same behavior. To retain report history, include `{time}`.

> [!NOTE]
> Placeholder names are case-sensitive and use lowercase. Placeholder support for report file names is available in MTP starting with version 2.3.0.

## Report consolidation

Starting with MTP 2.4.0, MTP automatically post-processes report artifacts after retry support runs multiple attempts. For a `dotnet test` invocation that runs multiple test modules, automatic post-processing also requires the .NET 11 SDK or later. The feature is experimental in MTP 2.4.0.

The TRX, JUnit, CTRF, and HTML extensions group compatible artifacts by report kind and write a consolidated report under the test results directory's `merged` subdirectory. CTRF consolidation combines module results and collapses retry attempts into the final test result with retry history. HTML consolidation creates a merged summary and preserves the original per-process reports.

For custom report extensions, the experimental `IArtifactPostProcessor` API exposes separate `TestModules` and `RetryAttempts` processing modes. For more information, see [The `IArtifactPostProcessor` extensions](microsoft-testing-platform-architecture-extensions.md#the-iartifactpostprocessor-extensions).

To disable multi-module artifact post-processing, pass [`--no-artifact-post-processing`](../tools/dotnet-test-mtp.md#options) to `dotnet test`.

## Visual Studio test reports (TRX)

The Visual Studio test result file (or TRX) is the default format for publishing test results. This extension requires the [Microsoft.Testing.Extensions.TrxReport](https://nuget.org/packages/Microsoft.Testing.Extensions.TrxReport) NuGet package.

If you author a test framework, implement [`ITrxReportCapability`](./microsoft-testing-platform-architecture-capabilities.md#itrxreportcapability) to supply test-class, category, failure, and output metadata. The report package alone doesn't add framework-specific data to your test nodes.

To create a test definition, supply either `TrxFullyQualifiedTypeNameProperty` or `TestMethodIdentifierProperty` on the final test-node update. [Timing and enrichment properties](./microsoft-testing-platform-architecture-capabilities.md#optional-report-properties) are optional. For the required state and identity rules, see [Required test-node data](./microsoft-testing-platform-architecture-capabilities.md#required-test-node-data).

### Manual registration

```csharp
var builder = await TestApplication.CreateBuilderAsync(args);
builder.AddTrxReportProvider();
```

> [!NOTE]
> When using manual registration, register the TRX report provider last. The current implementation depends on registration order, so registering it after all other extensions ensures it captures all test data.

> [!NOTE]
> Available in MTP starting with version 1.9.0, the TRX report includes the test `Description` field.

> [!NOTE]
> Available in MTP starting with version 2.3.0, TRX results stream to disk as the run progresses. If the test host crashes, the TRX file keeps the results collected before the crash.
>
> Starting with MTP 2.4, TRX uses controller-backed recovery by default when the platform has a test-host controller. Browser, WASI, iOS, and tvOS use the in-process compatibility path.
>
> Starting with MTP 2.4, an MTP-generated TRX preserves MSTest `[WorkItem]` and `[GitHubWorkItem]` metadata.

### Options

| Option | Description |
|---|---|
| `--report-trx` | Generates the TRX report. |
| `--report-trx-filename` | The name of the generated TRX report. Starting with MTP 2.3.0, the default is the deterministic `{asm}_{tfm}_{arch}.trx` form; before MTP 2.3.0, the default was `<UserName>_<MachineName>_<yyyy-MM-dd_HH_mm_ss.fffffff>.trx`. To customize the name, see [Report file names](#report-file-names). |
| `--trx-mode` | Selects how the TRX report is generated. Valid values are `in-process` and `out-of-process`. When you don't specify the option, MTP keeps the default behavior. Requires `--report-trx`. Available starting with MTP 3.0. For more information, see [Choose a TRX generation mode](#choose-a-trx-generation-mode). |

The report is saved inside the default _TestResults_ folder that can be specified through the `--results-directory` command line argument.

### Choose a TRX generation mode

Starting with MTP 3.0, you can use `--trx-mode` to choose whether TRX generation uses a test-host controller:

- `in-process` generates the report without starting a controller for TRX. A controller adds another process and can increase startup time. This mode is useful when a launcher runs tests in a separate app, for example on a device or simulator. In this mode, MTP can't recover the report if the test host crashes, hangs, or is terminated. Other options, such as `--crashdump` or `--hangdump`, can still start a controller, but TRX recovery stays disabled. When another extension starts a controller, the completed TRX still includes that controller's file attachments.
- `out-of-process` explicitly requests controller-backed recovery. This mode is unavailable on Android, iOS, Mac Catalyst, tvOS, WASI, and in browsers, where TRX always runs in-process.

```dotnetcli
dotnet test -- --report-trx --trx-mode in-process
```

To make in-process mode the default for a project, set it as a [passive command-line option default](microsoft-testing-platform-config.md#passive-command-line-option-defaults) in *testconfig.json*. The default takes effect only with `--report-trx`, and an explicit `--trx-mode` value overrides it:

```json
{
  "commandLineOptionDefaults": {
    "trx-mode": "in-process"
  }
}
```

### Merge TRX files manually

The TRX extension also registers non-test commands. The following commands are available in version 2.5.1; run your test application's `--info` option to discover the commands in your installed version.

To combine existing reports without another test run, pass `merge-trx` as the first positional argument to the test application:

```dotnetcli
dotnet exec Tests.dll merge-trx --input first.trx second.trx --output-trx combined.trx
```

`--input` requires at least two existing `.trx` files. `--output-trx` specifies the output path, which must end in `.trx`. Use absolute paths or paths relative to the current directory. A successful merge returns exit code `0`.

This command is separate from [automatic report consolidation](#report-consolidation). It doesn't execute tests or require `--report-trx`. Don't combine the tool command with test-run options such as `--list-tests`.

### Compare TRX results

To compare test names and outcomes from two existing reports, use `ms-trxcompare`:

```dotnetcli
dotnet exec Tests.dll ms-trxcompare --baseline-trx baseline.trx --trx-to-compare current.trx
```

Both file options are required and must identify existing `.trx` files. The command returns `0` when the test names and outcomes match. Missing tests, duplicate test-name matches, or different outcomes cause comparison failure and exit code `1`. The comparison isn't a byte-for-byte comparison of report files and doesn't establish that durations, attachments, or other metadata match.

To inspect registered command names and their option providers, run `dotnet exec Tests.dll --info`. Invoke these commands through the test application, not through `dotnet tool`.

> [!NOTE]
> The public `ITool` authoring API and artifact post-processing APIs remain experimental and use the `TPEXP` diagnostic ID. The commands don't require you to implement or reference the internal TRX tool classes.

## HTML reports

The HTML report creates an interactive, self-contained HTML file for a test session. This extension requires the [Microsoft.Testing.Extensions.HtmlReport](https://nuget.org/packages/Microsoft.Testing.Extensions.HtmlReport) NuGet package.

> [!NOTE]
> Available in MTP starting with version 2.3.0. This extension is experimental, and its options and output format might change in a future version.

### Manual registration

```csharp
var builder = await TestApplication.CreateBuilderAsync(args);
builder.AddHtmlReportProvider();
```

### Options

| Option | Description |
|---|---|
| `--report-html` | Generates the HTML report. |
| `--report-html-filename` | The name of the generated HTML report. The value must end with `.html`. The default is `{asm}_{tfm}_{arch}.html`. To customize the name, see [Report file names](#report-file-names). Requires `--report-html`. |

## JUnit reports

The JUnit report creates a JUnit-compatible XML file for a test session. This extension requires the [Microsoft.Testing.Extensions.JUnitReport](https://nuget.org/packages/Microsoft.Testing.Extensions.JUnitReport) NuGet package.

> [!NOTE]
> Available in MTP starting with version 2.3.0. This extension is experimental, and its options and output format might change in a future version.
>
> Starting with MSTest.Sdk 4.3, enable this extension with `<EnableMicrosoftTestingExtensionsJUnitReport>true</EnableMicrosoftTestingExtensionsJUnitReport>`. The extension isn't part of the `Default` or `AllMicrosoft` MSTest.Sdk profiles.

### Manual registration

```csharp
var builder = await TestApplication.CreateBuilderAsync(args);
builder.AddJUnitReportProvider();
```

### Options

| Option | Description |
|---|---|
| `--report-junit` | Generates the JUnit XML report. |
| `--report-junit-filename` | The name of the generated JUnit XML report. The value must end with `.xml`. The default is `{asm}_{tfm}_{arch}.xml`. To customize the name, see [Report file names](#report-file-names). Requires `--report-junit`. |

## CTRF reports

The CTRF report creates a JSON file that uses the [Common Test Report Format](https://ctrf.io) for a test session. This extension requires the [Microsoft.Testing.Extensions.CtrfReport](https://nuget.org/packages/Microsoft.Testing.Extensions.CtrfReport) NuGet package.

> [!NOTE]
> Available in MTP starting with version 2.3.0. This extension is experimental, and its options and output format might change in a future version.

### Manual registration

```csharp
var builder = await TestApplication.CreateBuilderAsync(args);
builder.AddCtrfReportProvider();
```

### Options

| Option | Description |
|---|---|
| `--report-ctrf` | Generates the CTRF JSON report. |
| `--report-ctrf-filename` | The name of the generated CTRF JSON report. The value must end with `.json`. The default is `<UserName>_<MachineName>_<assembly>_<tfm>_<timestamp>.ctrf.json`. To customize the name, see [Report file names](#report-file-names). Requires `--report-ctrf`. |

Starting with MTP 2.4, CTRF preserves every result when multiple tests use the same UID. It also includes per-test and prior-attempt attachments and infers their MIME types from file names.

For retried tests, CTRF correlates attempts only when the relationship is unambiguous. It then records earlier attempts in `retryAttempts`, sets `retries`, and marks a later successful result as `flaky: true`. Ambiguous same-UID results remain separate so the report doesn't associate diagnostics with the wrong test.

Starting with MTP 2.5 preview, `testId` derives from the framework's complete MTP test node UID. The reporter escapes values in its reserved identity namespaces and uses a deterministic SHA-256 identity for long UIDs instead of truncating them. Each reported execution receives a new UUID in `executionId`, and earlier retry attempts receive their own `attemptId`. The compatibility field `extra.uid` retains the original MTP UID. Attachment paths remain opaque values and can point to local files that a remote consumer can't access.

The terminal summary identifies flaky and retried tests. TRX and JUnit reports keep one final result per test instead of recording every attempt.

### CTRF schema versions

The Microsoft.Testing.Extensions.CtrfReport 2.x packages, including 2.5.3, keep their documented CTRF 0.2.0 report semantics. Starting with version 3.0, the package uses the [CTRF 0.3.0 schema](https://github.com/ctrf-io/ctrf/blob/v0.3.0/spec/ctrf.md) by default. The public registration API and the command-line options are unchanged.

In CTRF 0.3.0 reports, a failed attempt with an available structured comparison includes one `assertionFailures` entry with producer-formatted `expected` and `actual` strings. An unavailable side is omitted. Each attempt keeps its own entries, so earlier failures stay in `retryAttempts` instead of appearing on a later passing result. The overall `message` and `trace` stay on the enclosing result.

When you merge reports, the merged report declares CTRF 0.3.0 if any input declares 0.3.0. The merger still accepts compatible earlier reports from this extension.

With MSTest.Sdk, the CTRF extension stays opt-in. To include it, set `<EnableMicrosoftTestingExtensionsCtrfReport>true</EnableMicrosoftTestingExtensionsCtrfReport>` in the project file.

## Azure DevOps reports

The Azure DevOps report extension integrates MTP test runs with Azure Pipelines. It formats errors and warnings for pipeline logs, adds annotations for failed and skipped tests, creates a Markdown job summary, and can group output by test assembly. The extension can also identify flaky or quarantined failures, upload test artifacts, and stream results to an Azure DevOps test run.

When you host your code on GitHub but run tests on Azure Pipelines agents, failure annotations can appear directly in the GitHub pull request:

![Error annotation in GitHub PR files view](./media/test-azdoreport-failure.png)

This extension requires the [Microsoft.Testing.Extensions.AzureDevOpsReport](https://nuget.org/packages/Microsoft.Testing.Extensions.AzureDevOpsReport) NuGet package.

### Manual registration

```csharp
var builder = await TestApplication.CreateBuilderAsync(args);
builder.TestHost.AddAzureDevOpsProvider();
```

### Options

| Option | MTP version | Description |
|---|---|---|
| `--report-azdo` | 1.9.0 | Enables the Azure DevOps report generator. Errors and warnings are written to the output in a format that Azure DevOps understands. |
| `--report-azdo-severity` | 1.9.0 | Severity to use for reported events. Valid values are `error` (default) and `warning`. |
| `--report-azdo-groups` | 2.4.0 | Enables or disables per-assembly log groups. When enabled, each test assembly's output appears in a collapsible section of the Azure Pipelines log. Valid values are `on` and `off`. MTP 2.4.0 preview builds default to `on`; the stable MTP 2.4.0 release defaults to `off`. Requires `--report-azdo`. |
| `--report-azdo-annotations` | 2.4.0 | Enables or disables annotations for failed and skipped tests. Valid values are `on` (default) and `off`. Requires `--report-azdo`. |
| `--report-azdo-flaky-history` | 2.3.0 | Queries Azure DevOps test result history for the past N days (1-90) and annotates reported failures with flakiness context. Requires `--report-azdo`. |
| `--report-azdo-demote-known-flaky` | 2.3.0 | Demotes failures that are flaky enough in the Azure DevOps history window (default threshold is 25%) from errors to warnings. Requires `--report-azdo` and `--report-azdo-flaky-history`. |
| `--report-azdo-slow-test-history` | 2.3.0 | Queries Azure DevOps test result history for the specified number of days and lowers the per-test still-running threshold for tests with a known short runtime. Accepts exactly one integer from 1 through 90. With enough historical samples, the threshold is the lower of 60 seconds and the historical p99 duration multiplied by the configured multiplier. Requires `--report-azdo`. |
| `--report-azdo-slow-test-history-min-sample` | 2.3.0 | Sets the minimum number of historical samples required before the extension uses a test's history to adjust its slow-test threshold or add history details to slow-test output lines. Accepts exactly one integer greater than or equal to 1. The default is 10. Requires `--report-azdo-slow-test-history`. |
| `--report-azdo-slow-test-history-multiplier` | 2.3.0 | Sets the multiplier applied to a test's historical p99 duration to calculate its slow-test threshold. Accepts exactly one invariant-culture floating-point value greater than 0 and at most 10,000. The default is 3. Requires `--report-azdo-slow-test-history`. |
| `--report-azdo-quarantine-file` | 2.3.0 | Path to a text file that lists quarantined test fully qualified names or glob patterns. Matching failures are reported as warnings. Requires `--report-azdo`. |
| `--report-azdo-summary` | 2.3.0 | Writes a Markdown job summary at the end of the test run and uploads it through `##vso[task.uploadsummary]`. An optional file path argument overrides the default location (`{testResultsDir}/azdo-summary-{assembly}-{tfm}-{arch}.md`). Requires `--report-azdo`. |
| `--report-azdo-stackframe-filter` | 2.3.0 | Adds regex patterns, matched against the fully qualified type prefix of each stack frame, that are skipped when the extension locates the user's call site to annotate. The option is repeatable, up to 16 patterns, and each pattern is compiled with a 500-ms match timeout. These patterns are additive to the extension's built-in MSTest assertion-implementation prefixes. Requires `--report-azdo`. |
| `--report-azdo-upload-artifacts` | 2.3.0 | Uploads test result files and/or adds build tags to Azure DevOps. Valid values are `off` (default), `tags-only`, `files`, and `all`. |
| `--report-azdo-upload-artifact-include` | 2.3.0 | Includes files in the Azure DevOps artifact upload using glob patterns relative to the test results directory. Defaults to `**/*`. Requires `--report-azdo-upload-artifacts` to be a value other than `off`. |
| `--report-azdo-upload-artifact-exclude` | 2.3.0 | Excludes files from the Azure DevOps artifact upload using glob patterns relative to the test results directory. Requires `--report-azdo-upload-artifacts` to be a value other than `off`. |
| `--report-azdo-upload-artifact-name` | 2.3.0 | Overrides the Azure DevOps artifact container name. Defaults to `TestResults_{assemblyName}_{tfm}`. Requires `--report-azdo-upload-artifacts` to be a value other than `off`. |
| `--publish-azdo-test-results` | 2.3.0 | Streams results to an Azure DevOps test run as tests complete. The build's **Tests** tab lists the completed run. |
| `--publish-azdo-run-name` | 2.3.0 | Sets a custom Azure DevOps test run name for live test-result publishing. Requires `--publish-azdo-test-results`. |

> [!WARNING]
> Don't enable groups when multiple test assemblies run in parallel. Azure DevOps `##[group]` and `##[endgroup]` formatting commands are sequential and anonymous. Concurrent assembly output can interleave, cause incorrect group nesting, and put lines under the wrong assembly. If you use an MTP 2.4.0 preview build, pass `--report-azdo-groups off` to disable groups. The stable MTP 2.4.0 release disables groups by default. Pass `--report-azdo-groups on` only for a single assembly or serialized assembly execution.

> [!NOTE]
> The **MTP version** column lists the first MTP version that contains each option. The Azure DevOps extension itself became stable in MTP 1.9.0 with `--report-azdo` and `--report-azdo-severity`; the remaining options were added in MTP 2.3.0 or 2.4.0.

The extension automatically detects that it runs in a continuous integration (CI) environment by checking the `TF_BUILD` environment variable.

> [!IMPORTANT]
> Azure DevOps history queries require `TF_BUILD=true`, `SYSTEM_COLLECTIONURI`, `SYSTEM_TEAMPROJECT`, `SYSTEM_ACCESSTOKEN`, and `BUILD_DEFINITIONID`. If any value is missing, MTP continues without history data, skips flaky-history annotations, and uses the static 60-second threshold for slow-test lines.
>
> Live publishing with `--publish-azdo-test-results` requires `TF_BUILD=true`, `SYSTEM_COLLECTIONURI`, `SYSTEM_TEAMPROJECT`, `SYSTEM_ACCESSTOKEN`, and `BUILD_BUILDID`. If any value is missing or invalid, MTP warns and doesn't publish the test run.

Starting with MTP 2.4.0, Azure DevOps Markdown summaries aggregate results across every test module in a `dotnet test` invocation. Cross-module aggregation also requires the .NET 11 SDK or later. When you also enable code coverage, the summary includes covered and total counts, percentages, threshold results, and an indicator when coverage data is partial.

Starting with MTP 2.5 preview, the summary also presents pass rates, flaky-test history, duration comparisons, test dependency edges, focused failure diagnostics, and a compact deterministic layout for multi-module runs.

Starting with MTP 3.0, the summary groups skipped tests by skip reason and execution platform, and renders the groups as wrapping list entries instead of tables. A single-module summary shows the shared module and platform context once. The summary also distinguishes elapsed time from cumulative test time, and explains runner-policy exits separately from failed test results.

Starting with MTP 2.4, live publishing automatically uploads file attachments for unsuccessful results to Azure DevOps test results. Unsuccessful outcomes include failed, errored, timed-out, and canceled results.

When a result supplies standard output or standard error, the extension can attach up to 256 KiB of each inline stream. Each file-backed attachment has a 16-MiB limit.

The extension also uploads run-level `.coverage`, `.cobertura.xml`, and `.opencover.xml` files as code coverage attachments. These test-run and result attachments are separate from `--report-azdo-upload-artifacts`, which uploads selected files as Azure Pipelines build artifacts.

For retried tests, Azure DevOps publishes prior attempts as subresults and attaches each attempt's artifacts to the subresult that produced them. If safe retry correlation isn't available, the extension publishes a separate result instead of dropping it.

When live publishing creates the run, it prints the run URL so you can follow results before completion. It also sends `pipelineReference` and the start date when the pipeline environment provides them. The build's **Tests** tab doesn't list an in-progress run; it lists the run after completion.

## GitHub Actions reports

The GitHub Actions report emits GitHub Actions-native workflow commands so test runs produce a first-class experience on the runner: per-assembly log groups, failed and skipped test annotations (surfaced in the workflow **Annotations** tab and, when the source location resolves, on the pull request's **Files changed** diff), a Markdown job summary appended to the file referenced by `GITHUB_STEP_SUMMARY`, and slow-test notices.

This extension requires the [Microsoft.Testing.Extensions.GitHubActionsReport](https://www.nuget.org/packages/Microsoft.Testing.Extensions.GitHubActionsReport) NuGet package.

The extension activates only when the run is on GitHub Actions (the `GITHUB_ACTIONS` environment variable is `true`) and the `--report-gh` switch is set; otherwise it does nothing. When active, each feature is enabled by default and can be turned off individually with its `--report-gh-*` option.

> [!IMPORTANT]
> The `--report-gh` option belongs to `Microsoft.Testing.Extensions.GitHubActionsReport`. The [GitHubActionsTestLogger](https://www.nuget.org/packages/GitHubActionsTestLogger) package provides a different option, `--report-github`. The options aren't aliases and work only when the test project registers the package that owns the option.

> [!NOTE]
> The extension is available starting with MTP 2.3.0. Starting with MTP 2.4.0, its public entry points are no longer experimental.

### Manual registration

```csharp
var builder = await TestApplication.CreateBuilderAsync(args);
builder.AddGitHubActionsProvider();
```

### Options

| Option | MTP version | Description |
|---|---|---|
| `--report-gh` | 2.3.0 | Enables the GitHub Actions report generator so test runs emit workflow commands. Requires the run to be on GitHub Actions. |
| `--report-gh-groups` | 2.3.0 | Enables or disables per-assembly log groups. Valid values are `on` (default) and `off`. Requires `--report-gh`. |
| `--report-gh-annotations` | 2.3.0 | Enables or disables annotations for failed and skipped tests. Valid values are `on` (default) and `off`. Requires `--report-gh`. |
| `--report-gh-step-summary` | 2.3.0 | Controls whether the extension writes a Markdown job summary to the file referenced by `GITHUB_STEP_SUMMARY`. Valid values are `on` (default), `off`, and, starting with MTP 2.4.0, `on-failure`. Requires `--report-gh`. |
| `--report-gh-step-summary-sections` | 2.4.0 | Selects summary content. Valid values are `test-results`, `slow-tests`, `coverage`, and `all` (default). Requires `--report-gh` and a summary mode other than `off`. |
| `--report-gh-failure-details` | 2.4.0 | Enables or disables bounded failure details in the job summary. Use `on` (default) or `off`. Details include the message, exception type, source location, and stack trace when available. Starting with MTP 3.0, details also include the captured standard output and standard error of each failed test. Requires `--report-gh`. |
| `--report-gh-attachments` | 3.0 | Copies attachments declared by failed tests, plus an `attachments.json` manifest, into the specified absolute directory so that a later workflow step can upload them. For more information, see [Publish failed-test attachments](#publish-failed-test-attachments). Requires `--report-gh`. |
| `--report-gh-history` | 2.4.0 | Reads and updates a bounded local test-history snapshot at the specified file path. The workflow must download the previous snapshot before the run and upload the updated file afterward. Requires `--report-gh`. |
| `--report-gh-history-window` | 2.4.0 | Sets the retained history window from 1 through 90 days. The default is 30 days. Requires `--report-gh-history`. |
| `--report-gh-history-window-runs` | 3.0 | Limits flaky-test context to the most recent 1 through 1,000 run attempts for each test within the day-based history window. The default uses all retained attempts. A GitHub Actions rerun attempt counts separately. Requires `--report-gh-history`. |
| `--report-gh-slow-test-notices` | 2.3.0 | Enables or disables slow-test notices. Valid values are `on` (default) and `off`. Requires `--report-gh`. |
| `--report-gh-slow-test-threshold` | 2.3.0 | The duration a test can run before a slow-test notice is emitted. Accepts a bare number of seconds or a value with a unit suffix such as `90s`, `2m`, or `1.5h`. The default is `60s`. Requires `--report-gh`. |

Starting with MTP 2.4.0, GitHub Actions Markdown summaries aggregate results across every test module in a `dotnet test` invocation. Cross-module aggregation also requires the .NET 11 SDK or later. When you also enable code coverage, select `coverage` or `all` to include covered and total counts, percentages, threshold results, and an indicator when coverage data is partial.

Failure details stay within bounded message, stack, failure-count, and whole-summary budgets. When content exceeds a limit, the report truncates or condenses it and states that reduction in the summary.

Starting with MTP 3.0, failure details show captured standard output and standard error in separate blocks, in both standalone and aggregated summaries. Empty streams are omitted. Each stream is clipped at 4,000 characters or 30 lines. If the full details don't fit in the summary budget, the test remains listed by name.

### Tests that pass after earlier failures

Starting with MTP 3.0, when you enable `--report-gh-history`, the `test-results` summary section lists tests that pass in the current run but failed earlier within the history window. Each entry shows the prior passed and failed attempt counts. Skipped attempts are excluded from those counts. This context doesn't change the test result or the retry-recovered flaky count, and a fixed test can also have earlier failures. No history is available before snapshots were first retained. Existing history snapshots, including those written by version 2.5.3, can be reused.

In an aggregated multi-module run, older reporters don't provide the data for this section. To include a module's passing tests with earlier failures, upgrade that module's reporter to MTP 3.0.

### Publish failed-test attachments

Starting with MTP 3.0, pass `--report-gh-attachments <directory>` with an absolute directory path to copy attachments that failed tests declare into a staging directory. For example, MSTest attaches files that you add with `TestContext.AddResultFile`. Attachments from passing, skipped, and superseded in-process retry results aren't collected. Session-level artifacts, including crash and hang dumps, aren't covered by this option.

The extension doesn't authenticate to GitHub or upload files. Add an upload step, such as [actions/upload-artifact](https://github.com/actions/upload-artifact), after the test step. The following example stages attachments and uploads them:

```yaml
steps:
  - name: Run tests
    run: dotnet test --report-gh --report-gh-attachments "${{ runner.temp }}/mtp-attachments"

  - name: Upload failed-test attachments
    id: attachments
    if: always() && !cancelled()
    uses: actions/upload-artifact@v7
    with:
      name: test-attachments-${{ github.job }}-${{ strategy.job-index }}-${{ github.run_attempt }}
      path: ${{ runner.temp }}/mtp-attachments
      if-no-files-found: ignore
      retention-days: 7
```

With the .NET 8 or .NET 9 SDK, add `--` before the platform options. To link the archive from the job summary, add a later step that reads the upload step's `artifact-url` output.

Each test session writes a unique directory that contains the staged files and an `attachments.json` manifest (schema version 1). The manifest identifies the assembly, target framework, architecture, session, retry attempt, and each test's UID, fully qualified name, and display name. Each attachment records its file name, archive-relative path, size, and status. Missing or unreadable files and exceeded limits are reported as warnings without changing the test verdict.

Staging is limited to 25 MiB per file, 250 MiB and 1,000 attachment entries per module, and 10 files per failed test.

> [!WARNING]
> Attachments can contain sensitive data, and uploaded artifacts are accessible to people with read access to the repository. Before you opt in, review what your tests attach and choose an appropriate retention period.
