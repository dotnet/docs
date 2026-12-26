---
title: "MSTEST0090: Avoid enumerating queries for count or existence assertions"
description: "Learn about code analysis rule MSTEST0090: Avoid enumerating queries for count or existence assertions"
ms.date: 12/26/2026
f1_keywords:
- MSTEST0090
- AvoidEnumerableAssertionsOnQueryableAnalyzer
helpviewer_keywords:
- AvoidEnumerableAssertionsOnQueryableAnalyzer
- MSTEST0090
author: evangelink
ms.author: amauryleve
ai-usage: ai-generated
dev_langs:
- CSharp
- VB
---
# MSTEST0090: Avoid enumerating queries for count or existence assertions

| Property | Value |
|---|---|
| **Rule ID** | MSTEST0090 |
| **Title** | Avoid enumerating queries for count or existence assertions |
| **Category** | Performance |
| **Fix is breaking or non-breaking** | Non-breaking |
| **Enabled by default** | Yes |
| **Default severity** | Info |
| **Introduced in version** | 5.0.0 |
| **Is there a code fix** | No |

## Cause

An `Assert.HasCount`, `Assert.IsEmpty`, `Assert.IsNotEmpty`, or `Assert.ContainsSingle` call receives an <xref:System.Linq.IQueryable> that the assertion enumerates as an <xref:System.Collections.IEnumerable>.

## Rule description

An `IQueryable` usually represents a query that a provider, such as Entity Framework Core, translates and runs against a data source. When a collection assertion treats the query as an `IEnumerable`, it downloads and enumerates the query results to count them. A provider-side operation such as `Queryable.Count` or `Queryable.Any` translates the check into the query instead, for example into a `COUNT` or `EXISTS` statement.

The rule maps each assertion to the provider-side operation to use:

| Assertion | Provider-side operation |
|---|---|
| `Assert.HasCount` | `Queryable.Count` |
| `Assert.IsEmpty` | `Queryable.Any` |
| `Assert.IsNotEmpty` | `Queryable.Any` |
| `Assert.ContainsSingle` | `Queryable.Count` |

Starting with MSTest 5.0, `Assert.HasCount`, `Assert.IsEmpty`, and `Assert.IsNotEmpty` provide `IQueryable<T>` overloads that use provider-side operations. The rule doesn't report calls that bind to these overloads. It reports calls that view the query as an enumerable instead, for example through a cast to `IEnumerable<T>` or a call to `AsEnumerable()`, which doesn't materialize the query.

The rule reports `Assert.ContainsSingle` only when the code ignores the returned element, for example in an expression statement or a discard (`_ =`). When you use the returned element, the assertion needs to retrieve it, so the rule doesn't report the call.

The rule doesn't report `HasCount`, `IsEmpty`, or `IsNotEmpty` when the collection also implements `ICollection` or `ICollection<T>`, because those types already know their count. It also doesn't report materialized collections, such as the result of `ToList()` or `ToArray()`.

```csharp
[TestMethod]
public void ActiveCustomers_AreReturned()
{
    IQueryable<Customer> query = dbContext.Customers.Where(c => c.IsActive);

    Assert.HasCount(3, query.AsEnumerable()); // MSTEST0090
    Assert.ContainsSingle(query); // MSTEST0090
}
```

## How to fix violations

Keep the count or existence check on the query provider:

```csharp
[TestMethod]
public void ActiveCustomers_AreReturned()
{
    IQueryable<Customer> query = dbContext.Customers.Where(c => c.IsActive);

    Assert.HasCount(3, query);
    Assert.AreEqual(1, query.Count());
    Assert.IsTrue(query.Any());
}
```

If you need to inspect the elements, materialize the query once with `ToList()` or `ToArray()`, and then assert on the materialized collection.

No automatic code fix is available because the right replacement depends on whether you need the query results.

## When to suppress warnings

You can suppress warnings from this rule when the query runs in memory, for example over `Enumerable.AsQueryable()`, and enumeration cost doesn't matter, or when you intentionally test the enumeration behavior of the query.

## Suppress a warning

If you just want to suppress a single violation, add preprocessor directives to your source file to disable and then re-enable the rule.

```csharp
#pragma warning disable MSTEST0090
// The code that's violating the rule is on this line.
#pragma warning restore MSTEST0090
```

To disable the rule for a file, folder, or project, set its severity to `none` in the [configuration file](../../../fundamentals/code-analysis/configuration-files.md).

```ini
[*.{cs,vb}]
dotnet_diagnostic.MSTEST0090.severity = none
```

For more information, see [How to suppress code analysis warnings](../../../fundamentals/code-analysis/suppress-warnings.md).

## See also

- [MSTest assertions](../unit-testing-mstest-writing-tests-assertions.md)
