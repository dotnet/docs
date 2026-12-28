---
title: "MSTEST0093: Test attribute values should be valid"
description: "Learn about code analysis rule MSTEST0093: Test attribute values should be valid"
ms.date: 12/26/2026
f1_keywords:
- MSTEST0093
- TestAttributeValuesShouldBeValidAnalyzer
helpviewer_keywords:
- TestAttributeValuesShouldBeValidAnalyzer
- MSTEST0093
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
dev_langs:
- CSharp
- VB
---
# MSTEST0093: Test attribute values should be valid

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0093 |
| **Title** | Test attribute values should be valid |
| **Category** | Usage |
| **Fix is breaking or non-breaking** | Non-breaking |
| **Enabled by default** | Yes |
| **Default severity** | Warning |
| **Introduced in version** | 5.0.0 |
| **Is there a code fix** | No |

## Cause

A `[Timeout]`, `[Retry]`, or `[ExpectedDuration]` attribute on a test or fixture method has a constant value that isn't valid.

## Rule description

Timeout, retry, and expected-duration attributes require valid values when a test or fixture uses them. The rule reports the following values:

| Attribute | Invalid value | Applies to |
|---|---|---|
| `[Timeout]` | A timeout of `0` or less. | Test methods and fixture methods: assembly, class, test, and global test initialize and cleanup methods. |
| `[Retry]` | A `maxRetryAttempts` value of `0` or less. | Test methods and test classes. |
| `[Retry]` | A `MillisecondsDelayBetweenRetries` value less than `-1`. | Test methods and test classes. |
| `[Retry]` | A `BackoffType` value that isn't a defined `DelayBackoffType` member, for example `(DelayBackoffType)42`. | Test methods and test classes. |
| `[ExpectedDuration]` | A `milliseconds` value of `0` or less. | Test methods. |

A `MillisecondsDelayBetweenRetries` value of `-1` is valid and makes MSTest wait indefinitely between retries. Lower values make the delay fail.

The rule doesn't report these attributes on methods or classes that MSTest doesn't use as tests or fixtures.

```csharp
[TestClass]
public sealed class OrderTests
{
    [TestMethod]
    [Timeout(0)] // MSTEST0093
    [Retry(0)] // MSTEST0093
    [ExpectedDuration(-1)] // MSTEST0093
    public void PlaceOrder_Succeeds()
    {
    }
}
```

## How to fix violations

Use positive values for timeouts, retry attempts, and expected durations. Use a retry delay of `-1` or greater, and a defined `DelayBackoffType` member.

```csharp
[TestClass]
public sealed class OrderTests
{
    [TestMethod]
    [Timeout(5_000)]
    [Retry(3, MillisecondsDelayBetweenRetries = 100, BackoffType = DelayBackoffType.Exponential)]
    [ExpectedDuration(500)]
    public void PlaceOrder_Succeeds()
    {
    }
}
```

## When to suppress warnings

Don't suppress warnings from this rule. MSTest can't apply an invalid timeout, retry, or expected-duration value as intended.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0093
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0093
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0093.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).

## See also

- [`TimeoutAttribute`](../unit-testing-mstest-writing-tests-controlling-execution.md#timeoutattribute)
- [`RetryAttribute`](../unit-testing-mstest-writing-tests-controlling-execution.md#retryattribute)
- [Expected duration](../unit-testing-mstest-writing-tests-controlling-execution.md#expected-duration)
- [MSTEST0094: Tests with a timeout should observe the cancellation token](mstest0094.md)
