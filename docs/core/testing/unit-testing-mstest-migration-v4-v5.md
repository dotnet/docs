---
title: MSTest migration from v4 to v5
description: Learn about the breaking changes in MSTest v5 and how to migrate your test projects from MSTest v4.
author: Evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-generated
---

# Migrate from MSTest v4 to v5

MSTest v5 is in preview. This migration guide describes the breaking changes in MSTest v5 and how to update your test projects. MSTest v5 ships alongside Microsoft.Testing.Platform (MTP) v3. For the platform changes, see [Migrate from Microsoft.Testing.Platform v2 to v3](microsoft-testing-platform-migration-from-v2-to-v3.md).

> [!IMPORTANT]
> MSTest v5 is a preview release. The information in this article might change before the stable release.

> [!NOTE]
> MSTest v5 isn't binary compatible with MSTest v4. Recompile any library that was compiled against v4, including custom test attributes, custom assertion extensions, and shared fixture libraries.

> [!TIP]
> Before you upgrade, fix the warnings from [MSTEST0044](./mstest-analyzers/mstest0044.md), [MSTEST0046](./mstest-analyzers/mstest0046.md), and [MSTEST0068](./mstest-analyzers/mstest0068.md) while you're still on v4. These analyzers help you move away from `[DataTestMethod]`, `StringAssert`, and `CollectionAssert`, which v5 removes.

## Supported target frameworks

MSTest v5 drops the dedicated .NET 8 and .NET 9 assets from the framework, adapter, SDK, hosting, and UI Automation packages, and from the modern UWP and WinUI assets. The supported modern .NET targets are .NET 10 and .NET 11. .NET Framework, .NET Standard, and classic UWP assets remain where they were previously provided.

If your test project targets .NET 8 or .NET 9, retarget it to .NET 10 or later before you upgrade, or keep using MSTest v4.

## Source breaking changes

These breaking changes might cause your test projects to fail to compile.

### `StringAssert` and `CollectionAssert` are removed

The `StringAssert` and `CollectionAssert` classes, including their `That` extension hooks, are removed. Every operation is available on the `Assert` class. Pass an optional `message` argument to every replacement the same way as before.

| `StringAssert` API | Replacement |
|--------------------|-------------|
| `Contains(value, substring)` | `Assert.Contains(substring, value)` |
| `StartsWith(value, substring)` | `Assert.StartsWith(substring, value)` |
| `EndsWith(value, substring)` | `Assert.EndsWith(substring, value)` |
| `Matches(value, pattern)` | `Assert.MatchesRegex(pattern, value)` |
| `DoesNotMatch(value, pattern)` | `Assert.DoesNotMatchRegex(pattern, value)` |
| `That` | Change the extension receiver to `Assert` and call `Assert.That`. |

The default substring, prefix, and suffix comparisons remain ordinal. Keep any explicit `StringComparison` values, regular expression options, and timeouts.

| `CollectionAssert` API | Replacement |
|------------------------|-------------|
| `AreEqual(expected, actual)` | `Assert.AreSequenceEqual(expected, actual)` |
| `AreNotEqual(notExpected, actual)` | `Assert.AreNotSequenceEqual(notExpected, actual)` |
| `AreEqual(expected, actual, comparer)` | `Assert.AreSequenceEqual(expected, actual, equalityComparer)` |
| `AreNotEqual(notExpected, actual, comparer)` | `Assert.AreNotSequenceEqual(notExpected, actual, equalityComparer)` |
| `AreEquivalent(expected, actual)` | `Assert.AreSequenceEqual(expected, actual, SequenceOrder.InAnyOrder)` |
| `AreNotEquivalent(notExpected, actual)` | `Assert.AreNotSequenceEqual(notExpected, actual, SequenceOrder.InAnyOrder)` |
| `AreEquivalent<T>(expected, actual, comparer)` | `Assert.AreSequenceEqual(expected, actual, comparer, SequenceOrder.InAnyOrder)` |
| `AreNotEquivalent<T>(notExpected, actual, comparer)` | `Assert.AreNotSequenceEqual(notExpected, actual, comparer, SequenceOrder.InAnyOrder)` |
| `Contains(collection, element)` | `Assert.Contains(element, collection)` |
| `DoesNotContain(collection, element)` | `Assert.DoesNotContain(element, collection)` |
| `AllItemsAreNotNull(collection)` | `Assert.AreAllNotNull(collection)` |
| `AllItemsAreUnique(collection)` | `Assert.AreAllDistinct(collection)` |
| `AllItemsAreInstancesOfType(collection, typeof(T))` | `Assert.ContainsOnly(item => item is null \|\| item is T, collection)` |
| `AllItemsAreInstancesOfType(collection, expectedType)` | `Assert.AreAllOfType(expectedType, collection?.Cast<object?>().Where(item => item is not null))` |
| `IsSubsetOf(subset, superset)` | `Assert.ContainsAll((IEnumerable)subset, superset)` |
| `IsNotSubsetOf(subset, superset)` | `Assert.DoesNotContainAll((IEnumerable)subset, superset)` |
| `That` | Change the extension receiver to `Assert` and call `Assert.That`. |

