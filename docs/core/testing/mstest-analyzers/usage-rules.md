---
title: MSTest Usage rules (code analysis)
description: Learn about MSTest code analysis usage rules.
author: evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# MSTest usage rules

Usage rules support proper usage of MSTest attributes, methods, and patterns. These rules catch common mistakes and ensure your tests follow the framework's requirements and conventions.

## Rules in this category

| Rule ID | Title | Severity | Fix Available |
|---------|-------|----------|---------------|
| [MSTEST0002](mstest0002.md) | Test class should be valid. | Warning | Yes |
| [MSTEST0003](mstest0003.md) | Test method should be valid. | Warning → Error* | Yes |
| [MSTEST0005](mstest0005.md) | TestContext should be valid. | Warning | Yes |
| [MSTEST0007](mstest0007.md) | Use attribute on test method. | Warning | No |
| [MSTEST0008](mstest0008.md) | TestInitialize should be valid. | Warning | Yes |
| [MSTEST0009](mstest0009.md) | TestCleanup should be valid. | Warning | Yes |
| [MSTEST0010](mstest0010.md) | ClassInitialize should be valid. | Warning | Yes |
| [MSTEST0011](mstest0011.md) | ClassCleanup should be valid. | Warning | Yes |
| [MSTEST0012](mstest0012.md) | AssemblyInitialize should be valid. | Warning | Yes |
| [MSTEST0013](mstest0013.md) | AssemblyCleanup should be valid. | Warning | Yes |
| [MSTEST0014](mstest0014.md) | DataRow should be valid. | Warning | Yes |
| [MSTEST0017](mstest0017.md) | Assertion args should be passed in correct order. | Info | Yes |
| [MSTEST0018](mstest0018.md) | DynamicData should be valid. | Warning | Yes |
| [MSTEST0023](mstest0023.md) | Do not negate boolean assertion. | Info | Yes |
| [MSTEST0024](mstest0024.md) | Do not store static TestContext. | Warning | No |
| [MSTEST0026](mstest0026.md) | Assertion args should avoid conditional access. | Info | No |
| [MSTEST0030](mstest0030.md) | Type containing test method should be a test class. | Warning | Yes |
| [MSTEST0031](mstest0031.md) | Do not use System.ComponentModel.DescriptionAttribute. | Info | Yes |
| [MSTEST0032](mstest0032.md) | Review always-true assert condition. | Info | No |
| [MSTEST0034](mstest0034.md) | Use ClassCleanupBehavior.EndOfClass. | Info | Yes |
| [MSTEST0035](mstest0035.md) | Use DeploymentItem with test method or test class. | Info | No |
| [MSTEST0037](mstest0037.md) | Use proper assert methods. | Info | Yes |
| [MSTEST0038](mstest0038.md) | Avoid Assert.AreSame with value types. | Info | Yes |
| [MSTEST0039](mstest0039.md) | Use newer Assert.Throws methods. | Info | Yes |
| [MSTEST0040](mstest0040.md) | Avoid using asserts in async void context. | Warning | No |
| [MSTEST0041](mstest0041.md) | Use condition-based attributes with test class. | Warning | Yes |
| [MSTEST0042](mstest0042.md) | Duplicate DataRow. | Warning | No |
| [MSTEST0043](mstest0043.md) | Use retry attribute on test method. | Warning → Error* | Yes |
| [MSTEST0046](mstest0046.md) | Use Assert instead of StringAssert. | Info | Yes |
| [MSTEST0048](mstest0048.md) | TestContext property usage. | Warning | No |
| [MSTEST0049](mstest0049.md) | Flow TestContext CancellationToken. | Info | Yes |
| [MSTEST0050](mstest0050.md) | Global test fixture should be valid. | Warning | Yes |
| [MSTEST0051](mstest0051.md) | Assert.Throws should contain single statement. | Info | Yes |
| [MSTEST0052](mstest0052.md) | Avoid explicit DynamicDataSourceType. | Info | Yes |
| [MSTEST0053](mstest0053.md) | Avoid Assert format parameters. | Info | Yes |
| [MSTEST0054](mstest0054.md) | Use CancellationToken property. | Info | Yes |
| [MSTEST0055](mstest0055.md) | Do not ignore string method return value. | Warning | No |
| [MSTEST0056](mstest0056.md) | TestMethodAttribute should set DisplayName correctly. | Info | Yes |
| [MSTEST0057](mstest0057.md) | TestMethodAttribute should propagate source information. | Warning | No |
| [MSTEST0058](mstest0058.md) | Avoid asserts in catch blocks. | Info | No |
| [MSTEST0059](mstest0059.md) | Use Parallelize attribute correctly. | Warning | No |
| [MSTEST0060](mstest0060.md) | Duplicate TestMethodAttribute. | Warning | Yes |
| [MSTEST0061](mstest0061.md) | Use OSCondition attribute instead of runtime check. | Info | Yes |
| [MSTEST0062](mstest0062.md) | Avoid out/ref test method parameters. | Warning | Yes |
| [MSTEST0063](mstest0063.md) | Test class should have valid constructor. | Warning | No |
| [MSTEST0064](mstest0064.md) | Prefer async assertion methods. | Info | No |
| [MSTEST0065](mstest0065.md) | Avoid `Assert.AreEqual` on collection types. | Warning | No |
| [MSTEST0067](mstest0067.md) | Avoid synchronously blocking calls in test code. | Info (disabled by default) | No |
| [MSTEST0068](mstest0068.md) | Use `Assert` instead of `CollectionAssert`. | Info | Yes |
| [MSTEST0069](mstest0069.md) | Inherited `[TestClass]` is ignored by the MSTest source generator. | Warning | No |
| [MSTEST0070](mstest0070.md) | `[MemberCondition]` arguments should be valid. | Warning | No |
| [MSTEST0071](mstest0071.md) | Test method should not specify a display name equal to its name. | Info | Yes |
| [MSTEST0072](mstest0072.md) | `[AssemblyFixtureProvider]` isn't supported with ahead-of-time compilation. | Warning | No |
| [MSTEST0073](mstest0073.md) | Prefer a constant for the `[ResourceLock]` resource key. | Info | No |
| [MSTEST0074](mstest0074.md) | Test mutating process-global state should declare a resource lock. | Info | Yes |
| [MSTEST0075](mstest0075.md) | Avoid changing the current directory in a parallelized test. | Info | Yes |
| [MSTEST0076](mstest0076.md) | Avoid mutating process-wide culture in a parallelized test. | Info | No |
| [MSTEST0077](mstest0077.md) | Avoid hardcoded or shared filesystem paths in a parallelized test. | Info | No |
| [MSTEST0078](mstest0078.md) | `[DependsOn]` arguments should be valid. | Warning | No |
| [MSTEST0079](mstest0079.md) | Use ArchitectureCondition attribute instead of runtime checks. | Info | Yes |
| [MSTEST0080](mstest0080.md) | Use CICondition attribute instead of environment checks. | Info | Yes |
| [MSTEST0081](mstest0081.md) | `[TestFilterProvider]` should reference a valid test filter type. | Warning | No |
| [MSTEST0082](mstest0082.md) | A test class inherits a lifecycle or test method from a different MSTest version. | Warning | No |
| [MSTEST0083](mstest0083.md) | Use `[ExecutableCondition]` instead of `File.Exists` checks before `Process.Start`. | Info | Yes |
| [MSTEST0084](mstest0084.md) | Platform compatibility attributes should be consistent with `[OSCondition]`. | Info | Yes |
| [MSTEST0085](mstest0085.md) | `[TestClass]` should not be applied to abstract classes. | Info | No |
| [MSTEST0086](mstest0086.md) | Remove redundant test method attribute. | Info | Yes |
| [MSTEST0087](mstest0087.md) | Avoid duplicated `DataRow` display names. | Warning | No |
| [MSTEST0088](mstest0088.md) | MSTest host test-class injection is not supported by the selected build mode. | Error | No |
| [MSTEST0089](mstest0089.md) | Do not combine `DisplayName` and `ArgumentsDisplayName`. | Warning | No |
| [MSTEST0092](mstest0092.md) | Combinatorial test data should be valid. | Warning | No |
| [MSTEST0093](mstest0093.md) | Test attribute values should be valid. | Warning | No |
| [MSTEST0094](mstest0094.md) | Tests with a timeout should observe the cancellation token. | Info | No |
| [MSTEST0095](mstest0095.md) | Use `CombinatorialData` instead of exhaustive `DataRow` attributes. | Info | No |
| [MSTEST0096](mstest0096.md) | Remove redundant `CombinatorialValues` attribute. | Info | No |

