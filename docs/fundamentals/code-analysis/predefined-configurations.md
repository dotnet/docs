---
title: Predefined configuration profiles (code analysis)
description: Learn about using predefined analysis modes and category properties to configure code analysis in .NET projects.
ms.date: 11/30/2026
---
# Predefined configuration profiles

Predefined configuration profiles make it quick and easy to enable specific categories of code quality rules, such as security, performance, or design rules. By configuring targeted categories, you can identify specific conditions and tailor analysis aggression to your project needs.

Starting in .NET 5, code analysis is built directly into the .NET SDK and is enabled by default for SDK-style projects that target .NET 5 or later. For SDK-style projects that target earlier versions of .NET, .NET Standard, or .NET Framework, set [`EnableNETAnalyzers`](../../core/project-sdk/msbuild-props.md#enablenetanalyzers) to `true`. For projects that don't use the SDK-style project format, see [Enable code analysis in legacy projects](overview.md#enable-code-analysis-in-legacy-projects).

For SDK-style projects, instead of manually copying individual EditorConfig or legacy rule set files from package cache directories, you configure predefined analysis profiles using MSBuild properties in your project file or a *Directory.Build.props* file.

## Analysis mode profiles

You can enable a predefined configuration profile across all rule categories using the [`<AnalysisMode>`](../../core/project-sdk/msbuild-props.md#analysismode) property. The following table shows the available values, listed in increasing order of the number of rules they enable:

[!INCLUDE [analysis-model-levels](includes/analysis-model-levels.md)]

For example, to enable the recommended profile for your project, add the following to your project file:

```xml
<PropertyGroup>
  <AnalysisMode>Recommended</AnalysisMode>
</PropertyGroup>
```

You can also specify a compound value with [`<AnalysisLevel>`](../../core/project-sdk/msbuild-props.md#analysislevel), such as `<AnalysisLevel>latest-Recommended</AnalysisLevel>`.

## Category-specific profiles

If you want to configure a specific rule category rather than changing all categories globally, use the corresponding [`<AnalysisMode<Category>>`](../../core/project-sdk/msbuild-props.md#analysismodecategory) property.

For example, to enable all security rules while keeping other categories at their default settings:

```xml
<PropertyGroup>
  <AnalysisModeSecurity>All</AnalysisModeSecurity>
</PropertyGroup>
```

The following table lists the MSBuild properties for each rule category:

| Property name | Rule category |
| --- | --- |
| `<AnalysisModeDesign>` | [Design rules](quality-rules/design-warnings.md) |
| `<AnalysisModeDocumentation>` | [Documentation rules](quality-rules/documentation-warnings.md) |
| `<AnalysisModeGlobalization>` | [Globalization rules](quality-rules/globalization-warnings.md) |
| `<AnalysisModeInteroperability>` | [Portability and interoperability rules](quality-rules/interoperability-warnings.md) |
| `<AnalysisModeMaintainability>` | [Maintainability rules](quality-rules/maintainability-warnings.md) |
| `<AnalysisModeNaming>` | [Naming rules](quality-rules/naming-warnings.md) |
| `<AnalysisModePerformance>` | [Performance rules](quality-rules/performance-warnings.md) |
| `<AnalysisModeReliability>` | [Reliability rules](quality-rules/reliability-warnings.md) |
| `<AnalysisModeSecurity>` | [Security rules](quality-rules/security-warnings.md) |
| `<AnalysisModeStyle>` | [Code-style (IDEXXXX) rules](style-rules/index.md) |
| `<AnalysisModeUsage>` | [Usage rules](quality-rules/usage-warnings.md) |

> [!NOTE]
> Unlike code-quality rules, code-style rules aren't analyzed during build by default. For `<AnalysisModeStyle>` to produce build diagnostics, also set [`EnforceCodeStyleInBuild`](../../core/project-sdk/msbuild-props.md#enforcecodestyleinbuild) to `true`.

## When to create an EditorConfig file

Create a physical *.editorconfig* file only when your scenario requires configuration beyond what predefined analysis profiles provide—for example, when you need to:

- Override the severity of individual rules within a profile (such as promoting a specific warning to an error or disabling a rule).
- Configure per-rule options, code-style preferences, or naming conventions.
- Apply different rule severities to specific folders or file patterns (such as test projects or generated code).

In general, if a predefined `<AnalysisMode>` or `<AnalysisMode<Category>>` profile meets your needs, you don't need to create an *.editorconfig* file. Putting those MSBuild properties in your project file or *Directory.Build.props* ensures the same analyzer settings apply to everyone building the project, without maintaining an extra configuration file as a separate source of truth.

When you do need an *.editorconfig* file, you can generate a code-style baseline using one of the following approaches:

1. In Visual Studio, navigate to **Tools** > **Options** > **Text Editor** > **C#** (or **Visual Basic**) > **Code Style** > **General**, and select **Generate .editorconfig file from settings**.
1. Alternatively, create a baseline configuration using the .NET CLI:

   ```dotnetcli
   dotnet new editorconfig
   ```

> [!NOTE]
> These options generate a code-style baseline rather than exporting the rules enabled by an analysis profile such as `Recommended`. To inspect the rules a profile enables, view the profile's *.globalconfig* file in the SDK as described in the [analysis mode table](#analysis-mode-profiles), or see the reference configurations in the [dotnet/roslyn-analyzers](https://github.com/dotnet/roslyn-analyzers) repository.
>
> Legacy `.ruleset` files are deprecated in SDK-style projects in favor of EditorConfig and MSBuild properties.

## See also

- [Overview of .NET code analysis](overview.md)
- [MSBuild code analysis properties](../../core/project-sdk/msbuild-props.md#code-analysis-properties)
- [Analyzer configuration](https://github.com/dotnet/roslyn-analyzers/blob/main/docs/Analyzer%20Configuration.md)
- [.NET code style rule options for EditorConfig](code-style-rule-options.md)
