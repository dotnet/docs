---
title: MSTest code analysis
description: Learn about the MSTest code analysis.
author: evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# MSTest code analysis

*MSTest analysis* ("MSTESTxxxx") rules inspect your C# or Visual Basic test code for problems that affect test discovery, execution, reliability, and maintainability.

## Why these rules exist

MSTest calls your test and lifecycle methods, supplies their arguments, and waits for asynchronous work to finish. Rules such as [MSTEST0003](mstest0003.md) check that your code meets those execution requirements. Other rules detect mistakes that can hide failures, produce misleading results, or interfere with other tests.

Not every rule describes a runtime requirement. Design rules can express a project convention or a tradeoff. For example, [MSTEST0019](mstest0019.md) favors `TestInitialize` for asynchronous setup, while [MSTEST0020](mstest0020.md) favors constructors for synchronous setup of `readonly` fields. Both approaches are supported. Use each rule's **Rule description** and **When to suppress warnings** sections to understand its purpose and decide whether it fits your project.

## Editor support

The `MSTest.Analyzers` NuGet package reports diagnostics in supported editors and during builds. Starting with `MSTest.TestFramework` 3.7, the framework depends on this package. For earlier versions, use the `MSTest` metapackage or add an explicit package reference to `MSTest.Analyzers`.

Starting with MSTest 5.0, `MSTest.Analyzers` and its code fixes require Roslyn 4.14 or later. Roslyn is supplied by the compiler host, such as Visual Studio or the .NET SDK, and isn't bundled with the package. Use Visual Studio 2022 version 17.14 or later, or .NET SDK 9.0.300 or later. The requirement applies to the host, not to your test project's target framework. If you can't update the host, continue to use `MSTest.Analyzers` 4.x.

In Visual Studio, many rules have associated *code fixes* in the light bulb menu. Each rule page lists whether a code fix is available, but not every violation can be fixed automatically.

Code inserted by IntelliSense or another editor feature still needs to meet MSTest's requirements. Analyzers check the resulting code and can help you correct it; they don't configure the editor's completion or code-generation templates.

## MSTestAnalysisMode

Starting with MSTest 3.8, an MSBuild property named `MSTestAnalysisMode` is available to determine which analyzers are enabled at which severity.

