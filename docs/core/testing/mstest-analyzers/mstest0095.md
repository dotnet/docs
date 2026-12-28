---
title: "MSTEST0095: Use CombinatorialData instead of exhaustive DataRow attributes"
description: "Learn about code analysis rule MSTEST0095: Use CombinatorialData instead of exhaustive DataRow attributes"
ms.date: 12/26/2026
f1_keywords:
- MSTEST0095
- CombinatorialDataRecommendationsAnalyzer
helpviewer_keywords:
- CombinatorialDataRecommendationsAnalyzer
- MSTEST0095
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
dev_langs:
- CSharp
- VB
---
# MSTEST0095: Use CombinatorialData instead of exhaustive DataRow attributes

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0095 |
| **Title** | Use CombinatorialData instead of exhaustive DataRow attributes |
| **Category** | Usage |
| **Fix is breaking or non-breaking** | Non-breaking |
| **Enabled by default** | Yes |
| **Default severity** | Info |
| **Introduced in version** | 5.0.0 |
| **Is there a code fix** | No |

## Cause

A test method's `[DataRow]` attributes list every combination of the values that `[CombinatorialData]` infers for its parameters, in the same order.

## Rule description

`[CombinatorialData]` generates the Cartesian product of the values for each test method parameter. For some parameter types, MSTest infers the values without an explicit provider:

| Parameter type | Inferred values |
|---|---|
| `bool` | `true`, `false` |
| `int` | `0`, `1` |
| Enum | Each declared member, ordered by its numeric value as an unsigned number. Members that share a value are listed separately. |
| Nullable version of one of these types | `null`, followed by the inferred values of the underlying type |

When `[DataRow]` attributes spell out the same combinations, a single `[CombinatorialData]` attribute expresses the same test cases more concisely and stays complete when you add an enum member.

The rule reports the test method only when all the following conditions are met:

- The method has at least two `[DataRow]` attributes, and none of them uses named arguments such as `DisplayName`.
- The method has no other test data source and no combinatorial value provider attributes on its parameters.
- The rows match the inferred Cartesian product exactly and in the same order. The last parameter varies fastest, for example `(true, 0)`, `(true, 1)`, `(false, 0)`, `(false, 1)`.

A trailing `CancellationToken` parameter is ignored. The rule doesn't report rows that are reordered, incomplete, duplicated, or customized. Order matters because MSTest derives the identifiers of discovered test cases from the row index. Replacing reordered rows with `[CombinatorialData]` would change the test case identities.

```csharp
[TestMethod]
[DataRow(true, true)]
[DataRow(true, false)]
[DataRow(false, true)]
[DataRow(false, false)]
public void Format_Succeeds(bool indent, bool sortKeys) // MSTEST0095
{
}
```

## How to fix violations

Replace the `[DataRow]` attributes with `[CombinatorialData]`:

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting.Combinatorial;

[TestMethod]
[CombinatorialData]
public void Format_Succeeds(bool indent, bool sortKeys)
{
}
```

## When to suppress warnings

You can suppress warnings from this rule when you want each case to be listed explicitly, for example to keep the cases visible next to the test.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0095
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0095
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0095.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).

## See also

- [`CombinatorialDataAttribute`](../unit-testing-mstest-writing-tests-data-driven.md#combinatorialdataattribute)
- [MSTEST0092: Combinatorial test data should be valid](mstest0092.md)
- [MSTEST0096: Remove redundant CombinatorialValues attribute](mstest0096.md)