Some replacements aren't exact renames. Review the following differences when you migrate:

- **Element type checks:** `CollectionAssert.AllItemsAreInstancesOfType` ignored `null` elements, but `Assert.AreAllOfType` rejects them. The replacements in the preceding table preserve the old behavior. Use an unfiltered `Assert.AreAllOfType` call only when you want the stricter `null` handling.
- **Comparers:** The ordered equality overloads that accepted an `IComparer` now require an `IEqualityComparer` or `IEqualityComparer<T>`. Comparers such as `StringComparer.OrdinalIgnoreCase` already implement both. For a custom ordering comparer, implement equality as `Compare(x, y) == 0`. The legacy overloads rejected a `null` comparer, but the sequence assertions treat `null` as the default comparer.
- **Nested collections:** `CollectionAssert.AreEqual` traversed nested enumerables. `Assert.AreSequenceEqual` uses the element equality comparer instead, so independently allocated nested lists aren't equal by default. For deep object-graph comparison, use `Assert.AreEquivalent`. For nested arrays, you can pass `StructuralComparisons.StructuralEqualityComparer`.
- **Multiset equivalence:** `Assert.AreEquivalent` isn't the replacement for `CollectionAssert.AreEquivalent`. Its comparison of enumerables is order-sensitive and recursive. Use `Assert.AreSequenceEqual` with `SequenceOrder.InAnyOrder` instead.
- **Subsets:** Subset assertions preserve multiplicity, so `[1, 1]` isn't a subset of `[1]`. The negative assertion means *not all* elements are present, not that no elements overlap.