> [!TIP]
> To see which rules are enabled at which severity for each mode, you can navigate to the package of the version of interest in NuGet cache, locate the `globalconfigs` directory, and open the `.globalconfig` file corresponding to the analysis mode.
> For more information on finding the NuGet cache directory, see [Managing the global packages, cache, and temp folders](/nuget/consume-packages/managing-the-global-packages-and-cache-folders). From that directory, locate `mstest.analyzers` directory, then the version (3.8 and higher), then `globalconfigs`.
> Alternatively, you can download the NuGet package of the version of interest from `nuget.org` and view it in NuGet Package Explorer (Windows app), or view directly in the [web app version of NuGet Package Explorer](https://nuget.info/packages/MSTest.Analyzers/).

The available values for this property:

- [`None`](#none)
- [`Default`](#default)
- [`Recommended`](#recommended)
- [`All`](#all)

### `None`

This value sets rules to `none` severity, except rules whose default severity is Error. [MSTEST0088](mstest0088.md) remains enabled as an error even in `None` mode. To configure individual rules, use `.editorconfig` or `.globalconfig` files.

### `Default`

This setting follows the default documented behavior for each rule.

- Rules that are enabled by default will use their default severity.
- Rules that are disabled by default will use `none` severity.

> [!NOTE]
> Rules that are enabled by default as warnings are violations that are expected to cause issues at runtime.

### `Recommended`

This is the mode most developers are expected to use. Rules that are enabled by default with Info (`suggestion`) severity are escalated to warnings. The following rules are escalated to errors in both `Recommended` and `All` modes:

- [MSTEST0003: Test methods should have valid layout](mstest0003.md).
- [MSTEST0043: Use retry attribute on test method](mstest0043.md).

Rules whose default severity is Error, such as [MSTEST0088](mstest0088.md), retain that severity.

### `All`

This mode is more aggressive than `Recommended`. Rules are enabled with at least Warning severity, except the opt-in rules listed below. Rules whose default severity is Error, such as [MSTEST0088](mstest0088.md), retain that severity. In addition, the following rules are escalated to errors:

- [MSTEST0003: Test methods should have valid layout](mstest0003.md).
- [MSTEST0043: Use retry attribute on test method](mstest0043.md).

> [!NOTE]
> The following rules are completely opt-in and are not enabled in `Default`, `Recommended`, or `All` modes:
>
> - [MSTEST0015: Test method should not be ignored](mstest0015.md)
> - [MSTEST0019: Prefer TestInitialize methods over constructors](mstest0019.md)
> - [MSTEST0020: Prefer constructors over TestInitialize methods](mstest0020.md)
> - [MSTEST0021: Prefer Dispose over TestCleanup methods](mstest0021.md)
> - [MSTEST0022: Prefer TestCleanup over Dispose methods](mstest0022.md)

## Rules by category

The analyzer rules are organized into the following categories:

### Design rules

[Design rules](design-rules.md) help you create and maintain test suites that adhere to proper design and good practices.

### Performance rules

[Performance rules](performance-rules.md) support high-performance testing.

### Suppression rules

[Suppression rules](suppression-rules.md) support suppressing diagnostics from other rules.

### Usage rules

[Usage rules](usage-rules.md) support proper usage of MSTest.

## Rules by concept

Find rules organized by common testing scenarios and concepts:

### Test structure & attributes

Rules that help ensure your test classes and methods are properly structured and decorated:

- [MSTEST0002](mstest0002.md) - Test class should be valid
- [MSTEST0003](mstest0003.md) - Test method should be valid
- [MSTEST0004](mstest0004.md) - Public types should be test classes
- [MSTEST0007](mstest0007.md) - Use attribute on test method
- [MSTEST0016](mstest0016.md) - Test class should have test method
- [MSTEST0029](mstest0029.md) - Public method should be test method
- [MSTEST0030](mstest0030.md) - Type containing test method should be a test class
- [MSTEST0036](mstest0036.md) - Do not use shadowing
- [MSTEST0041](mstest0041.md) - Use condition-based attributes with test class
- [MSTEST0044](mstest0044.md) - Prefer TestMethod over DataTestMethod
- [MSTEST0056](mstest0056.md) - TestMethodAttribute should set DisplayName correctly
- [MSTEST0057](mstest0057.md) - TestMethodAttribute should propagate source information
- [MSTEST0060](mstest0060.md) - Duplicate TestMethodAttribute
- [MSTEST0063](mstest0063.md) - Test class should have valid constructor
- [MSTEST0069](mstest0069.md) - Inherited `[TestClass]` is ignored by the MSTest source generator
- [MSTEST0071](mstest0071.md) - Test method should not specify a display name equal to its name
- [MSTEST0072](mstest0072.md) - `[AssemblyFixtureProvider]` isn't supported with ahead-of-time compilation
- [MSTEST0078](mstest0078.md) - `[DependsOn]` arguments should be valid
- [MSTEST0081](mstest0081.md) - `[TestFilterProvider]` should reference a valid test filter type
- [MSTEST0082](mstest0082.md) - A test class inherits a lifecycle or test method from a different MSTest version
- [MSTEST0085](mstest0085.md) - `[TestClass]` should not be applied to abstract classes
- [MSTEST0086](mstest0086.md) - Remove redundant test method attribute
- [MSTEST0088](mstest0088.md) - MSTest host test-class injection is not supported by the selected build mode
- [MSTEST0091](mstest0091.md) - Suppress CA1515 for public test classes

Related documentation: [Write tests with MSTest](../unit-testing-mstest-writing-tests.md)

### Async/await patterns

Rules for writing asynchronous test code correctly:

- [MSTEST0013](mstest0013.md) - AssemblyCleanup should be valid (includes async rules)
- [MSTEST0027](mstest0027.md) - Suppress async suffix for test methods
- [MSTEST0028](mstest0028.md) - Suppress async suffix for test fixture methods
- [MSTEST0039](mstest0039.md) - Use newer Assert.Throws methods (async variants)
- [MSTEST0040](mstest0040.md) - Avoid using asserts in async void context
- [MSTEST0045](mstest0045.md) - Use cooperative cancellation for timeout
- [MSTEST0049](mstest0049.md) - Flow TestContext CancellationToken
- [MSTEST0054](mstest0054.md) - Use CancellationToken property
- [MSTEST0064](mstest0064.md) - Prefer async assertion methods
- [MSTEST0067](mstest0067.md) - Avoid synchronously blocking calls in test code
- [MSTEST0094](mstest0094.md) - Tests with a timeout should observe the cancellation token

Related documentation: [TestContext](../unit-testing-mstest-writing-tests-testcontext.md)

### Data-driven testing

Rules for working with data-driven test scenarios:

- [MSTEST0007](mstest0007.md) - Use attribute on test method
- [MSTEST0014](mstest0014.md) - DataRow should be valid
- [MSTEST0018](mstest0018.md) - DynamicData should be valid
- [MSTEST0042](mstest0042.md) - Duplicate DataRow
- [MSTEST0052](mstest0052.md) - Avoid explicit DynamicDataSourceType
- [MSTEST0062](mstest0062.md) - Avoid out/ref test method parameters
- [MSTEST0087](mstest0087.md) - Avoid duplicated `DataRow` display names
- [MSTEST0089](mstest0089.md) - Do not combine `DisplayName` and `ArgumentsDisplayName`
- [MSTEST0092](mstest0092.md) - Combinatorial test data should be valid
- [MSTEST0095](mstest0095.md) - Use `CombinatorialData` instead of exhaustive `DataRow` attributes
- [MSTEST0096](mstest0096.md) - Remove redundant `CombinatorialValues` attribute

Related documentation: [Data-driven testing](../unit-testing-mstest-writing-tests-data-driven.md)

### Lifecycle & initialization

Rules for test initialization, cleanup, and lifecycle management:

- [MSTEST0008](mstest0008.md) - TestInitialize should be valid
- [MSTEST0009](mstest0009.md) - TestCleanup should be valid
- [MSTEST0010](mstest0010.md) - ClassInitialize should be valid
- [MSTEST0011](mstest0011.md) - ClassCleanup should be valid
- [MSTEST0012](mstest0012.md) - AssemblyInitialize should be valid
- [MSTEST0013](mstest0013.md) - AssemblyCleanup should be valid
- [MSTEST0019](mstest0019.md) - Prefer TestInitialize over constructors
- [MSTEST0020](mstest0020.md) - Prefer constructors over TestInitialize
- [MSTEST0021](mstest0021.md) - Prefer Dispose over TestCleanup
- [MSTEST0022](mstest0022.md) - Prefer TestCleanup over Dispose
- [MSTEST0034](mstest0034.md) - Use ClassCleanupBehavior.EndOfClass
- [MSTEST0047](mstest0047.md) - Suppress IDE0060 for unused TestContext parameter on initialize and cleanup methods
- [MSTEST0050](mstest0050.md) - Global test fixture should be valid
- [MSTEST0066](mstest0066.md) - `[Ignore]` should specify a justification

Related documentation: [Lifecycle](../unit-testing-mstest-writing-tests-lifecycle.md)

### Assertions

Rules for using assertion methods correctly and effectively:

- [MSTEST0006](mstest0006.md) - Avoid ExpectedException attribute
- [MSTEST0014](mstest0014.md) - DataRow should be valid
- [MSTEST0017](mstest0017.md) - Assertion args should be passed in correct order
- [MSTEST0023](mstest0023.md) - Do not negate boolean assertion
- [MSTEST0025](mstest0025.md) - Prefer Assert.Fail over always-false conditions
- [MSTEST0026](mstest0026.md) - Assertion args should avoid conditional access
- [MSTEST0032](mstest0032.md) - Review always-true assert condition
- [MSTEST0037](mstest0037.md) - Use proper assert methods
- [MSTEST0038](mstest0038.md) - Avoid Assert.AreSame with value types
- [MSTEST0039](mstest0039.md) - Use newer Assert.Throws methods
- [MSTEST0046](mstest0046.md) - Use Assert instead of StringAssert
- [MSTEST0051](mstest0051.md) - Assert.Throws should contain single statement
- [MSTEST0053](mstest0053.md) - Avoid Assert format parameters
- [MSTEST0058](mstest0058.md) - Avoid asserts in catch blocks
- [MSTEST0064](mstest0064.md) - Prefer async assertion methods
- [MSTEST0065](mstest0065.md) - Avoid Assert.AreEqual on collection types
- [MSTEST0068](mstest0068.md) - Use Assert instead of CollectionAssert
- [MSTEST0090](mstest0090.md) - Avoid enumerating queries for count or existence assertions

Related documentation: [Assertions](../unit-testing-mstest-writing-tests-assertions.md)

### TestContext

Rules for properly using the TestContext object:

- [MSTEST0005](mstest0005.md) - TestContext should be valid
- [MSTEST0024](mstest0024.md) - Do not store static TestContext
- [MSTEST0033](mstest0033.md) - Suppress non-nullable reference not initialized warning
- [MSTEST0047](mstest0047.md) - Suppress IDE0060 for the TestContext parameter
- [MSTEST0048](mstest0048.md) - TestContext property usage
- [MSTEST0049](mstest0049.md) - Flow TestContext CancellationToken
- [MSTEST0054](mstest0054.md) - Use CancellationToken property
- [MSTEST0094](mstest0094.md) - Tests with a timeout should observe the cancellation token

Related documentation: [TestContext](../unit-testing-mstest-writing-tests-testcontext.md)

### Parallel test safety

Rules that help parallel tests coordinate shared resources and avoid process-wide state:

- [MSTEST0073](mstest0073.md) - Prefer a constant for the `[ResourceLock]` resource key
- [MSTEST0074](mstest0074.md) - Test mutating process-global state should declare a resource lock
- [MSTEST0075](mstest0075.md) - Avoid changing the current directory in a parallelized test
- [MSTEST0076](mstest0076.md) - Avoid mutating process-wide culture in a parallelized test
- [MSTEST0077](mstest0077.md) - Avoid hardcoded or shared filesystem paths in a parallelized test

Related documentation: [Test execution and control](../unit-testing-mstest-writing-tests-controlling-execution.md), [TestContext](../unit-testing-mstest-writing-tests-testcontext.md)

### Test configuration

Rules for configuring test execution, parallelization, and other test settings:

- [MSTEST0001](mstest0001.md) - Use Parallelize attribute
- [MSTEST0015](mstest0015.md) - Test method should not be ignored
- [MSTEST0031](mstest0031.md) - Do not use System.ComponentModel.DescriptionAttribute
- [MSTEST0035](mstest0035.md) - Use DeploymentItem with test method or test class
- [MSTEST0043](mstest0043.md) - Use retry attribute on test method
- [MSTEST0045](mstest0045.md) - Use cooperative cancellation for timeout
- [MSTEST0055](mstest0055.md) - Do not ignore string method return value
- [MSTEST0059](mstest0059.md) - Use Parallelize attribute correctly
- [MSTEST0061](mstest0061.md) - Use OSCondition attribute instead of runtime check
- [MSTEST0070](mstest0070.md) - `[MemberCondition]` arguments should be valid
- [MSTEST0072](mstest0072.md) - `[AssemblyFixtureProvider]` isn't supported with ahead-of-time compilation
- [MSTEST0078](mstest0078.md) - `[DependsOn]` arguments should be valid
- [MSTEST0079](mstest0079.md) - Use ArchitectureCondition attribute instead of runtime checks
- [MSTEST0080](mstest0080.md) - Use CICondition attribute instead of environment checks
- [MSTEST0081](mstest0081.md) - `[TestFilterProvider]` should reference a valid test filter type
- [MSTEST0082](mstest0082.md) - A test class inherits a lifecycle or test method from a different MSTest version
- [MSTEST0083](mstest0083.md) - Use `[ExecutableCondition]` instead of `File.Exists` checks before `Process.Start`
- [MSTEST0084](mstest0084.md) - Platform compatibility attributes should be consistent with `[OSCondition]`
- [MSTEST0088](mstest0088.md) - MSTest host test-class injection is not supported by the selected build mode
- [MSTEST0093](mstest0093.md) - Test attribute values should be valid
- [MSTEST0094](mstest0094.md) - Tests with a timeout should observe the cancellation token

Related documentation: [Configure MSTest](../unit-testing-mstest-configure.md), [Running tests](../unit-testing-mstest-running-tests.md)

## All rules (quick reference)

| Rule ID | Category | Title | Default Severity |
|---------|----------|-------|------------------|
| [MSTEST0001](mstest0001.md) | Performance | Use Parallelize attribute | Info |
| [MSTEST0002](mstest0002.md) | Usage | Test class should be valid | Warning |
| [MSTEST0003](mstest0003.md) | Usage | Test method should be valid | Warning → Error* |
| [MSTEST0004](mstest0004.md) | Design | Public types should be test classes | Info |
| [MSTEST0005](mstest0005.md) | Usage | TestContext should be valid | Warning |
| [MSTEST0006](mstest0006.md) | Design | Avoid ExpectedException attribute | Info |
| [MSTEST0007](mstest0007.md) | Usage | Use attribute on test method | Warning |
| [MSTEST0008](mstest0008.md) | Usage | TestInitialize should be valid | Warning |
| [MSTEST0009](mstest0009.md) | Usage | TestCleanup should be valid | Warning |
| [MSTEST0010](mstest0010.md) | Usage | ClassInitialize should be valid | Warning |
| [MSTEST0011](mstest0011.md) | Usage | ClassCleanup should be valid | Warning |
| [MSTEST0012](mstest0012.md) | Usage | AssemblyInitialize should be valid | Warning |
| [MSTEST0013](mstest0013.md) | Usage | AssemblyCleanup should be valid | Warning |
| [MSTEST0014](mstest0014.md) | Usage | DataRow should be valid | Warning |
| [MSTEST0015](mstest0015.md) | Design | Test method should not be ignored | None (opt-in) |
| [MSTEST0016](mstest0016.md) | Design | Test class should have test method | Info |
| [MSTEST0017](mstest0017.md) | Usage | Assertion args should be passed in correct order | Info |
| [MSTEST0018](mstest0018.md) | Usage | DynamicData should be valid | Warning |
| [MSTEST0019](mstest0019.md) | Design | Prefer TestInitialize over constructors | None (opt-in) |
| [MSTEST0020](mstest0020.md) | Design | Prefer constructors over TestInitialize | None (opt-in) |
| [MSTEST0021](mstest0021.md) | Design | Prefer Dispose over TestCleanup | None (opt-in) |
| [MSTEST0022](mstest0022.md) | Design | Prefer TestCleanup over Dispose | None (opt-in) |
| [MSTEST0023](mstest0023.md) | Usage | Do not negate boolean assertion | Info |
| [MSTEST0024](mstest0024.md) | Usage | Do not store static TestContext | Warning |
| [MSTEST0025](mstest0025.md) | Design | Prefer Assert.Fail over always-false conditions | Info |
| [MSTEST0026](mstest0026.md) | Usage | Assertion args should avoid conditional access | Info |
| [MSTEST0027](mstest0027.md) | Suppression | Suppress async suffix for test methods | N/A |
| [MSTEST0028](mstest0028.md) | Suppression | Suppress async suffix for test fixture methods | N/A |
| [MSTEST0029](mstest0029.md) | Design | Public method should be test method | Info |
| [MSTEST0030](mstest0030.md) | Usage | Type containing test method should be a test class | Warning |
| [MSTEST0031](mstest0031.md) | Usage | Do not use System.ComponentModel.DescriptionAttribute | Info |
| [MSTEST0032](mstest0032.md) | Usage | Review always-true assert condition | Info |
| [MSTEST0033](mstest0033.md) | Suppression | Suppress non-nullable reference not initialized | N/A |
| [MSTEST0034](mstest0034.md) | Usage | Use ClassCleanupBehavior.EndOfClass | Info |
| [MSTEST0035](mstest0035.md) | Usage | Use DeploymentItem with test method or test class | Info |
| [MSTEST0036](mstest0036.md) | Design | Do not use shadowing | Warning |
| [MSTEST0037](mstest0037.md) | Usage | Use proper assert methods | Info |
| [MSTEST0038](mstest0038.md) | Usage | Avoid Assert.AreSame with value types | Info |
| [MSTEST0039](mstest0039.md) | Usage | Use newer Assert.Throws methods | Info |
| [MSTEST0040](mstest0040.md) | Usage | Avoid using asserts in async void context | Warning |
| [MSTEST0041](mstest0041.md) | Usage | Use condition-based attributes with test class | Warning |
| [MSTEST0042](mstest0042.md) | Usage | Duplicate DataRow | Warning |
| [MSTEST0043](mstest0043.md) | Usage | Use retry attribute on test method | Warning → Error* |
| [MSTEST0044](mstest0044.md) | Design | Prefer TestMethod over DataTestMethod | Info |
| [MSTEST0045](mstest0045.md) | Design | Use cooperative cancellation for timeout | Info |
| [MSTEST0046](mstest0046.md) | Usage | Use Assert instead of StringAssert | Info |
| [MSTEST0047](mstest0047.md) | Suppression | Suppress IDE0060 for the TestContext parameter | N/A |
| [MSTEST0048](mstest0048.md) | Usage | TestContext property usage | Warning |
| [MSTEST0049](mstest0049.md) | Usage | Flow TestContext CancellationToken | Info |
| [MSTEST0050](mstest0050.md) | Usage | Global test fixture should be valid | Warning |
| [MSTEST0051](mstest0051.md) | Usage | Assert.Throws should contain single statement | Info |
| [MSTEST0052](mstest0052.md) | Usage | Avoid explicit DynamicDataSourceType | Info |
| [MSTEST0053](mstest0053.md) | Usage | Avoid Assert format parameters | Info |
| [MSTEST0054](mstest0054.md) | Usage | Use CancellationToken property | Info |
| [MSTEST0055](mstest0055.md) | Usage | Do not ignore string method return value | Warning |
| [MSTEST0056](mstest0056.md) | Usage | TestMethodAttribute should set DisplayName correctly | Info |
| [MSTEST0057](mstest0057.md) | Usage | TestMethodAttribute should propagate source information | Warning |
| [MSTEST0058](mstest0058.md) | Usage | Avoid asserts in catch blocks | Info |
| [MSTEST0059](mstest0059.md) | Usage | Use Parallelize attribute correctly | Warning |
| [MSTEST0060](mstest0060.md) | Usage | Duplicate TestMethodAttribute | Warning |
| [MSTEST0061](mstest0061.md) | Usage | Use OSCondition attribute instead of runtime check | Info |
| [MSTEST0062](mstest0062.md) | Usage | Avoid out/ref test method parameters | Warning |
| [MSTEST0063](mstest0063.md) | Usage | Test class should have valid constructor | Warning |
| [MSTEST0064](mstest0064.md) | Usage | Prefer async assertion methods | Info |
| [MSTEST0065](mstest0065.md) | Usage | Avoid `Assert.AreEqual` on collection types | Warning |
| [MSTEST0066](mstest0066.md) | Design | `[Ignore]` should specify a justification | Info |
| [MSTEST0067](mstest0067.md) | Usage | Avoid synchronously blocking calls in test code | Info (disabled by default) |
| [MSTEST0068](mstest0068.md) | Usage | Use `Assert` instead of `CollectionAssert` | Info |
| [MSTEST0069](mstest0069.md) | Usage | Inherited `[TestClass]` is ignored by the MSTest source generator | Warning |
| [MSTEST0070](mstest0070.md) | Usage | `[MemberCondition]` arguments should be valid | Warning |
| [MSTEST0071](mstest0071.md) | Usage | Test method should not specify a display name equal to its name | Info |
| [MSTEST0072](mstest0072.md) | Usage | `[AssemblyFixtureProvider]` isn't supported with ahead-of-time compilation | Warning |
| [MSTEST0073](mstest0073.md) | Usage | Prefer a constant for the `[ResourceLock]` resource key | Info |
| [MSTEST0074](mstest0074.md) | Usage | Test mutating process-global state should declare a resource lock | Info |
| [MSTEST0075](mstest0075.md) | Usage | Avoid changing the current directory in a parallelized test | Info |
| [MSTEST0076](mstest0076.md) | Usage | Avoid mutating process-wide culture in a parallelized test | Info |
| [MSTEST0077](mstest0077.md) | Usage | Avoid hardcoded or shared filesystem paths in a parallelized test | Info |
| [MSTEST0078](mstest0078.md) | Usage | `[DependsOn]` arguments should be valid | Warning |
| [MSTEST0079](mstest0079.md) | Usage | Use ArchitectureCondition attribute instead of runtime checks | Info |
| [MSTEST0080](mstest0080.md) | Usage | Use CICondition attribute instead of environment checks | Info |
| [MSTEST0081](mstest0081.md) | Usage | `[TestFilterProvider]` should reference a valid test filter type | Warning |
| [MSTEST0082](mstest0082.md) | Usage | A test class inherits a lifecycle or test method from a different MSTest version | Warning |
| [MSTEST0083](mstest0083.md) | Usage | Use `[ExecutableCondition]` instead of `File.Exists` checks before `Process.Start` | Info |
| [MSTEST0084](mstest0084.md) | Usage | Platform compatibility attributes should be consistent with `[OSCondition]` | Info |
| [MSTEST0085](mstest0085.md) | Usage | `[TestClass]` should not be applied to abstract classes | Info |
| [MSTEST0086](mstest0086.md) | Usage | Remove redundant test method attribute | Info |
| [MSTEST0087](mstest0087.md) | Usage | Avoid duplicated `DataRow` display names | Warning |
| [MSTEST0088](mstest0088.md) | Usage | MSTest host test-class injection is not supported by the selected build mode | Error |
| [MSTEST0089](mstest0089.md) | Usage | Do not combine `DisplayName` and `ArgumentsDisplayName` | Warning |
| [MSTEST0090](mstest0090.md) | Performance | Avoid enumerating queries for count or existence assertions | Info |
| [MSTEST0091](mstest0091.md) | Suppression | Suppress CA1515 for public test classes | N/A |
| [MSTEST0092](mstest0092.md) | Usage | Combinatorial test data should be valid | Warning |
| [MSTEST0093](mstest0093.md) | Usage | Test attribute values should be valid | Warning |
| [MSTEST0094](mstest0094.md) | Usage | Tests with a timeout should observe the cancellation token | Info |
| [MSTEST0095](mstest0095.md) | Usage | Use `CombinatorialData` instead of exhaustive `DataRow` attributes | Info |
| [MSTEST0096](mstest0096.md) | Usage | Remove redundant `CombinatorialValues` attribute | Info |

\* Escalated to Error in `Recommended` and `All` modes.

## MSTESTEXP

Several APIs of MSTest are decorated with the <xref:System.Diagnostics.CodeAnalysis.ExperimentalAttribute>. This attribute indicates that the API is experimental and may be removed or changed in future versions of MSTest. The attribute is used to identify APIs that aren't yet stable and may not be suitable for production use.

The MSTESTEXP diagnostic alerts you to use of an experimental API in your code. To suppress this diagnostic with the `SuppressMessageAttribute`, add the following code to your project:

```csharp
using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage("MSTESTEXP", "Justification")]
```

Alternatively, you can suppress this diagnostic with preprocessor directive by adding the following code to your project:

```csharp
#pragma warning disable MSTESTEXP
        // API that is causing the warning.
#pragma warning restore MSTESTEXP
```
