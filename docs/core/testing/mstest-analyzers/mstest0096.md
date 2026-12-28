---
title: "MSTEST0096: Remove redundant CombinatorialValues attribute"
description: "Learn about code analysis rule MSTEST0096: Remove redundant CombinatorialValues attribute"
ms.date: 12/26/2026
f1_keywords:
- MSTEST0096
- CombinatorialDataRecommendationsAnalyzer
helpviewer_keywords:
- CombinatorialDataRecommendationsAnalyzer
- MSTEST0096
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
dev_langs:
- CSharp
- VB
---
# MSTEST0096: Remove redundant CombinatorialValues attribute

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0096 |
| **Title** | Remove redundant CombinatorialValues attribute |
| **Category** | Usage |
| **Fix is breaking or non-breaking** | Non-breaking |
| **Enabled by default** | Yes |
| **Default severity** | Info |
| **Introduced in version** | 5.0.0 |
| **Is there a code fix** | No |

## Cause

A `[CombinatorialValues]` attribute on a parameter of a `[CombinatorialData]` test method lists exactly the values that MSTest already infers for the parameter type, in the same order.

## Rule description

`[CombinatorialData]` infers parameter values for some types: `true` and `false` for `bool`, `0` and `1` for `int`, each declared member for an enum, and `null` followed by the underlying values for a nullable version of these types. For an enum, the inferred order follows the numeric value of each member as an unsigned number.

When a `[CombinatorialValues]` attribute repeats the inferred values in the same order, and it's the only value provider on the parameter, the attribute is redundant. Removing it produces the same test cases.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting.Combinatorial;

[TestMethod]
[CombinatorialData]
public void Format_Succeeds([CombinatorialValues(true, false)] bool indent) // MSTEST0096
{
}
```

## How to fix violations

Remove the `[CombinatorialValues]` attribute:

```csharp
[TestMethod]
[CombinatorialData]
public void Format_Succeeds(bool indent)
{
}
```

## When to suppress warnings

You can suppress warnings from this rule when you want the values to stay visible next to the parameter.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0096
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0096
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0096.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).

## See also

- [`CombinatorialDataAttribute`](../unit-testing-mstest-writing-tests-data-driven.md#combinatorialdataattribute)
- [MSTEST0092: Combinatorial test data should be valid](mstest0092.md)
- [MSTEST0095: Use CombinatorialData instead of exhaustive DataRow attributes](mstest0095.md)