\* Escalated to Error in `Recommended` and `All` modes.

## Common scenarios

### Test structure validation

Ensure your test classes, methods, and fixtures follow MSTest requirements:

- **[MSTEST0002](mstest0002.md)**: Test class layout requirements (for example, public, non-static).
- **[MSTEST0003](mstest0003.md)**: Test method layout requirements (⚠️ escalated to Error).
- **[MSTEST0030](mstest0030.md)**: Methods with [TestMethod] must be in a [TestClass].
- **[MSTEST0063](mstest0063.md)**: Test class constructor validation.
- **[MSTEST0069](mstest0069.md)**: Apply [TestClass] directly so source-generated discovery finds the class.
- **[MSTEST0082](mstest0082.md)**: Keep base and derived test classes on the same MSTest major version.
- **[MSTEST0085](mstest0085.md)**: Remove `[TestClass]` from abstract base classes.
- **[MSTEST0086](mstest0086.md)**: Remove method attributes whose behavior the test class already supplies.
- **[MSTEST0088](mstest0088.md)**: Use host-owned test-class injection only with a supported build mode.

### Lifecycle methods

Validate initialization and cleanup methods:

- **[MSTEST0008](mstest0008.md)**: TestInitialize validation.
- **[MSTEST0009](mstest0009.md)**: TestCleanup validation.
- **[MSTEST0010](mstest0010.md)**: ClassInitialize validation.
- **[MSTEST0011](mstest0011.md)**: ClassCleanup validation.
- **[MSTEST0012](mstest0012.md)**: AssemblyInitialize validation.
- **[MSTEST0013](mstest0013.md)**: AssemblyCleanup validation.
- **[MSTEST0034](mstest0034.md)**: Set ClassCleanupBehavior.EndOfClass.
- **[MSTEST0050](mstest0050.md)**: Global test fixture validation.
- **[MSTEST0072](mstest0072.md)**: Don't use shared assembly fixture providers with ahead-of-time compilation.
- **[MSTEST0082](mstest0082.md)**: Recompile inherited lifecycle methods against the test project's MSTest version.

