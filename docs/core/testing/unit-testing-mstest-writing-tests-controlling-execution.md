---
title: Test execution and control in MSTest
description: Learn how to control test execution in MSTest with parallelization, threading, timeouts, retries, and conditional execution.
author: Evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# Test execution and control in MSTest

MSTest provides attributes to control how tests execute, including parallelization, threading models, timeouts, retries, and conditional execution based on platform or environment.

## Threading attributes

Threading attributes control which thread model test methods use. These attributes are essential when testing COM components, UI elements, or code with specific threading requirements.

### `STATestClassAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.STATestClassAttribute> runs all test methods in a class (including `ClassInitialize` and `ClassCleanup`) in a single-threaded apartment (STA). Use this attribute when testing COM objects that require STA.

```csharp
[STATestClass]
public class ComInteropTests
{
    [TestMethod]
    public void TestComComponent()
    {
        // This test runs in an STA thread
        var comObject = new SomeComObject();
        // Test COM interactions
    }
}
```

> [!NOTE]
> This attribute is only supported on Windows in MSTest v3.6 and later.

### `STATestMethodAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.STATestMethodAttribute> runs a specific test method in a single-threaded apartment. Use this attribute for individual tests that need STA while other tests in the class don't.

```csharp
[TestClass]
public class MixedThreadingTests
{
    [STATestMethod]
    public void TestRequiringSTA()
    {
        // This test runs in an STA thread
    }

    [TestMethod]
    public void RegularTest()
    {
        // This test uses default threading
    }
}
```

> [!NOTE]
> This attribute is only supported on Windows in MSTest v3.6 and later.

#### Preserve STA context for async continuations

Starting with MSTest 4.1, the `STATestMethodAttribute` includes a `UseSTASynchronizationContext` property that ensures async continuations run on the same STA thread. When enabled, the attribute creates a custom `SynchronizationContext` that posts continuations back to the STA thread, which is essential for testing UI components that require STA threading throughout their async operations.

```csharp
[TestClass]
public class UIComponentTests
{
    [STATestMethod(UseSTASynchronizationContext = true)]
    public async Task TestAsyncUIOperation()
    {
        // Initial code runs on STA thread
        var control = new MyControl();
        
        await control.LoadDataAsync();
        
        // Continuation also runs on STA thread,
        // ensuring UI operations remain valid
        Assert.IsTrue(control.IsDataLoaded);
    }
}
```

> [!TIP]
> Use `UseSTASynchronizationContext = true` when testing Windows Forms or WPF components that perform async operations and expect their continuations to run on the same thread.

### `UITestMethodAttribute`

The `UITestMethod` attribute schedules test execution on the UI thread. This attribute is designed for testing UWP and WinUI applications that require UI thread access.

```csharp
[TestClass]
public class WinUITests
{
    [UITestMethod]
    public void TestUIComponent()
    {
        // This test runs on the UI thread
        var button = new Button();
        button.Content = "Click me";
        Assert.IsNotNull(button.Content);
    }
}
```

