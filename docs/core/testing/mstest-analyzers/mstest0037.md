---
title: "MSTEST0037: Use proper 'Assert' methods"
description: "Learn about code analysis rule MSTEST0037: Use proper 'Assert' methods."
ms.date: 12/26/2026
ai-usage: ai-assisted
f1_keywords:
- MSTEST0037
- UseProperAssertMethodsAnalyzer
helpviewer_keywords:
- UseProperAssertMethodsAnalyzer
- MSTEST0037
author: Youssef1313
ms.author: ygerges
---
# MSTEST0037: Use proper 'Assert' methods

| Property                            | Value                        |
|-------------------------------------|------------------------------|
| **Rule ID**                         | MSTEST0037                   |
| **Title**                           | Use proper 'Assert' methods  |
| **Category**                        | Usage                        |
| **Fix is breaking or non-breaking** | Non-breaking                 |
| **Enabled by default**              | Yes                          |
| **Default severity**                | Info (Warning in 4.0)        |
| **Introduced in version**           | 3.7.0                        |
| **Is there a code fix**             | Yes                          |

## Cause

The use of <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert> methods in a specific way when there is a better alternative.

## Rule description

There are multiple cases where you get this warning:

- The use of `Assert.IsTrue(<expression> == null)` (with all combinations, like `IsFalse`, `!= null`, `is null`, or `is not null`).

    Using `Assert.IsNull(<expression>)` or `Assert.IsNotNull(<expression>)` is a better alternative.

- The use of `Assert.IsTrue(<expression1> == <expression2>)` (with all combinations, like `IsFalse` or `!=`).

    Using `Assert.AreEqual(<expression1>, <expression2>)` or `Assert.AreNotEqual(<expression1>, <expression2>)` is a better alternative.

- The use of `Assert.AreEqual(true, <expression>)` or `Assert.AreEqual(false, <expression>)`.

    Using `Assert.IsTrue(<expression>)` or `Assert.IsFalse(<expression>)` is a better alternative.

- The use of `Assert.AreEqual(null, <expression>)` or `Assert.AreNotEqual(null, <expression>)`.

    Using `Assert.IsNull(<expression>)` or `Assert.IsNotNull<expression>` is a better alternative.

In many cases, the better alternatives provide better messages when they fail and are also easier to read.

### Additional suggestions in MSTest 5.0

Starting with MSTest 5.0, the rule also suggests dedicated assertions for the following patterns:

| Pattern | Suggested assertion |
|---------|---------------------|
| `Assert.IsTrue(x is T)` | `Assert.IsInstanceOfType<T>(x)` |
| `Assert.IsFalse(x is T)` or `Assert.IsTrue(x is not T)` | `Assert.IsNotInstanceOfType<T>(x)` |
| `Assert.IsTrue(ReferenceEquals(a, b))` | `Assert.AreSame(a, b)` |
| `Assert.IsFalse(ReferenceEquals(a, b))` | `Assert.AreNotSame(a, b)` |
| `Assert.IsTrue(Regex.IsMatch(input, pattern))` or `Assert.IsTrue(regex.IsMatch(input))` | `Assert.MatchesRegex(pattern, input)` or `Assert.MatchesRegex(regex, input)` |
| `Assert.IsFalse(Regex.IsMatch(input, pattern))` | `Assert.DoesNotMatchRegex(pattern, input)` |
| `Assert.IsTrue(x > 0)`, `Assert.IsTrue(0 < x)`, or `Assert.IsFalse(x <= 0)` | `Assert.IsPositive(x)` |
| `Assert.IsTrue(x < 0)`, `Assert.IsTrue(0 > x)`, or `Assert.IsFalse(x >= 0)` | `Assert.IsNegative(x)` |
| `Assert.IsTrue(1 <= x && x <= 10)` | `Assert.IsInRange(1, 10, x)` |
| `Assert.IsTrue(items.All(i => i is T))`, where `items` is an array | `Assert.AreAllOfType<T>(items)` |
| `Assert.IsTrue(items.All(predicate))` | `Assert.ContainsOnly(predicate, items)` |

The code fix keeps the message argument when it rewrites the call. To avoid changing behavior, the rule skips these suggestions in some cases:

- Type checks that use pattern designations or property patterns, such as `x is T t`.
- Reference-identity checks on value types or `null` literals, or between unrelated types.
- Regular-expression calls that pass options, a timeout, or a start position.
- Sign checks on `char`, and `Assert.IsFalse` sign checks on `float` or `double`, because `IsFalse(d <= 0)` passes for `NaN` while `IsPositive(double.NaN)` fails. For `x >= 0`, the rule keeps suggesting `Assert.IsGreaterThanOrEqualTo`.
- Range checks that use floating-point values, non-constant bounds, or bounds where the minimum is greater than the maximum.
- `Assert.IsFalse(items.All(...))` and `Queryable.All` calls.
- Calls where the referenced version of MSTest doesn't provide the suggested assertion.

`Assert.ContainsOnly` reports the index and value of the first element that doesn't match the predicate, which makes failures easier to diagnose than a plain `false` from `Assert.IsTrue`.

## How to fix violations

Use the better alternative method.

## When to suppress warnings

If the assert is intended to verify the behavior of a user-defined operator, you can and should suppress the warning.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0037
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0037
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0037.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).