### Data-driven testing

Ensure data attributes are used correctly:

- **[MSTEST0007](mstest0007.md)**: Data attributes must be on test methods.
- **[MSTEST0014](mstest0014.md)**: DataRow validation.
- **[MSTEST0018](mstest0018.md)**: DynamicData validation.
- **[MSTEST0042](mstest0042.md)**: Detect duplicate DataRows.
- **[MSTEST0052](mstest0052.md)**: Use AutoDetect for DynamicDataSourceType.
- **[MSTEST0062](mstest0062.md)**: Avoid out/ref parameters.
- **[MSTEST0087](mstest0087.md)**: Give every explicit `DataRow` display name a unique value.
- **[MSTEST0089](mstest0089.md)**: Don't set both `DisplayName` and `ArgumentsDisplayName`.
- **[MSTEST0092](mstest0092.md)**: Combinatorial value providers and inferred parameter types must be valid.
- **[MSTEST0095](mstest0095.md)**: Replace exhaustive `DataRow` attributes with `CombinatorialData`.
- **[MSTEST0096](mstest0096.md)**: Remove `CombinatorialValues` attributes that repeat the inferred values.

### Writing better assertions

Rules for correct and effective assertion usage:

- **[MSTEST0017](mstest0017.md)**: Pass expected/actual in correct order.
- **[MSTEST0023](mstest0023.md)**: Don't negate conditions (use Assert.IsFalse directly).
- **[MSTEST0026](mstest0026.md)**: Avoid null-conditional operators in assertions.
- **[MSTEST0032](mstest0032.md)**: Review always-true conditions.
- **[MSTEST0037](mstest0037.md)**: Use the most appropriate assert method.
- **[MSTEST0038](mstest0038.md)**: Don't use AreSame with value types.
- **[MSTEST0039](mstest0039.md)**: Use Assert.ThrowsExactly (newer API).
- **[MSTEST0046](mstest0046.md)**: Prefer Assert over StringAssert.
- **[MSTEST0051](mstest0051.md)**: Assert.Throws should test single statement.
- **[MSTEST0053](mstest0053.md)**: Use string interpolation instead of format parameters.
- **[MSTEST0058](mstest0058.md)**: Don't put assertions in catch blocks.
- **[MSTEST0064](mstest0064.md)**: Prefer async assertion methods over blocking on async code.
- **[MSTEST0065](mstest0065.md)**: Avoid `Assert.AreEqual` on collection types.
- **[MSTEST0068](mstest0068.md)**: Prefer `Assert` over `CollectionAssert`.

