---
title: MSTest Performance rules (code analysis)
description: Learn about MSTest code analysis performance rules.
author: evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# MSTest performance rules

Performance rules support high-performance testing by identifying opportunities to optimize test execution speed.

## Rules in this category

| Rule ID | Title | Severity | Fix Available |
|---------|-------|----------|---------------|
| [MSTEST0001](mstest0001.md) | Use Parallelize attribute. | Info | Yes |
| [MSTEST0090](mstest0090.md) | Avoid enumerating queries for count or existence assertions. | Info | No |

## Common scenarios

### Test parallelization

By default, MSTest runs tests sequentially, which can significantly impact execution time for large test suites.

- **[MSTEST0001](mstest0001.md)**: Reminds you to explicitly enable parallelization with `[assembly: Parallelize]` or acknowledge sequential execution with `[assembly: DoNotParallelize]`.

**Why this matters**: Parallelization can dramatically reduce test execution time by running tests concurrently across multiple threads or processes. However, not all test suites are safe to parallelize (for example, tests that modify shared state). This rule ensures you make a conscious decision about parallelization.

**When to enable parallelization**:

- Tests are independent and don't share state.
- Tests don't rely on execution order.
- Tests don't modify global resources (databases, files, and environment variables).

**When to use DoNotParallelize**:

- Tests have dependencies on shared resources.
- Tests modify global state.
- Tests require specific execution order.
- You're debugging test failures.

### Assertions on queries

When you pass an `IQueryable` to a collection assertion that enumerates it, the assertion retrieves the query results just to count them.

- **[MSTEST0090](mstest0090.md)**: Recommends `Queryable.Count` or `Queryable.Any` for count and existence checks, so the query provider can run the check instead of returning every result.

**Why this matters**: Queries that a provider such as Entity Framework Core translates can return many rows. A provider-side count or existence check avoids transferring and materializing those rows in your test.

## Related documentation

- [Configure MSTest](../unit-testing-mstest-configure.md)
- [Running tests](../unit-testing-mstest-running-tests.md)
