---
title: "MSTEST0092: Combinatorial test data should be valid"
description: "Learn about code analysis rule MSTEST0092: Combinatorial test data should be valid"
ms.date: 12/26/2026
f1_keywords:
- MSTEST0092
- CombinatorialDataShouldBeValidAnalyzer
helpviewer_keywords:
- CombinatorialDataShouldBeValidAnalyzer
- MSTEST0092
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
dev_langs:
- CSharp
- VB
---
# MSTEST0092: Combinatorial test data should be valid

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0092 |
| **Title** | Combinatorial test data should be valid |
| **Category** | Usage |
| **Fix is breaking or non-breaking** | Non-breaking |
| **Enabled by default** | Yes |
| **Default severity** | Warning |
| **Introduced in version** | 5.0.0 |
| **Is there a code fix** | No |

## Cause

A test method marked with `[CombinatorialData]` has a parameter that MSTest can't generate values for, or a built-in combinatorial value provider has an invalid configuration.

## Rule description

`[CombinatorialData]` runs a test method once for every combination of its parameter values. Each parameter needs exactly one source of values: either a value provider attribute, such as `[CombinatorialValues]`, `[CombinatorialRange]`, or `[CombinatorialRandomData]`, or a type for which MSTest can infer the values. The attributes are in the `Microsoft.VisualStudio.TestTools.UnitTesting.Combinatorial` namespace.

The rule reports the following problems:

- **Multiple providers**: A parameter has more than one combinatorial value provider attribute, for example both `[CombinatorialValues]` and `[CombinatorialRange]`. The diagnostic is reported on the parameter.
- **Values can't be inferred**: A parameter has no value provider attribute, and its type isn't `bool`, `int`, an enum, or a nullable version of one of those types. The rule also reports `ref` parameters. A trailing `CancellationToken` parameter that's passed by value is allowed, because MSTest supplies it. The diagnostic is reported on the parameter.
- **Invalid range**: A `[CombinatorialRange]` attribute doesn't define a valid, non-empty range. For example, the count is less than 1, the step is 0, the step direction doesn't lead from the start value to the end value, or the range contains more than `int.MaxValue` values. The diagnostic is reported on the attribute.
- **Invalid random data**: A `[CombinatorialRandomData]` attribute has a `Count` less than 1, a `Minimum` greater than its `Maximum`, or bounds that contain fewer than `Count` distinct values. The rule checks only the values that you set explicitly. The diagnostic is reported on the attribute.

The rule catches these problems at build time instead of when MSTest tries to generate the test cases.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting.Combinatorial;

[TestClass]
public sealed class ParserTests
{
    [TestMethod]
    [CombinatorialData]
    public void Parse_Succeeds(
        [CombinatorialValues(1, 2), CombinatorialRange(0, 3)] int value, // MSTEST0092: Multiple providers.
        string text, // MSTEST0092: Values can't be inferred.
        [CombinatorialRange(0, 0)] int length) // MSTEST0092: Empty range.
    {
    }
}
```

## How to fix violations

Give each parameter exactly one valid source of values:

- Remove all but one value provider attribute from the parameter.
- For a type that MSTest can't infer, add a value provider attribute such as `[CombinatorialValues]`, or a custom attribute that implements `ICombinatorialValuesProvider`.
- Correct the `[CombinatorialRange]` or `[CombinatorialRandomData]` arguments so that they define a non-empty range.

```csharp
[TestMethod]
[CombinatorialData]
public void Parse_Succeeds(
    [CombinatorialValues(1, 2)] int value,
    [CombinatorialValues("a", "b")] string text,
    [CombinatorialRange(0, 3)] int length)
{
}
```

## When to suppress warnings

Don't suppress warnings from this rule. The reported parameter or attribute doesn't define a valid set of values for the test cases.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0092
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0092
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0092.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).

## See also

- [`CombinatorialDataAttribute`](../unit-testing-mstest-writing-tests-data-driven.md#combinatorialdataattribute)
- [MSTEST0095: Use CombinatorialData instead of exhaustive DataRow attributes](mstest0095.md)
- [MSTEST0096: Remove redundant CombinatorialValues attribute](mstest0096.md)
