---
title: "MSTEST0094: Tests with a timeout should observe the cancellation token"
description: "Learn about code analysis rule MSTEST0094: Tests with a timeout should observe the cancellation token"
ms.date: 12/26/2026
f1_keywords:
- MSTEST0094
- TestWithTimeoutShouldObserveCancellationTokenAnalyzer
helpviewer_keywords:
- TestWithTimeoutShouldObserveCancellationTokenAnalyzer
- MSTEST0094
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
dev_langs:
- CSharp
- VB
---
# MSTEST0094: Tests with a timeout should observe the cancellation token

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0094 |
| **Title** | Tests with a timeout should observe the cancellation token |
| **Category** | Usage |
| **Fix is breaking or non-breaking** | Non-breaking |
| **Enabled by default** | Yes |
| **Default severity** | Info |
| **Introduced in version** | 5.0.0 |
| **Is there a code fix** | No |

## Cause

A test method has a timeout but never observes the test cancellation token.

## Rule description

When a test times out, MSTest signals `TestContext.CancellationToken`. With [cooperative cancellation](../unit-testing-mstest-writing-tests-controlling-execution.md#cooperative-cancellation), MSTest waits for the test to stop. Otherwise, the abandoned test keeps running in the background. A test that never observes the token, for example by passing it to cancelable calls or checking it in loops, can't stop when its timeout expires.

The rule applies to test methods that have a positive `[Timeout]` value, with or without `CooperativeCancellation = true`. Non-positive timeout values are reported by [MSTEST0093](mstest0093.md) instead.

To make the rule also apply to test methods without a `[Timeout]` attribute, set the `mstest_test_timeout` analyzer option to match the global test timeout that you configure for your test run:

```ini
# .globalconfig or .editorconfig
mstest_test_timeout = 5000
```

You can also set an MSBuild property named `mstest_test_timeout` and make it visible to the analyzer:

```xml
<PropertyGroup>
  <mstest_test_timeout>5000</mstest_test_timeout>
</PropertyGroup>
<ItemGroup>
  <CompilerVisibleProperty Include="mstest_test_timeout" />
</ItemGroup>
```

The rule considers that a test observes the token when it does any of the following:

- Reads `TestContext.CancellationToken` or `TestContext.CancellationTokenSource`.
- Declares a trailing `CancellationToken` parameter, which MSTest supplies from the test context.
- Passes a `TestContext` instance to a helper method.

Passing `CancellationToken.None` or a new `CancellationTokenSource` that isn't linked to the test token doesn't count.

When a call in the test could receive the cancellation token, [MSTEST0049](mstest0049.md) already reports that call, so MSTEST0094 doesn't report the test. If you suppress MSTEST0049, MSTEST0094 reports the test instead.

```csharp
[TestClass]
public sealed class DownloadTests
{
    [TestMethod]
    [Timeout(10_000, CooperativeCancellation = true)]
    public void Download_Completes() // MSTEST0094
    {
        while (!downloader.IsComplete)
        {
            downloader.ProcessNextChunk();
        }
    }
}
```

## How to fix violations

Observe the test cancellation token. Pass it to cancelable calls, or check it in long-running loops:

```csharp
[TestClass]
public sealed class DownloadTests
{
    public TestContext TestContext { get; set; }

    [TestMethod]
    [Timeout(10_000, CooperativeCancellation = true)]
    public void Download_Completes()
    {
        while (!downloader.IsComplete)
        {
            TestContext.CancellationToken.ThrowIfCancellationRequested();
            downloader.ProcessNextChunk();
        }
    }
}
```

Alternatively, add a trailing `CancellationToken` parameter to the test method and use it.

## When to suppress warnings

You can suppress warnings from this rule when the test always finishes quickly after its timeout expires, or when it can't observe cancellation, for example because it only calls APIs that don't accept a cancellation token.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0094
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0094
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0094.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).

## See also

- [`TimeoutAttribute`](../unit-testing-mstest-writing-tests-controlling-execution.md#timeoutattribute)
- [Cooperative cancellation](../unit-testing-mstest-writing-tests-controlling-execution.md#cooperative-cancellation)
- [MSTEST0045: Use cooperative cancellation for timeout](mstest0045.md)
- [MSTEST0049: Flow TestContext cancellation token](mstest0049.md)
- [MSTEST0054: Use cancellation token from TestContext.CancellationToken](mstest0054.md)