> [!NOTE]
> This attribute requires the appropriate MSTest adapter for UWP or WinUI platforms. For more information, see the [platform support](unit-testing-mstest-intro.md#supported-platforms) section.

## Parallelization attributes

Parallelization attributes control whether and how tests run concurrently, improving test execution time.

### Configure parallelization

MSTest runs tests sequentially within each test assembly by default. Use one of the following mechanisms to explicitly enable or disable in-assembly parallelization:

| Mechanism | Enable parallelization | Disable parallelization |
|-----------|------------------------|-------------------------|
| Source attributes | Apply [`[assembly: Parallelize]`](#parallelizeattribute), and optionally set its scope and worker count. | Apply [`[assembly: DoNotParallelize]`](#donotparallelizeattribute) to disable parallelization for the assembly. Apply `[DoNotParallelize]` to a class or method to opt only those tests out after you enable assembly parallelization. |
| *.runsettings* | Configure the MSTest [`Parallelize` entry](unit-testing-mstest-configure.md#parallelization-settings). | Set [`RunConfiguration.DisableParallelization`](unit-testing-mstest-configure.md#parallelization-settings) to `true`. This setting forces parallelization off even when the assembly has a `[Parallelize]` attribute. |
| *testconfig.json* | Set [`mstest.parallelism.enabled`](unit-testing-mstest-configure.md#parallelism-settings) to `true`, and optionally configure `scope` and `workers`. | Set `mstest.parallelism.enabled` to `false`. |
| MSBuild properties | Set [`MSTestParallelizeScope`](unit-testing-mstest-configure.md#msbuild-properties) to `ClassLevel` or `MethodLevel`, and optionally set `MSTestParallelizeWorkers`. | Set `MSTestParallelizeScope` to `None`. These properties generate the corresponding assembly attribute, so don't also declare the attribute in source. |

### `ParallelizeAttribute`

By default, MSTest runs tests sequentially. The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.ParallelizeAttribute> assembly-level attribute enables parallel test execution.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: Parallelize(Workers = 0, Scope = ExecutionScope.MethodLevel)]
```

#### Parallelization scope

| Scope | Behavior |
|-------|----------|
| `ClassLevel` | Multiple test classes run in parallel, but tests within a class run sequentially |
| `MethodLevel` | Individual test methods can run in parallel, regardless of their class |

#### Worker threads

The `Workers` property specifies the maximum number of threads for parallel execution:

- `0` (default): Use the number of logical processors on the machine
- Any positive integer: Use that specific number of threads

```csharp
// Parallelize at class level with 2 worker threads
[assembly: Parallelize(Workers = 2, Scope = ExecutionScope.ClassLevel)]
```

> [!TIP]
> To choose a configuration mechanism, see [Configure parallelization](#configure-parallelization).

> [!TIP]
> Enable parallelization at the assembly level by default, even if many tests currently require sequential execution. This approach encourages writing new tests that support parallel execution from the start. Use the [MSTEST0001](mstest-analyzers/mstest0001.md) analyzer to ensure that the assembly explicitly declares its parallelization intent with `[assembly: Parallelize]` or `[assembly: DoNotParallelize]`. Once parallelization is enabled, review each test class to determine whether it safely supports concurrent execution. Often, excluding just a few classes or methods with `DoNotParallelize` is sufficient, allowing the majority of your tests to run in parallel for significantly faster test execution.

### `DoNotParallelizeAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.DoNotParallelizeAttribute> prevents parallel execution for specific assemblies, classes, or methods. Use this attribute when tests share state or resources that can't be safely accessed concurrently.

When you enable in-assembly parallelization, MSTest partitions each test source (assembly) into parallelizable and nonparallelizable tests. MSTest runs the parallelizable set first, then runs the `DoNotParallelize` set one test at a time at the end of that source's run. In runs that include multiple test sources, each source has its own deferred tail. Because deferred tests can't overlap with other tests in the same source, a slow deferred test usually increases that source's critical path by about its own duration.

Because MSTest runs deferred tests only after the parallelizable phase finishes, a canceled or aborted run can end before MSTest executes deferred tests. The execution order described here is an internal implementation detail and isn't a public contract. It might change in a future version of MSTest.

```csharp
[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

[TestClass]
public class ParallelTests
{
    [TestMethod]
    public void CanRunInParallel()
    {
        // This test can run with others
    }
}

[TestClass]
[DoNotParallelize]
public class SequentialTests
{
    [TestMethod]
    public void MustRunSequentially()
    {
        // This class's tests run sequentially
    }
}

[TestClass]
public class MixedTests
{
    [TestMethod]
    public void CanRunInParallel()
    {
        // This test can run with others
    }

    [TestMethod]
    [DoNotParallelize]
    public void MustBeIsolated()
    {
        // This specific test doesn't run in parallel
    }
}
```

> [!NOTE]
> You only need `DoNotParallelize` when you've enabled in-assembly parallelization. When parallelization is disabled (the default), `DoNotParallelize` has no effect.

### `ResourceLockAttribute`

Use `[ResourceLock]` to serialize only tests that access the same named resource. Unlike `[DoNotParallelize]`, a resource lock doesn't block tests that use unrelated resources. The default `ReadWrite` mode is exclusive, while multiple tests that request `ResourceAccessMode.Read` for the same resource can run together.

```csharp
private const string Database = "integration-database";

[TestMethod]
[ResourceLock(Database, Mode = ResourceAccessMode.Read)]
public void ReadsSharedSchema() { }
```

For process-wide state, use the constants in `WellKnownResources`: `CurrentDirectory`, `EnvironmentVariables`, and `Console`. Lock names use ordinal, case-sensitive equality and coordinate tests only within one test source or assembly. They don't coordinate tests from separate assemblies, processes, or machines, even when those tests use the same key.

Lock scope follows the configured parallelization scope:

- With `ClassLevel`, MSTest combines every lock declared on the class and its methods, then holds the strongest mode for the entire class lifecycle.
- With `MethodLevel`, MSTest acquires locks for each test, including its test initialization and cleanup.
- When parallelization is disabled, resource locks have no effect.

If a test also uses `[DoNotParallelize]`, `[DoNotParallelize]` takes precedence and MSTest ignores its resource locks. A test that waits for a contended lock occupies a worker, so heavy lock contention can still reduce throughput.

> [!TIP]
> MSTest 4.4 adds parallel-safety analyzers [MSTEST0073](mstest-analyzers/mstest0073.md) through [MSTEST0077](mstest-analyzers/mstest0077.md) to help you declare stable lock keys and protect shared process state.

## Test dependencies

Use `[DependsOn]` for integration or end-to-end tests that must run after other tests. Dependencies form a directed acyclic graph, so independent branches can still run in parallel.

```csharp
[TestMethod]
public void CreateCart() { }

[TestMethod, DependsOn(nameof(CreateCart))]
public void PlaceOrder() { }
```

Apply multiple `[DependsOn]` attributes for fan-in, or apply the attribute to several tests for fan-out. You can reference a method in the same class, every test in another class, or one method in another class. Apply `[DependsOn]` to a test class to give every test in that class the dependency. When a dependency targets a data-driven test, MSTest waits for all its data rows.

By default, a failed prerequisite skips its dependents, and the skip propagates. MSTest evaluates `ProceedOnFailure` per dependent test, not per edge. To run a dependent after failed prerequisites, set `ProceedOnFailure = true` on every `[DependsOn]` declaration for that test. One declaration left at the default causes MSTest to skip the dependent. MSTest reports dependency cycles before execution and fails the tests in the cycle. If a dependency isn't part of the selected run, MSTest warns and ignores the missing edge so filters and single-test runs still work.

With Microsoft.Testing.Platform, you can also declare dependencies under `mstest.execution.dependencies` in `testconfig.json`:

- Use `chains` for straight sequences.
- Use `nodes` for fan-in, fan-out, and `proceedOnFailure`.

```json
{
  "mstest": { "execution": { "dependencies": {
    "chains": [["Contoso.Setup.CreateDatabase", "Contoso.Tests.ImportData"]],
    "nodes": [{ "test": "Contoso.Reports.*", "dependsOn": ["Contoso.Tests.ImportData"], "proceedOnFailure": true }]
  }}}
}
```

Reference one test with its `Namespace.Class.Method` name, or reference every test in a class with `Namespace.Class.*`. MSTest merges configuration dependencies with dependencies declared through attributes.

The `testconfig.json` form works only with Microsoft.Testing.Platform. The `[DependsOn]` attribute works with both Microsoft.Testing.Platform and VSTest. For build-time validation, enable [MSTEST0078](mstest-analyzers/mstest0078.md).

> [!TIP]
> Prefer independent tests, fixtures, or per-test setup for unit tests. Dependencies make tests harder to run in isolation, so reserve them for suites where the sequence itself is part of the scenario.

## Timeout attributes

Timeout attributes prevent tests from running indefinitely and help identify performance issues.

### `TimeoutAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.TimeoutAttribute> specifies the maximum time (in milliseconds) a test or fixture method can run. If execution exceeds this time, the test fails.

```csharp
[TestClass]
public class TimeoutTests
{
    [TestMethod]
    [Timeout(5000)] // 5 seconds
    public void TestWithTimeout()
    {
        // Test must complete within 5 seconds
    }
}
```

> [!TIP]
> You can configure a global test timeout through [runsettings](unit-testing-mstest-configure.md#mstest-element) (`TestTimeout`) or [testconfig.json](unit-testing-mstest-configure.md#timeout-settings) (`timeout.test`) without modifying code.

#### Apply timeout to fixture methods

You can also apply timeouts to initialization and cleanup methods:

```csharp
[TestClass]
public class FixtureTimeoutTests
{
    [ClassInitialize]
    [Timeout(10000)]
    public static void ClassInit(TestContext context)
    {
        // Must complete within 10 seconds
    }

    [TestInitialize]
    [Timeout(2000)]
    public void TestInit()
    {
        // Must complete within 2 seconds
    }
}
```

> [!TIP]
> Every fixture method that accepts a `[Timeout]` attribute has an equivalent global configuration setting. Configure timeouts globally through [runsettings](unit-testing-mstest-configure.md#mstest-element) or [testconfig.json](unit-testing-mstest-configure.md#timeout-settings) using settings like `TestInitializeTimeout`, `ClassInitializeTimeout`, `AssemblyInitializeTimeout`, and their cleanup counterparts.

> [!NOTE]
> Timeouts aren't guaranteed to be precisely accurate. The test aborts after the specified time passes, but the actual cancellation might take slightly longer.

### Cooperative cancellation

By default, MSTest wraps each timed test method in a separate task or thread. When the timeout is reached, the framework stops observing the test, but the underlying task continues running in the background. This behavior can cause problems:

- The test method continues to access resources and mutate state even after timeout.
- Background execution can lead to race conditions affecting subsequent tests.
- Each timed method incurs additional overhead from the task/thread wrapper.

Starting with MSTest 3.6, use the <xref:Microsoft.VisualStudio.TestTools.UnitTesting.TimeoutAttribute.CooperativeCancellation> property to avoid these issues. In cooperative mode, MSTest doesn't wrap your test in an extra task. Instead, when the timeout is reached, the framework signals the cancellation token. Your test code is responsible for checking the token regularly and terminating gracefully.

```csharp
[TestClass]
public class CooperativeTimeoutTests
{
    [TestMethod]
    [Timeout(5000, CooperativeCancellation = true)]
    public async Task TestWithCooperativeCancellation(CancellationToken cancellationToken)
    {
        // Check the token periodically
        while (!cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(100, cancellationToken);
            // Do work
        }
    }

    [TestMethod]
    [Timeout(5000, CooperativeCancellation = true)]
    public void SyncTestWithCooperativeCancellation(CancellationToken cancellationToken)
    {
        // Works with sync methods too
        for (int i = 0; i < 1000; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // Do work
        }
    }
}
```

Benefits of cooperative cancellation:

- Lower performance overhead (no extra task/thread wrapper per test).
- Cleaner resource cleanup since your code handles cancellation explicitly.
- Aligns with standard .NET cancellation patterns.
- Deterministic behavior by avoiding race conditions between test code and unobserved background execution.

> [!NOTE]
> Cooperative cancellation requires your test code to check the cancellation token regularly. If your code doesn't check the token, the test won't actually stop when timeout is reached.

> [!NOTE]
> The preceding examples receive the token as a trailing test method parameter, which requires MSTest 5.0 or later. In earlier versions, read the token from `TestContext.CancellationToken` instead. For more information, see [Receive the token as a test method parameter](unit-testing-mstest-writing-tests-testcontext.md#receive-the-token-as-a-test-method-parameter).

> [!TIP]
> You can enable cooperative cancellation globally for all timeout attributes through [runsettings](unit-testing-mstest-configure.md#mstest-element) or [testconfig.json](unit-testing-mstest-configure.md#timeout-settings) instead of setting it on each attribute individually.

> [!TIP]
> Related analyzers:
>
> - [MSTEST0045](mstest-analyzers/mstest0045.md) - recommends using cooperative cancellation for timeout attributes.
> - [MSTEST0094](mstest-analyzers/mstest0094.md) - reports test methods that have a timeout but never observe the test cancellation token.

## Expected duration

Starting with MSTest 5.0, which is in preview, use <xref:Microsoft.VisualStudio.TestTools.UnitTesting.ExpectedDurationAttribute> to declare a soft duration budget for a test method. Unlike `[Timeout]`, an expected duration never stops or fails a test. When a passed or failed result takes longer than the budget, MSTest reports a warning that includes the test name, the actual duration, and the budget. The warning also appears in the result's output, so test reports keep it.

```csharp
[TestClass]
public class CheckoutTests
{
    [TestMethod]
    [ExpectedDuration(500)] // Warn when the test takes more than 500 ms.
    public void CalculateTotal_WithManyItems()
    {
        // ...
    }
}
```

The budget behaves as follows:

- The attribute applies only to methods, isn't inherited, and takes a positive number of milliseconds. A zero or negative value throws <xref:System.ArgumentOutOfRangeException>.
- MSTest compares the budget with the duration that's reported for the result. That duration includes per-test initialization, the test class constructor, the test body, cleanup, and disposal. It doesn't include assembly-level or class-level initialization and cleanup.
- A duration equal to the budget is within budget. Only a strictly greater duration produces a warning.
- Skipped, inconclusive, timed-out, and aborted results don't receive a duration warning.
- For data-driven tests, MSTest applies the budget independently to each data row.
- With `[Retry]`, MSTest evaluates only the final attempt.

Outcomes, exit codes, cancellation, timeouts, and retry decisions are unchanged. Expected durations are diagnostic expectations, not benchmarks: machine load, debugging, and cold starts all affect the measured duration, so choose generous budgets. The framework and adapter packages must both be MSTest 5.0 or later; older adapters ignore the attribute.

## Retry attributes

Retry attributes help handle flaky tests by automatically re-running failed tests.

### `RetryAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.RetryAttribute>, introduced in MSTest 3.8, automatically retries test methods that fail or time out. Configure the maximum retry attempts, delay between retries, and backoff strategy.

```csharp
[TestClass]
public class RetryTests
{
    [TestMethod]
    [Retry(3)] // Retry up to 3 times if the test fails
    public void FlakeyNetworkTest()
    {
        // Test that might occasionally fail due to network issues
    }

    [TestMethod]
    [Retry(3, MillisecondsDelayBetweenRetries = 1000, BackoffType = DelayBackoffType.Exponential)]
    public void TestWithExponentialBackoff()
    {
        // Retries with increasing delays: 1s, 2s, 4s
    }

    [TestMethod]
    [Retry(5, MillisecondsDelayBetweenRetries = 500, BackoffType = DelayBackoffType.Constant)]
    public void TestWithConstantDelay()
    {
        // Retries with constant 500ms delay between attempts
    }
}
```

#### Configuration options

| Property | Description | Default |
|----------|-------------|---------|
| `MaxRetryAttempts` | Maximum number of retry attempts (read-only, set via constructor) | Required |
| `MillisecondsDelayBetweenRetries` | Base delay between retries (in ms) | 0 |
| `BackoffType` | `Constant` or `Exponential` delay | `Constant` |

> [!NOTE]
> Only one `RetryAttribute` can be present on a test method. You can't use `RetryAttribute` on methods that aren't marked with `TestMethod`.

> [!NOTE]
> Starting with MSTest 4.3, `RetryAttribute` can also be applied at the test class level. When applied to a test class, it applies to every test method in the class. A `RetryAttribute` on a method takes precedence over one on the containing class.
>
> Starting with MSTest 4.4, Microsoft.Testing.Platform reports every retry attempt in terminal output and identifies flaky and retried tests in the run summary. CTRF reports include retry details. TRX and JUnit reports continue to contain one final result per test, and superseded attempts don't affect the process exit code.

> [!TIP]
> Related analyzers:
>
> - [MSTEST0043](mstest-analyzers/mstest0043.md) - recommends using `RetryAttribute` on test methods.

### Custom retry implementations

Starting with MSTest 3.8, create custom retry logic by inheriting from <xref:Microsoft.VisualStudio.TestTools.UnitTesting.RetryBaseAttribute>:

> [!IMPORTANT]
> The `RetryBaseAttribute.ExecuteAsync` API, and its `RetryContext` and `RetryResult` types, are experimental. Using them produces the `MSTESTEXP` diagnostic, which you must acknowledge before you use the API.

Starting with MSTest 4.4, `RetryResult.AllResults` exposes the result arrays from every attempt in the order they were added. MTP reports earlier attempts as superseded, while VSTest receives only the final result. MSTest retries only when an attempt contains a failed or timed-out result. An inconclusive result by itself stops the retry sequence.

Process-level `--retry-failed-tests` and an MSTest retry attribute apply at different levels. Their effects are multiplicative because each process-level attempt can run the attribute's complete retry sequence.

```csharp
public class CustomRetryAttribute : RetryBaseAttribute
{
    private readonly int _maxRetries;

    public CustomRetryAttribute(int maxRetries)
    {
        _maxRetries = maxRetries;
    }

    // Implement abstract members
    // Add custom logic for retry conditions
}
```

## Conditional execution attributes

Conditional execution attributes control whether tests run based on specific conditions like operating system or CI environment.

### `ConditionBaseAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.ConditionBaseAttribute> is the abstract base class for conditional execution. MSTest provides several built-in implementations.

> [!NOTE]
> The `ConditionBaseAttribute` was introduced in MSTest 3.8.

> [!NOTE]
> By default, condition attributes aren't inherited. Applying them to a base class doesn't affect derived classes. Custom condition attributes can override this behavior by redefining `AttributeUsage`, but this isn't recommended to maintain consistency with the built-in condition attributes.

> [!TIP]
> Related analyzers:
>
> - [MSTEST0041](mstest-analyzers/mstest0041.md) - recommends using condition-based attributes with test classes.

### `OSConditionAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.OSConditionAttribute> runs or skips tests based on the operating system. Use the <xref:Microsoft.VisualStudio.TestTools.UnitTesting.OperatingSystems> flags enum to specify which operating systems apply.

> [!NOTE]
> The `OSConditionAttribute` was introduced in MSTest 3.8.

```csharp
[TestClass]
public class OSSpecificTests
{
    [TestMethod]
    [OSCondition(OperatingSystems.Windows)]
    public void WindowsOnlyTest()
    {
        // Runs only on Windows
    }

    [TestMethod]
    [OSCondition(OperatingSystems.Linux | OperatingSystems.OSX)]
    public void UnixLikeOnlyTest()
    {
        // Runs on Linux or macOS
    }

    [TestMethod]
    [OSCondition(ConditionMode.Exclude, OperatingSystems.Windows)]
    public void SkipOnWindowsTest()
    {
        // Runs on any OS except Windows
    }
}
```

#### Supported operating systems

| OS | Description |
|------|-------------|
| `Windows` | Microsoft Windows |
| `Linux` | Linux distributions |
| `OSX` | macOS |
| `FreeBSD` | FreeBSD |

Combine operating systems with the bitwise OR operator (`|`).

#### Assembly-level OS conditions

Starting with MSTest 5.0, which is in preview, you can apply `OSConditionAttribute` to an assembly. An assembly-level condition constrains every test in the assembly, so you don't need to repeat the same condition on each test class:

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: OSCondition(OperatingSystems.Windows)]
```

Conditions at the assembly, class, and method levels combine with a logical AND. A narrower scope can't re-enable a test that a broader scope excludes. Within each scope, the existing behavior is unchanged: conditions in the same group combine with OR, and different groups combine with AND.

When the assembly condition excludes the current operating system, MSTest reports the selected tests as skipped with the condition's ignore message. MSTest skips them before it runs any assembly, class, or test initialization, and it doesn't run cleanup for scopes that were never initialized.

The `MSTest.TestFramework`, `MSTest.TestAdapter`, and `MSTest.Analyzers` packages must all be MSTest 5.0 or later. An older adapter doesn't enforce the assembly-level condition, even though the code compiles.

> [!TIP]
> Related analyzers:
>
> - [MSTEST0061](mstest-analyzers/mstest0061.md) - recommends using `OSCondition` attribute instead of runtime checks.

### `CIConditionAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CIConditionAttribute> runs or skips tests based on whether they're executing in a continuous integration environment.

> [!NOTE]
> The `CIConditionAttribute` was introduced in MSTest 3.10.

```csharp
[TestClass]
public class CIAwareTests
{
    [TestMethod]
    [CICondition(ConditionMode.Include)]
    public void CIOnlyTest()
    {
        // Runs only in CI environments
    }

    [TestMethod]
    [CICondition(ConditionMode.Exclude)]
    public void LocalDevelopmentOnlyTest()
    {
        // Skipped in CI, runs during local development
    }
}
```

### `MemberConditionAttribute`

The `MemberConditionAttribute`, introduced in MSTest 4.3, runs or skips a test class or test method based on the value of one or more static `bool` members. Each member is referenced by its declaring type and name, and must be `public static`, return `bool`, and (for methods) be parameterless. When several members are specified, they're combined with a logical AND. Use <xref:Microsoft.VisualStudio.TestTools.UnitTesting.ConditionMode> to invert the condition.

```csharp
public static class TestConditions
{
    public static bool IsFeatureEnabled => true;
}

[TestClass]
public class FeatureTests
{
    [TestMethod]
    [MemberCondition(typeof(TestConditions), nameof(TestConditions.IsFeatureEnabled))]
    public void RunsWhenFeatureEnabled()
    {
    }

    [TestMethod]
    [MemberCondition(ConditionMode.Exclude, typeof(TestConditions), nameof(TestConditions.IsFeatureEnabled))]
    public void SkippedWhenFeatureEnabled()
    {
    }
}
```

> [!TIP]
> Related analyzer: [MSTEST0070](mstest-analyzers/mstest0070.md) - `[MemberCondition]` arguments should be valid.

### `ArchitectureConditionAttribute`

The `ArchitectureConditionAttribute`, introduced in MSTest 4.3, runs or skips tests based on the process architecture. Use the `TestArchitectures` flags enum to specify which architectures apply.

```csharp
[TestClass]
public class ArchitectureTests
{
    [TestMethod]
    [ArchitectureCondition(TestArchitectures.X64)]
    public void RunsOnX64()
    {
    }

    [TestMethod]
    [ArchitectureCondition(ConditionMode.Exclude, TestArchitectures.X86)]
    public void SkippedOnX86()
    {
    }
}
```

### `ExecutableConditionAttribute`

The `ExecutableConditionAttribute`, introduced in MSTest 4.3, runs or skips tests based on whether an external tool is available. The test runs only when the specified executable can be resolved; you can optionally pass arguments that are used when probing the tool.

```csharp
[TestClass]
public class ToolTests
{
    [TestMethod]
    [ExecutableCondition("git")]
    public void RunsWhenGitIsAvailable()
    {
    }

    [TestMethod]
    [ExecutableCondition("docker", "--version")]
    public void RunsWhenDockerResponds()
    {
    }
}
```

### `IgnoreAttribute`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.IgnoreAttribute> unconditionally skips a test class or method. Optionally provide a reason for ignoring.

> [!TIP]
> Related analyzer: [MSTEST0015](mstest-analyzers/mstest0015.md) - Test method should not be ignored. Enable this analyzer to detect tests that are permanently ignored.

```csharp
[TestClass]
public class IgnoreExamples
{
    [TestMethod]
    [Ignore]
    public void TemporarilyDisabled()
    {
        // This test is skipped
    }

    [TestMethod]
    [Ignore("Waiting for bug #123 to be fixed")]
    public void DisabledWithReason()
    {
        // This test is skipped with a documented reason
    }
}

[TestClass]
[Ignore("Entire class needs refactoring")]
public class IgnoredTestClass
{
    [TestMethod]
    public void Test1() { }  // Skipped

    [TestMethod]
    public void Test2() { }  // Skipped
}
```

#### Link to work items

When ignoring tests due to known issues, use <xref:Microsoft.VisualStudio.TestTools.UnitTesting.WorkItemAttribute> or <xref:Microsoft.VisualStudio.TestTools.UnitTesting.GitHubWorkItemAttribute> for traceability:

```csharp
[TestClass]
public class TrackedIgnoreExamples
{
    [TestMethod]
    [Ignore("Waiting for fix")]
    [WorkItem(12345)]
    public void TestWithWorkItem()
    {
        // Linked to work item 12345
    }

    [TestMethod]
    [Ignore("Known issue")]
    [GitHubWorkItem("https://github.com/owner/repo/issues/42")]
    public void TestWithGitHubIssue()
    {
        // Linked to GitHub issue #42
    }
}
```

## Best practices

1. **Use parallelization wisely**: Enable parallelization for independent tests, but use `DoNotParallelize` for tests that share state.

1. **Set appropriate timeouts**: Choose timeouts that allow normal execution but catch stuck tests. Consider slow CI environments.

1. **Prefer cooperative cancellation**: Use cooperative cancellation to avoid the overhead of extra task wrappers and prevent background execution of timed-out tests. Enable the [MSTEST0045](mstest-analyzers/mstest0045.md) analyzer to enforce this practice.

1. **Document ignored tests**: Always provide a reason and work item reference when ignoring tests.

1. **Use retries sparingly**: Address the root cause of flaky tests rather than relying on retries.

1. **Test OS-specific code appropriately**: Use `OSCondition` to run platform-specific tests only where they're applicable.

## See also

- [Configure MSTest](unit-testing-mstest-configure.md)
- [Test lifecycle](unit-testing-mstest-writing-tests-lifecycle.md)
- [Write tests in MSTest](unit-testing-mstest-writing-tests.md)
- [MSTEST0001: Use Parallelize attribute](mstest-analyzers/mstest0001.md)
- [MSTEST0041: Use condition-based attributes with test class](mstest-analyzers/mstest0041.md)
- [MSTEST0043: Use retry attribute on test method](mstest-analyzers/mstest0043.md)
- [MSTEST0045: Use cooperative cancellation for timeout](mstest-analyzers/mstest0045.md)
- [MSTEST0059: Use Parallelize attribute correctly](mstest-analyzers/mstest0059.md)
- [MSTEST0061: Use OSCondition attribute instead of runtime check](mstest-analyzers/mstest0061.md)