For custom assertion extensions that targeted `StringAssert.That` or `CollectionAssert.That`, change the extension receiver to `Assert`. For more information, see [Create custom assertions with `Assert.That`](unit-testing-mstest-writing-tests-assertions.md#create-custom-assertions-with-assertthat).

### `DataTestMethodAttribute` is removed

Replace `[DataTestMethod]` with `[TestMethod]`. Analyzer [MSTEST0044](./mstest-analyzers/mstest0044.md) offers a code fix in MSTest v4.

Unlike `DataTestMethodAttribute`, `TestMethodAttribute` isn't inherited. If an override of a virtual test method previously inherited `[DataTestMethod]` from the base method, apply `[TestMethod]` explicitly to the override. Otherwise, MSTest no longer discovers the override.

### Several attributes are sealed

The following attributes are now sealed:

- `DiscoverInternalsAttribute`
- `DoNotParallelizeAttribute`
- `ParallelizeAttribute`
- `TestDataSourceDiscoveryAttribute`
- `STATestClassAttribute`
- `WinUITestTargetAttribute`
- The UWP and WinUI `UITestMethodAttribute` implementations

To create custom execution attributes, derive from `TestClassAttribute` or `TestMethodAttribute` instead. `DataRowAttribute` remains extensible, including its `GetDisplayName` override.

### Obsolete `TestResult` properties are removed

The obsolete `TestResult.InnerResultsCount`, `TestResult.DatarowIndex`, and `TestResult.ReturnValue` properties are removed. These properties had no supported effect. Stop reading or assigning them, for example in custom `TestMethodAttribute.ExecuteAsync` implementations.

### `DeploymentItemAttribute` isn't available on .NET Standard 2.0

`DeploymentItemAttribute` is removed from the .NET Standard 2.0 assembly. Projects that use `[DeploymentItem]` must target a supported .NET Framework or .NET version. Deployment remains unsupported for UWP and WinUI.

### `IQueryable<T>` overloads for count and emptiness assertions

MSTest v5 adds `IQueryable<T>` overloads for `Assert.HasCount`, `Assert.IsEmpty`, and `Assert.IsNotEmpty`. When the argument is statically typed as `IQueryable<T>`, overload resolution now selects these overloads, which run count and existence operations on the query provider instead of enumerating the query.

The new overloads also make explicit generic calls with a `null` or `default` argument, such as `Assert.IsEmpty<int>(default!)`, ambiguous (`CS0121`) across all three assertion families, even when your code doesn't use queries. To keep enumerable behavior or to resolve the ambiguity, cast the argument to `IEnumerable<T>`:

```csharp
Assert.IsEmpty<int>((IEnumerable<int>)default!);
```

### `MSTest.Analyzers` requires Roslyn 4.14

`MSTest.Analyzers` and its code fixes require Roslyn 4.14 or later, which ships with Visual Studio 2022 version 17.14 and .NET SDK 9.0.300 or later. The compiler host supplies Roslyn; the package doesn't bundle it. If you build with an older host, keep using `MSTest.Analyzers` 4.x.

## Behavior breaking changes

These breaking changes might change how your tests run without causing compilation errors.

### Result directories no longer fall back to the assembly directory

On modern .NET, when deployment is enabled but the run has no deployment items, MSTest v4 mapped `TestContext.TestRunDirectory`, `ResultsDirectory`, `TestRunResultsDirectory`, and `TestResultsDirectory` to the test assembly directory. A test that wrote result files there could overwrite inputs or test binaries.

Starting with MSTest v5, MSTest creates the per-run directory layout even when there are no deployment items:

- `TestRunDirectory` is the run-specific deployment root.
- `ResultsDirectory` and `TestResultsDirectory` resolve to the *In* subdirectory.
- `TestRunResultsDirectory` resolves to *In\\\<MachineName>*.
- `DeploymentDirectory` is unchanged and remains the test assembly directory.

Runs with deployment items and .NET Framework runs keep their existing behavior. The existing `DeleteDeploymentDirectoryAfterTestRunIsComplete` setting still applies, so register files that you want to keep with `TestContext.AddResultFile`.

To restore the v4 behavior, set `CreateDeploymentDirectoriesWithoutDeploymentItems` to `false` in *.runsettings*, or `mstest:deployment:createDirectoriesWithoutDeploymentItems` to `false` in *testconfig.json*:

```json
{
  "mstest": {
    "deployment": {
      "createDirectoriesWithoutDeploymentItems": false
    }
  }
}
```

### The flat `orderTestsByNameInClass` key is ignored

MSTest 4.3 moved the *testconfig.json* setting `mstest:orderTestsByNameInClass` to `mstest:execution:orderTestsByNameInClass` and kept the old key as a deprecated fallback. MSTest v5 ignores the old key. Move the setting under `execution`:

```json
{
  "mstest": {
    "execution": {
      "orderTestsByNameInClass": true
    }
  }
}
```

### The `microsoft.visualstudio.qualitytools` app.config section is no longer read

On .NET Framework, MSTest v5 no longer reads the Beta2 `microsoft.visualstudio.qualitytools` section in *app.config*. Rename the section declaration and element to `microsoft.visualstudio.testtools`. Data source configuration in *app.config* remains supported with the canonical name.

### MSTest.Analyzers reports new diagnostics

Several existing analyzers report more cases in MSTest v5. For example, [MSTEST0032](./mstest-analyzers/mstest0032.md) now warns when an `Assert.IsTrue` or `Assert.IsFalse` call is guaranteed to pass by its enclosing branch. If your project treats warnings as errors, you might see new build errors. For the complete list of rules, see [MSTest code analysis](./mstest-analyzers/overview.md).

### Cleanup failures are reported as hierarchy nodes

On Microsoft.Testing.Platform, MSTest reports class and assembly cleanup failures as hierarchy nodes. Test outcomes and canonical test counts are unchanged. Clients that don't support hierarchy receive a flat failure projection. VSTest behavior is unchanged.

### Parallelization banner is hidden with minimal output

When Microsoft.Testing.Platform runs with `--output minimal`, MSTest no longer prints the test parallelization banner.

## Packaging changes

- `MSTest.TestAdapter` ships its ordinary assemblies as NuGet `lib` assets. The UWP and WinUI payloads are selected through the existing application-model properties, so UWP and WinUI libraries can consume the framework UI APIs without taking a dependency on the adapter.
- Some MSTest APIs moved into the core framework assembly. MSTest preserves binary references to the relocated APIs, including existing Playwright integrations and legacy assembly-qualified configuration names.

## See also

- [Migrate from Microsoft.Testing.Platform v2 to v3](microsoft-testing-platform-migration-from-v2-to-v3.md)
- [Migrate from MSTest v3 to v4](unit-testing-mstest-migration-v3-v4.md)
- [MSTest assertions](unit-testing-mstest-writing-tests-assertions.md)
- [Configure MSTest](unit-testing-mstest-configure.md)