### TestContext usage

Proper usage of the TestContext object:

- **[MSTEST0005](mstest0005.md)**: TestContext property validation.
- **[MSTEST0024](mstest0024.md)**: Don't store TestContext in static fields.
- **[MSTEST0048](mstest0048.md)**: Restricted property access in fixtures.
- **[MSTEST0049](mstest0049.md)**: Flow cancellation tokens from TestContext.
- **[MSTEST0054](mstest0054.md)**: Use TestContext.CancellationToken property.
- **[MSTEST0094](mstest0094.md)**: Observe the test cancellation token in tests that have a timeout.

### Async patterns

Rules for asynchronous test code:

- **[MSTEST0040](mstest0040.md)**: Avoid asserts in async void methods.
- **[MSTEST0067](mstest0067.md)**: Avoid `Thread.Sleep`, `Task.Wait`, and other synchronously blocking calls in test code (opt-in).

### Parallel test safety

Rules for tests that run in parallel:

- **[MSTEST0073](mstest0073.md)**: Use shared constants for resource lock keys.
- **[MSTEST0074](mstest0074.md)**: Lock mutations to process-global state.
- **[MSTEST0075](mstest0075.md)**: Lock current-directory changes.
- **[MSTEST0076](mstest0076.md)**: Avoid process-wide culture mutations.
- **[MSTEST0077](mstest0077.md)**: Avoid shared filesystem paths.

### Test configuration

- **[MSTEST0031](mstest0031.md)**: Use proper attributes (not System.ComponentModel.Description).
- **[MSTEST0035](mstest0035.md)**: DeploymentItem usage.
- **[MSTEST0041](mstest0041.md)**: Condition attributes must be on test classes.
- **[MSTEST0043](mstest0043.md)**: Retry attributes must be on test methods (⚠️ escalated to Error).
- **[MSTEST0055](mstest0055.md)**: Don't ignore string method return values.
- **[MSTEST0056](mstest0056.md)**: Set DisplayName properly on TestMethodAttribute.
- **[MSTEST0057](mstest0057.md)**: Propagate source info in custom TestMethodAttribute.
- **[MSTEST0059](mstest0059.md)**: Don't use both Parallelize and DoNotParallelize.
- **[MSTEST0060](mstest0060.md)**: Avoid duplicate TestMethodAttribute.
- **[MSTEST0061](mstest0061.md)**: Use OSCondition attribute for platform checks.
- **[MSTEST0070](mstest0070.md)**: `[MemberCondition]` arguments must reference valid members.
- **[MSTEST0071](mstest0071.md)**: Don't set a display name equal to the test method name.
- **[MSTEST0078](mstest0078.md)**: Validate `[DependsOn]` targets and dependency graphs.
- **[MSTEST0079](mstest0079.md)**: Use `ArchitectureCondition` instead of runtime architecture checks.
- **[MSTEST0080](mstest0080.md)**: Use `CICondition` instead of environment checks.
- **[MSTEST0081](mstest0081.md)**: Validate test filter provider registrations.
- **[MSTEST0082](mstest0082.md)**: Detect inherited tests and lifecycle methods compiled against another MSTest major version.
- **[MSTEST0083](mstest0083.md)**: Use `ExecutableCondition` instead of an imperative executable check.
- **[MSTEST0084](mstest0084.md)**: Align platform compatibility attributes with `OSCondition`.
- **[MSTEST0088](mstest0088.md)**: Don't combine host-owned test-class injection with AOT, browser WebAssembly, or MSTest source generation.
- **[MSTEST0093](mstest0093.md)**: Use valid `Timeout`, `Retry`, and `ExpectedDuration` values.

## Related documentation

- [Write tests with MSTest](../unit-testing-mstest-writing-tests.md)
- [Assertions](../unit-testing-mstest-writing-tests-assertions.md)
- [Lifecycle](../unit-testing-mstest-writing-tests-lifecycle.md)
- [TestContext](../unit-testing-mstest-writing-tests-testcontext.md)
