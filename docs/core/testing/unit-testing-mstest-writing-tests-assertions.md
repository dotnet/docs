---
title: MSTest assertions
description: Learn about MSTest assertions, including the Assert class and the legacy StringAssert and CollectionAssert classes, for validating test results.
author: Evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# MSTest assertions

Use the `Assert` classes of the <xref:Microsoft.VisualStudio.TestTools.UnitTesting> namespace to verify specific functionality. A test method exercises the code in your application but reports correctness only when you include `Assert` statements.

## Overview

MSTest provides three assertion classes:

| Class | Purpose |
|-------|---------|
| `Assert` | General-purpose assertions for values, types, and exceptions. |
| `StringAssert` | String-specific assertions for patterns, substrings, and comparisons. |
| `CollectionAssert` | Collection assertions for comparing and validating collections. |

> [!IMPORTANT]
> For new code, always use the `Assert` class. MSTest v5 removes the `StringAssert` and `CollectionAssert` classes. In MSTest v4 and earlier, they're maintained for backward compatibility, but they're not recommended because splitting assertions across three types hurts discoverability. For the replacement of each API, see [Migrate from MSTest v4 to v5](unit-testing-mstest-migration-v4-v5.md#stringassert-and-collectionassert-are-removed).

All assertion methods accept an optional message parameter that displays when the assertion fails, helping you identify the cause:

```csharp
Assert.AreEqual(expected, actual, "Values should match after processing");
```

## The `Assert` class

Use the <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert> class to verify that the code under test behaves as expected.

> [!NOTE]
> Starting with MSTest 4.0, all `Assert` APIs capture the argument expression and include it in failure messages. This support provides richer diagnostics without a manual `message` parameter.

### Common assertion methods

```csharp
[TestMethod]
public async Task AssertExamples()
{
    // Equality
    Assert.AreEqual(5, calculator.Add(2, 3));
    Assert.AreNotEqual(0, result);

    // Reference equality
    Assert.AreSame(expected, actual);
    Assert.AreNotSame(obj1, obj2);

    // Boolean conditions
    Assert.IsTrue(result > 0);
    Assert.IsFalse(string.IsNullOrEmpty(name));

    // Null checks
    Assert.IsNull(optionalValue);
    Assert.IsNotNull(requiredValue);

    // Type checks
    Assert.IsInstanceOfType<IDisposable>(obj);
    Assert.IsNotInstanceOfType<string>(obj);

    // Exception testing (MSTest v3.8+)
    Assert.ThrowsExactly<ArgumentNullException>(() => service.Process(null!));
    await Assert.ThrowsExactlyAsync<InvalidOperationException>(
        async () => await service.ProcessAsync());
}
```

### The `Assert.That` method

Starting with MSTest 4.0, `Assert.That` evaluates any Boolean expression and produces a clear failure message. For richer diagnostics, `Assert.That` uses `[CallerArgumentExpression]` to capture the expression text automatically.

```csharp
Assert.That(order.Total > 0);
```

### Available APIs

- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreNotEqual*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreNotSame*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreSame*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Contains*?displayProperty=nameWithType>
- `Assert.ContainsEntry` (MSTest 5.0 and later)
- `Assert.ContainsOnly` (MSTest 5.0 and later)
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ContainsSingle*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.DoesNotContain*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.DoesNotEndWith*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.DoesNotMatchRegex*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.DoesNotStartWith*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.EndsWith*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Fail*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.HasCount*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Inconclusive*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsEmpty*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsExactInstanceOfType*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsFalse*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsGreaterThan*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsGreaterThanOrEqualTo*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsInRange*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsInstanceOfType*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsLessThan*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsLessThanOrEqualTo*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNegative*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotEmpty*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotExactInstanceOfType*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotInstanceOfType*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotNull*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNull*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsPositive*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.MatchesRegex*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.StartsWith*?displayProperty=nameWithType>
- `Assert.That`
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Throws*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsAsync*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactlyAsync*?displayProperty=nameWithType>

> [!NOTE]
> Starting with MSTest 3.8, collection assertions include `Assert.Contains`, `Assert.DoesNotContain`, `Assert.HasCount`, `Assert.IsEmpty`, `Assert.IsNotEmpty`, and `Assert.ContainsSingle`.
>
> Starting with MSTest 3.10, comparison assertions include `Assert.IsInRange`, `Assert.IsGreaterThan`, `Assert.IsGreaterThanOrEqualTo`, `Assert.IsLessThan`, `Assert.IsLessThanOrEqualTo`, `Assert.IsPositive`, and `Assert.IsNegative`.
>
> Starting with MSTest 3.10, string-matching assertions include `Assert.StartsWith`, `Assert.EndsWith`, `Assert.MatchesRegex`, `Assert.DoesNotStartWith`, `Assert.DoesNotEndWith`, and `Assert.DoesNotMatchRegex`.
>
> Starting with MSTest 4.1, `Assert.IsExactInstanceOfType` and `Assert.IsNotExactInstanceOfType` require an exact type match. Unlike `Assert.IsInstanceOfType`, these methods don't match derived types.

### New collection and equivalence assertions in MSTest 4.3

> [!NOTE]
> The following assertion methods were introduced in MSTest 4.3.0.

- `Assert.AreSequenceEqual` / `Assert.AreNotSequenceEqual` — element-wise sequence comparison. Pass `SequenceOrder.InAnyOrder` to ignore element order.
- `Assert.AreEquivalent` / `Assert.AreNotEquivalent` — deep structural comparison of two objects or collections.
- `Assert.ContainsAll` / `Assert.DoesNotContainAll` — assert that a collection contains (or doesn't contain) every expected element.
- `Assert.AreAllNotNull` — assert that every element of a collection is non-`null`.
- `Assert.AreAllDistinct` — assert that all elements of a collection are distinct.
- `Assert.AreAllOfType` — assert that every element of a collection is of an expected type.

When comparing collections, prefer these methods over `Assert.AreEqual`, which compares references rather than elements.

MSTest 4.3 also adds:

- The experimental `Assert.AddValueFormatter` API to customize how values are rendered in assertion failure messages.
- <xref:System.Span`1> and <xref:System.Memory`1> overloads for `Assert.HasCount`.
- Structured assertion failure messages for `Assert.IsTrue`, `Assert.IsFalse`, `Assert.IsNull`, and `Assert.IsNotNull` that include the evaluated expression.
- Interpolated-string message overloads for the async `Assert.ThrowsAsync`/`Assert.ThrowsExactlyAsync` methods, and rejection of `ValueTask<TResult>`-returning delegates that would otherwise not be awaited.
- Complete exception details, including stack traces and inner exceptions, in `Assert.Throws*` failure messages.
- Assertion failure stacks that hide MSTest implementation frames and render built-in numeric values at full precision.

MSTest 4.4 adds span and memory overloads to `Assert.IsEmpty`, `Assert.IsNotEmpty`, and the remaining collection APIs. The overloads accept <xref:System.Span`1>, <xref:System.ReadOnlySpan`1>, <xref:System.Memory`1>, and <xref:System.ReadOnlyMemory`1>:

- All-item checks: `AreAllDistinct`, `AreAllNotNull`, and `AreAllOfType`.
- Comparisons: `AreEquivalent`, `AreNotEquivalent`, `AreSequenceEqual`, and `AreNotSequenceEqual`.
- Containment: `Contains`, `ContainsAll`, `ContainsSingle`, `DoesNotContain`, and `DoesNotContainAll`.

With MSTest 4.4 and MTP 2.4, capable IDEs and reporters receive assertion expected and actual values as separate structured properties. Consumers don't need to parse these values from the failure message.

`Assert.AddValueFormatter` returns an <xref:System.IDisposable> registration. Dispose the registration to remove the formatter. The formatter applies only to the current asynchronous context, so parallel tests can use different formatters without changing each other's output. Because the API is experimental in MSTest 4.3, acknowledge or suppress the `MSTESTEXP` diagnostic before you use it.

### New assertions in MSTest 5

> [!NOTE]
> The following assertions are available starting with MSTest 5.0, which is in preview.

#### Verify that every element matches a predicate

Use `Assert.ContainsOnly` to verify that every element of a collection satisfies a predicate. The predicate comes before the collection, like the existing predicate overloads of `Assert.Contains`. An empty collection passes.

```csharp
[TestMethod]
public void AllOrdersArePaid()
{
    IReadOnlyList<Order> orders = _service.GetOrders();

    Assert.ContainsOnly(order => order.IsPaid, orders);
}
```

When the assertion fails, the message reports the zero-based index and value of the first element that doesn't match, together with the predicate and collection expressions. MSTest visits each element at most once and stops at the first violation.

For the opposite check, use the predicate overload of `Assert.DoesNotContain`. Starting with MSTest 5.0, its failure message also reports the index and value of the first matching element.

```csharp
Assert.DoesNotContain(order => order.Total < 0, orders);
```

Analyzer [MSTEST0037](mstest-analyzers/mstest0037.md) suggests `Assert.ContainsOnly` when you write `Assert.IsTrue(collection.All(predicate))`.

#### Verify a dictionary entry

Use `Assert.ContainsEntry` to verify that a dictionary contains a key associated with an expected value:

```csharp
[TestMethod]
public void HeadersContainContentType()
{
    Dictionary<string, string> headers = _client.GetHeaders();

    Assert.ContainsEntry("Content-Type", "application/json", headers);
}
```

`Assert.ContainsEntry` accepts any `IEnumerable<KeyValuePair<TKey, TValue>>`:

- For an `IDictionary<TKey, TValue>` or `IReadOnlyDictionary<TKey, TValue>`, the assertion looks up the key once with `TryGetValue`, so it honors the dictionary's key comparer.
- For other sequences of pairs, the assertion scans the sequence once by using the default key comparer. It passes when any pair with the key has the expected value, which supports repeated keys such as HTTP headers.

Values are compared by using the default equality comparer. Unlike `Assert.AreEqual(expected, dictionary[key])`, a missing key produces an assertion failure instead of a <xref:System.Collections.Generic.KeyNotFoundException>. The failure message distinguishes a missing key, which lists up to 10 of the available keys, from a key that has a different value.

#### Count queries on the query provider

`Assert.HasCount`, `Assert.IsEmpty`, and `Assert.IsNotEmpty` have <xref:System.Linq.IQueryable`1> overloads. When the argument is statically typed as `IQueryable<T>`, these overloads use the query provider's count and existence operations instead of enumerating the query. For example, with a database query provider, the count runs on the database instead of loading every row:

```csharp
IQueryable<Customer> inactiveCustomers = dbContext.Customers.Where(c => !c.IsActive);

Assert.IsEmpty(inactiveCustomers);
```

To keep the enumerable behavior, cast the query to `IEnumerable<T>`. Analyzer [MSTEST0090](mstest-analyzers/mstest0090.md) reports other assertions that enumerate an `IQueryable` when a provider-side operation is available.

### Soft assertions with `Assert.Scope()`

> [!IMPORTANT]
> `Assert.Scope()` is an experimental API. Using it produces the `MSTESTEXP` diagnostic, which you suppress (for example, with `#pragma warning disable MSTESTEXP` or in your project's `.editorconfig` file) to acknowledge that the shape and behavior of the API can change in future releases.

By default, every assertion throws an <xref:Microsoft.VisualStudio.TestTools.UnitTesting.AssertFailedException> as soon as it fails, which ends the test immediately. `Assert.Scope()` introduces *soft assertions*: while a scope is active, assertion failures are collected instead of thrown, so execution continues and you can see every failure in the scope at once. When the scope is disposed, the collected failures are reported together:

```csharp
[TestMethod]
public void ValidatePerson()
{
    using (Assert.Scope())
    {
        Assert.AreEqual("Jane", person.FirstName); // failure collected, execution continues
        Assert.AreEqual("Doe", person.LastName);   // failure collected, execution continues
        Assert.IsTrue(person.IsActive);            // failure collected, execution continues
    }
    // On Dispose, all collected failures are reported together.
}
```

When the scope is disposed:

- If exactly one failure was collected, the original `AssertFailedException` is thrown.
- If multiple failures were collected, a single `AssertFailedException` is thrown that wraps all of them in an `AggregateException`.

#### Postconditions aren't enforced inside a scope

Because a failing assertion no longer throws inside a scope, code that runs after it can't rely on the assertion having succeeded. This applies to *every* postcondition, including nullability and type narrowing:

```csharp
using (Assert.Scope())
{
    Assert.IsNotNull(item);
    // 'item' might still be null here: the failure was collected, not thrown.
    Assert.AreEqual("expected", item.Value);
    // 'item.Value' might not equal "expected" either.
}
```

If a failed assertion would lead to a `NullReferenceException` (or any other exception) on a later line within the scope, that secondary exception is a symptom of the already-collected failure, not a separate bug. The original assertion failure is still reported when the scope is disposed.

#### Value-returning assertions return `null`/`default` on failure inside a scope

Some assertions return a value on success—for example, <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Throws*> and <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly*> return the caught exception, and <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ContainsSingle*> returns the matched element. When one of these assertions *fails* inside a scope, the failure is collected and the method returns `null`/`default` instead of throwing:

```csharp
using (Assert.Scope())
{
    // No exception is thrown by the lambda, so the assertion fails. The failure is
    // collected and 'ex' is null. Accessing 'ex' below throws NullReferenceException.
    InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => { });
    _ = ex.Message; // NullReferenceException—don't use the return value in a scope
}
```

Don't rely on the value returned by a soft assertion inside a scope. If you need the returned value (such as the caught exception), call the assertion *outside* the scope, or restructure the test so nothing depends on the return value until after the scope is disposed.

#### `Assert.Fail` and `Assert.Inconclusive` always throw

<xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Fail*> and <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Inconclusive*> are never soft. They always throw immediately, even inside a scope, because they express an unconditional test outcome. Use one of them when a condition is critical and the rest of the test can't meaningfully continue without it.

#### Nested scopes aren't supported

You can't nest `Assert.Scope()` calls. Only one assertion scope can be active at a time.

## The `StringAssert` class

Use the <xref:Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert> class to compare and examine strings.

> [!WARNING]
> MSTest v5 removes the `StringAssert` class. In MSTest v4 and earlier, it's maintained for backward compatibility only and isn't recommended for new code. All `StringAssert` methods have equivalents on the `Assert` class, which offers better discoverability. To migrate existing usages, see analyzer [MSTEST0046](mstest-analyzers/mstest0046.md).

Available APIs are:

- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert.Contains*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert.DoesNotMatch*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert.EndsWith*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert.Matches*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert.StartsWith*?displayProperty=nameWithType>

## The `CollectionAssert` class

Use the <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert> class to compare collections of objects, or to verify the state of a collection.

> [!WARNING]
> MSTest v5 removes the `CollectionAssert` class. In MSTest v4 and earlier, it's maintained primarily for backward compatibility and isn't recommended for new code. Every `CollectionAssert` method has an `Assert` replacement, which offers better discoverability. To migrate existing usages, see analyzer [MSTEST0068](mstest-analyzers/mstest0068.md) and [Migrate from MSTest v4 to v5](unit-testing-mstest-migration-v4-v5.md#stringassert-and-collectionassert-are-removed).

Available APIs are:

- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AllItemsAreInstancesOfType*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AllItemsAreNotNull*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AllItemsAreUnique*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AreEqual*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AreEquivalent*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AreNotEqual*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AreNotEquivalent*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.Contains*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.DoesNotContain*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.IsNotSubsetOf*?displayProperty=nameWithType>
- <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.IsSubsetOf*?displayProperty=nameWithType>

## Create custom assertions with `Assert.That`

The built-in assertion methods don't cover every scenario. To extend the assertion infrastructure with your own checks, MSTest exposes the <xref:Microsoft.VisualStudio.TestTools.UnitTesting.Assert.That?displayProperty=nameWithType> singleton property as an extensibility hook. You add custom assertions as C# extension methods on the `Assert` instance type, and callers invoke them with the familiar `Assert.That.MyAssertion(...)` syntax.

For better discoverability, organize project-wide assertions in a dedicated static class. Custom assertions reached through `Assert.That` show up alongside the built-in methods in IntelliSense, so consumers don't have to remember a separate helper type.

### Author a custom assertion

Add an extension method that targets the `Assert` type and throws <xref:Microsoft.VisualStudio.TestTools.UnitTesting.AssertFailedException> when the condition fails:

```csharp
using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

public static class CustomAssertExtensions
{
    public static void IsPrime(this Assert assert, int value)
    {
        if (value < 2 || Enumerable.Range(2, (int)Math.Sqrt(value) - 1).Any(i => value % i == 0))
        {
            throw new AssertFailedException($"Assert.That.IsPrime failed. Value <{value}> is not a prime number.");
        }
    }
}
```

### Use a custom assertion

After you import the namespace that contains your extension methods, call your custom assertion through `Assert.That`:

```csharp
[TestMethod]
public void Compute_ReturnsPrime()
{
    int result = _calculator.NextPrime(10);
    Assert.That.IsPrime(result);
}
```

### Extension hooks on `StringAssert` and `CollectionAssert`

The <xref:Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert.That?displayProperty=nameWithType> and <xref:Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.That?displayProperty=nameWithType> properties expose the same singleton pattern for backward compatibility. For new custom assertions, always target `Assert.That`. Otherwise, your helpers inherit the same discoverability problems as the legacy classes. MSTest v5 removes both hooks, so helpers that target them must change their extension receiver to `Assert`.

### `Assert.That` property versus `Assert.That(...)` method

> [!NOTE]
> Don't confuse the `Assert.That` singleton *property*—used as an extensibility hook—with the `Assert.That(() => condition)` *method* added in MSTest 3.8. The latter accepts a Boolean expression and produces detailed failure messages by analyzing the expression tree (for example, `Assert.That(() => order.Total > 0)`). The two APIs share a name but serve different purposes.

## Best practices

- **Use specific assertions**: Prefer `AreEqual` over `IsTrue(a == b)` for better failure messages.

- **Include descriptive messages**: Help identify failures quickly with clear assertion messages.

- **Test one thing at a time**: Each test method should verify a single behavior.

- **Use `Throws`/`ThrowsExactly` for exceptions**: In MSTest v3.8+, prefer `Assert.Throws`, `Assert.ThrowsExactly`, and their async counterparts (`ThrowsAsync`, `ThrowsExactlyAsync`) over the `ExpectedException` attribute.

- **Prefer `Assert` over `StringAssert`/`CollectionAssert`**: For better discoverability and consistency, use the `Assert` class. MSTest v5 removes the `StringAssert` and `CollectionAssert` classes.

- **Extend `Assert.That` for custom assertions**: For consistent discoverability, add custom assertions as extension methods on `Assert` and invoke them through `Assert.That`. Don't target `StringAssert.That` or `CollectionAssert.That` in new code.

## Related analyzers

The following analyzers help ensure proper usage of assertions:

- [MSTEST0006](mstest-analyzers/mstest0006.md) - Avoid `ExpectedException` attribute, use `Assert.Throws` methods instead.
- [MSTEST0017](mstest-analyzers/mstest0017.md) - Assertion arguments should be passed in the correct order.
- [MSTEST0023](mstest-analyzers/mstest0023.md) - Do not negate boolean assertions.
- [MSTEST0025](mstest-analyzers/mstest0025.md) - Prefer `Assert.Fail` over always-false conditions.
- [MSTEST0026](mstest-analyzers/mstest0026.md) - Assertion arguments should avoid conditional access.
- [MSTEST0032](mstest-analyzers/mstest0032.md) - Review always-true assert conditions.
- [MSTEST0037](mstest-analyzers/mstest0037.md) - Use proper assert methods.
- [MSTEST0038](mstest-analyzers/mstest0038.md) - Avoid `Assert.AreSame` with value types.
- [MSTEST0039](mstest-analyzers/mstest0039.md) - Use newer `Assert.Throws` methods.
- [MSTEST0040](mstest-analyzers/mstest0040.md) - Avoid using asserts in async void context.
- [MSTEST0046](mstest-analyzers/mstest0046.md) - Use `Assert` instead of `StringAssert`.
- [MSTEST0051](mstest-analyzers/mstest0051.md) - `Assert.Throws` should contain a single statement.
- [MSTEST0053](mstest-analyzers/mstest0053.md) - Avoid `Assert` format parameters.
- [MSTEST0058](mstest-analyzers/mstest0058.md) - Avoid asserts in catch blocks.
- [MSTEST0068](mstest-analyzers/mstest0068.md) - Use `Assert` instead of `CollectionAssert`.
- [MSTEST0090](mstest-analyzers/mstest0090.md) - Avoid enumerating `IQueryable` in assertions.

## See also

- [Write tests in MSTest](unit-testing-mstest-writing-tests.md)
- [Migrate from MSTest v4 to v5](unit-testing-mstest-migration-v4-v5.md)
- [Data-driven testing](unit-testing-mstest-writing-tests-data-driven.md)
- [TestContext class](unit-testing-mstest-writing-tests-testcontext.md)
- [MSTest analyzers](mstest-analyzers/overview.md)
