---
title: Microsoft.Testing.Platform (MTP) terminal output
description: Learn about the built-in terminal test reporter in MTP, including output modes, ANSI support, and progress indicators.
author: evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# Terminal output

The terminal test reporter is the built-in implementation of status and progress reporting to the terminal (console). It's part of the core **Microsoft.Testing.Platform (MTP)** and doesn't require any additional NuGet packages.

## Version requirements

The MTP versions in this article apply to the terminal reporter in the test application's `Microsoft.Testing.Platform` NuGet package. This reporter controls output when you run the application directly, such as with `dotnet run` or `dotnet MyTests.dll`.

When you use [MTP mode of `dotnet test`](./unit-testing-with-dotnet-test.md#mtp-mode-of-dotnet-test), the .NET SDK supplies its own terminal reporter. Terminal output features depend on the selected SDK version as well as any MTP package requirements. Updating the test application's MTP package doesn't update the SDK's reporter. For SDK-specific requirements, see [dotnet test with MTP](../tools/dotnet-test-mtp.md#version-requirements).

## Output modes

MTP supports these output modes:

- `Minimal` reports failed result blocks.
- `Normal` reports failed and skipped result blocks. It also contains the banner, warning messages, and run summary.
  ![Output with 1 failed test and a summary](./media/test-output-and-summary.png)

- `Detailed` reports all result blocks.
  ![Output with 1 failed, and 1 passed test and a summary](./media/test-output-and-summary-with-passed.png)

For direct execution, `Minimal` is available starting with MTP 2.4. With `dotnet test`, `Minimal` requires the .NET 11 SDK or later. The .NET 10 SDK accepts only `Normal` and `Detailed`, even if the test application references MTP 2.4 or later.

To check which SDK `dotnet test` uses, run `dotnet --version` from the directory where you run your tests. An SDK version pinned in [`global.json`](../tools/global-json.md) can select an older SDK even if you installed a newer one. You don't need to change the test project's target framework to use a newer SDK.

To use `Minimal` with an earlier SDK, run the test application directly with MTP 2.4 or later:

```dotnetcli
dotnet run --project MyTests.csproj -- --output Minimal
```

## ANSI

Internally there are 2 different output formatters that auto-detect the terminal capability to handle [ANSI escape codes](/windows/console/console-virtual-terminal-sequences).

- The ANSI formatter is used when the terminal is capable of rendering the escape codes.
- The non-ANSI formatter is used when the terminal can't handle the escape codes, when `--ansi off` is used, or when output is redirected.

The default is to auto-detect the capabilities. Starting with MTP 3.0, the foot and WezTerm terminals are recognized as ANSI-capable.

## Progress

A progress indicator is written to terminal. The progress indicator shows the number of passed tests, failed tests, and skipped tests, followed by the name of the tested assembly, its target framework, and architecture.

![A progress bar with 23 passed tests, 0 failed tests and 0 skipped tests](./media/test-progress-bar.png)

The progress bar is written based on the selected mode:

- ANSI, the progress bar is animated, sticking to the bottom of the screen and is refreshed every 500ms. The progress bar hides once test execution is done.
- non-ANSI, the progress bar is written to screen as is every 3 seconds. The progress remains in the output.

Starting with MTP 3.0, the terminal reporter also includes the following behavior:

- When the reporter can't move the cursor, it writes a heartbeat after 60 seconds without visible output. Earlier versions used 30 seconds. MTP measures the silence from visible reporter output, so hidden test results don't postpone the heartbeat. To change the interval, set the `MTP_PROGRESS_SILENCE_SECONDS` environment variable to a number of seconds, or set it to `0` to disable the heartbeat.
- The reporter shows a slow-test notice for a test that runs longer than 60 seconds. To change the threshold, set `platformOptions:slowTestThresholdSeconds` in [*testconfig.json*](microsoft-testing-platform-config.md#platform-options), or set it to `0` to disable the notice. The `MTP_PROGRESS_SLOW_TEST_SECONDS` environment variable takes precedence over *testconfig.json*.
- Without cursor control, the summary shows the run verdict and diagnostics for failing modules before the optional slow-test lists and artifacts. Interactive output keeps its existing summary order.
- Artifact headings show the number of artifact files.

### Direct console output and progress redraw

To animate the progress bar, the ANSI progress renderer takes control of the terminal cursor and repeatedly redraws the bottom of the screen. Any text that's written directly to `stdout` or `stderr` outside the test framework's capture path can be overwritten or removed during this redraw. For example, a `Console.WriteLine` call from assembly-level or session-level lifecycle code (such as a `Before(Assembly)` or `Before(TestSession)` hook), or from an extension, might flash briefly and then disappear when the progress bar refreshes.

This behavior is distinct from *captured* per-test standard output and standard error. Output that a test writes while it runs is captured by the framework and shown according to `--show-stdout` and `--show-stderr`, so the progress bar doesn't overwrite it.

If you author a test framework, attach captured text through [`StandardOutputProperty` and `StandardErrorProperty`](./microsoft-testing-platform-architecture-test-framework.md#captured-test-output). The platform doesn't automatically capture direct console writes from custom frameworks.

If your code must write directly to the console and you need that output to remain visible, disable progress (`--progress off` in MTP 2.3.0+, or `--no-progress` in versions before MTP 3.0). Alternatively, disable ANSI (`--ansi off` in MTP 2.3.0+, or `--no-ansi` in versions before MTP 3.0) to use the non-ANSI progress output, which appends new lines instead of redrawing in place and doesn't overwrite prior direct output.

## Options

| Option | MTP version | Description |
|---|---|---|
| `--no-progress` | — | Disables reporting progress to screen. Deprecated in MTP 2.3.0 and removed in MTP 3.0. Use `--progress off` instead. |
| `--progress` | 2.3.0 | Controls whether progress is shown. Valid values are `auto` (default), `on` (also accepts `true`, `enable`, `1`), and `off` (also accepts `false`, `disable`, `0`). |
| `--no-ansi` | — | Disables outputting ANSI escape characters to screen. Removed in MTP 3.0. Use `--ansi off` instead. |
| `--ansi` | 2.3.0 | Controls whether ANSI escape characters are emitted. Valid values are `auto` (default), `on` (also accepts `true`, `enable`, `1`), and `off` (also accepts `false`, `disable`, `0`). |
| `--output` | — | Specifies the output verbosity for test results. Valid values are `Minimal`, `Normal`, and `Detailed`. The default is `Normal`. `Minimal` requires MTP 2.4 or later for direct execution. For `dotnet test`, see [Output modes](#output-modes). |
| `--show-test-results <OUTCOME>` | 2.4.0 | Selects result blocks by outcome. Use `passed`, `failed`, `skipped`, `all`, or `none`. `failed` also includes errors, timeouts, and cancellations. With `dotnet test`, also requires the .NET 11 SDK or later. |
| `--show-stdout` | 2.2.1 | Determines when to show captured standard output of a test. Valid values are `All`, `Failed`, and `None`. Default is `Failed` starting with MTP 3.0, and `All` in earlier versions. |
| `--show-stderr` | 2.2.1 | Determines when to show captured error output of a test. Valid values are `All`, `Failed`, and `None`. Default is `Failed` starting with MTP 3.0, and `All` in earlier versions. |
| `--show-flaky-tests` | 2.4.0 | Controls the `flaky:` summary and the **Flaky tests** list for tests that pass after a retry. Use `on` or `off`; the default is `on`. Applies to MSTest `[Retry]` and the [retry extension](microsoft-testing-platform-retry.md). With `dotnet test`, also requires the .NET 11 SDK or later. |
| `--show-slowest-tests` | 2.4.0 | Shows the requested number of slowest tests in the summary. For a multi-module run, MTP reports the slowest tests for each module. With `dotnet test`, also requires the .NET 11 SDK or later. |

Combine `passed`, `failed`, and `skipped` with commas, spaces, or repeated `--show-test-results` options. Don't combine `all` or `none` with another value. An explicit `--show-test-results` value overrides the `--output` preset regardless of option order. The filter changes result blocks only; progress and summary counts remain unchanged.

> [!NOTE]
> A dash (—) in the **MTP version** column marks core options that aren't tied to a specific version because they've been available since the platform's initial releases.

> [!NOTE]
> Starting with MTP 2.3.0, when MTP detects that it runs inside an LLM or AI tool environment, it suppresses the startup banner. In MTP 2.3.0 through 2.x, it also changes the default of `--show-stdout` and `--show-stderr` from `All` to `Failed` in those environments to reduce noise. Starting with MTP 3.0, `Failed` is the default in every environment. To show captured output for every test, pass `--show-stdout all --show-stderr all`.
