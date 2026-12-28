---
title: "MSTEST0089: Do not combine 'DisplayName' and 'ArgumentsDisplayName'"
description: "Learn about code analysis rule MSTEST0089: Do not combine 'DisplayName' and 'ArgumentsDisplayName'"
ms.date: 12/26/2026
f1_keywords:
- MSTEST0089
- ConflictingDataRowDisplayNamesAnalyzer
helpviewer_keywords:
- ConflictingDataRowDisplayNamesAnalyzer
- MSTEST0089
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
dev_langs:
- CSharp
- VB
---
# MSTEST0089: Do not combine 'DisplayName' and 'ArgumentsDisplayName'

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0089 |
| **Title** | Do not combine 'DisplayName' and 'ArgumentsDisplayName' |
| **Category** | Usage |
| **Fix is breaking or non-breaking** | Non-breaking |
| **Enabled by default** | Yes |
| **Default severity** | Warning |
| **Introduced in version** | 4.5.0 |
| **Is there a code fix** | No |

## Cause

A `[DataRow]` attribute or a `TestDataRow<T>` object initializer sets both `DisplayName` and `ArgumentsDisplayName` to constant values.

## Rule description

`DisplayName` replaces the entire name of a test case. `ArgumentsDisplayName` replaces only the argument part of the generated name. When you set both, `DisplayName` wins and MSTest ignores `ArgumentsDisplayName`, so the label you wrote never appears in test results.

The rule reports the conflict in the following cases:

- A `[DataRow]` attribute sets non-empty `DisplayName` and `ArgumentsDisplayName` values.
- A `new TestDataRow<T>(...) { ... }` object initializer sets `ArgumentsDisplayName` to a non-empty value and also sets `DisplayName`. For `TestDataRow<T>`, an empty or whitespace `DisplayName` still overrides the name, so the rule reports it. A `null` `DisplayName` isn't reported.

The order of the named arguments or initializer properties doesn't matter. The rule doesn't report values that aren't compile-time constants, attributes that derive from `DataRowAttribute`, or generated code.

```csharp
[TestMethod]
[DataRow(1, 2, DisplayName = "Small values", ArgumentsDisplayName = "one and two")] // MSTEST0089
public void Add_ReturnsSum(int left, int right)
{
}
```

## How to fix violations

Keep only the property that produces the name you want:

- To keep the current test case name, remove `ArgumentsDisplayName`.
- To keep the generated method name and use your label for the arguments, remove `DisplayName`.

```csharp
[TestMethod]
[DataRow(1, 2, ArgumentsDisplayName = "one and two")]
public void Add_ReturnsSum(int left, int right)
{
}
```

## When to suppress warnings

Don't suppress warnings from this rule. The ignored `ArgumentsDisplayName` value has no effect on the test case name.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0089
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0089
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0089.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).

## See also

- [Custom display names](../unit-testing-mstest-writing-tests-data-driven.md#custom-display-names)
