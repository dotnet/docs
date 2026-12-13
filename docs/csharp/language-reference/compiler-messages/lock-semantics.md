---
title: Lock statement errors and warnings
description: This article helps you diagnose and correct compiler errors and warnings when you use the `lock` statement.
f1_keywords:
  - "CS0185"
  - "CS9216"
  - "CS9217"
helpviewer_keywords:
  - "CS0185"
  - "CS9216"
  - "CS9217"
ms.date: 05/02/2024
---
# Errors and warnings related to the `lock` statement and thread synchronization

There are a few *errors* related to the `lock` statement and thread synchronization:

<!-- The text in this list generates issues for Acrolinx, because they don't use contractions.
That's by design. The text closely matches the text of the compiler error / warning for SEO purposes.
 -->
- [**CS0185**](#lock-statement-errors): *'type' is not a reference type as required by the lock statement.*
- [**CS9217**](#lock-statement-errors): *A 'ref' local cannot be preserved across 'await' or 'yield' boundary.*

In addition, the compiler might produce the following *warning* related to `lock` statements and thread synchronization:

- [**CS9216**](#lock-warning): *A value of type `System.Threading.Lock` converted to a different type will use likely unintended monitor-based locking in `lock` statement.*

## lock statement errors

- **CS0185**: *'type' is not a reference type as required by the lock statement.*
- **CS9217**: *A 'ref' local cannot be preserved across 'await' or 'yield' boundary.*

To fix these errors, apply the following changes:

- The object being `lock`ed must be a reference type. Value types aren't allowed (**CS0185**).
- A `ref` local can't be used across an `await` expression or a `yield return` statement (**CS9217**). Use the `ref` local only in a section of code that doesn't contain an `await` or `yield return`, or copy the value to a non-`ref` local.

You can use a `lock` statement, including one on a <xref:System.Threading.Lock> object, in `async` methods and async lambda expressions. However, the body of the `lock` statement can't contain an `await` expression ([**CS1996**](async-await-errors.md#await-expression-requirements)), and the body of a `lock` statement on a `System.Threading.Lock` object can't contain a `yield return` statement ([**CS4007**](async-await-errors.md#await-expression-requirements)).

## lock warning

- **CS9216**: *A value of type `System.Threading.Lock` converted to a different type will use likely unintended monitor-based locking in `lock` statement.*

Beginning with C# 13, the [`lock`](../statements/lock.md) generates specialized code when the target object is a `System.Threading.Lock` object. The compiler generates this warning when you're using a `Lock` object, but your code converts its type to something else. Therefore, the compiler generates the general locking code, not the locking code specific to the `Lock` type. For example:

```csharp
object lockObject = new System.Threading.Lock();

lock (lockObject) // CS9216
{
    // .. Your code
}
```

You should ensure the variable or expression represents the type of the `Lock` object.
