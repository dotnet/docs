---
description: "The C# get keyword declares a get accessor in a property or indexer. It defines the code to retrieve the value of the property or indexed property."
title: "The get keyword: property accessor"
ms.date: 11/30/2026
ai-usage: ai-assisted
f1_keywords: 
  - "get_CSharpKeyword"
  - "get"
helpviewer_keywords: 
  - "get keyword [C#]"
---
# The `get` keyword

The `get` keyword defines an *accessor* method in a property or indexer that returns the property value or the indexer element. For more information, see [Properties](../../fundamentals/classes/properties.md), [Automatically implemented Properties](../../fundamentals/classes/properties.md#declare-an-auto-implemented-property), and [Indexers](../../programming-guide/indexers/index.md).

[!INCLUDE[csharp-version-note](../includes/initial-version.md)]

For simple cases where a property's `get` and `set` accessors perform no other operation than setting or retrieving a value in a private backing field, take advantage of the C# compiler's support for automatically implemented properties. The following example implements `Hours` as an automatically implemented property.

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="AutoImplementedProperties":::

> [!IMPORTANT]
> You can't use automatically implemented properties for [instance interface property declarations](interface.md#interface-properties) or the implementing declaration for a [partial property](./partial-member.md). The compiler interprets syntax matching an automatically implemented property as the declaring declaration, not an implementing declaration.

Often, the `get` accessor consists of a single statement that returns a value, as it did in the previous example. You can implement the `get` accessor as an expression-bodied member. The following example implements both the `get` and the `set` accessor as expression-bodied members.

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="GetSetExpressions":::

You might find that you need to implement one of the accessor bodies. Use a field backed property to let the compiler generate one accessor while you write the other by hand. Use the `field` keyword, added in C# 14, to access the compiler synthesized backing field:

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="FieldBackedProperty":::

The following example defines both a `get` and a `set` accessor for a property named `Seconds`. It uses a private field named `_seconds` to back the property value.

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="GetSetAccessors":::

An accessor can return a fallback instead of a stored value. For example, `get => _name ?? "NA";` returns `"NA"` when `_name` is null. Callers use the same property syntax whether a getter returns a field, computes a value, or retrieves data from another source.

The compiler and just-in-time (JIT) compiler can optimize simple accessor patterns, including direct reads and writes of backing fields. Actual optimizations depend on the runtime and calling context.

## Properties and reference arguments

A property that returns a value isn't a variable that you can pass as a [`ref`](method-parameters.md#ref-parameter-modifier) or [`out`](method-parameters.md#out-parameter-modifier) argument. Those parameter modifiers require a reference to a variable. For the parameter-passing rules, see [Pass by value and pass by reference](method-parameters.md#pass-by-value-and-pass-by-reference). For properties that return a reference instead of a value, see [Reference return values](../statements/jump-statements.md#ref-returns).

## Cached property values

For an expensive calculation, a getter can store the result in a private field and reuse it. This technique is *lazy evaluation*: the calculation runs when the value is first requested rather than when the object is created. Keep other property reads free of observable state changes.

:::code language="csharp" source="snippets/properties/Program.cs" id="FixedCache":::

The [`??=` operator](../operators/null-coalescing-operator.md) assigns the result only when `_fullName` is `null`. The input strings have `init` accessors, so callers can't reassign them after initialization.

If the inputs can change, invalidate the cached result in every setter that changes an input:

:::code language="csharp" source="snippets/properties/Program.cs" id="MutableCache":::

The next read recalculates the result after either name changes:

:::code language="csharp" source="snippets/properties/Program.cs" id="CacheUsage":::

These examples assume access from one thread at a time. For coordinated initialization across threads, consider <xref:System.Lazy`1>.

## Factory methods and get-only properties

A factory method can call a private constructor to initialize get-only auto-implemented properties:

:::code language="csharp" source="snippets/properties/Program.cs" id="Factory":::

`Text` stores a value for each instance. `Count` is a static property shared by the type, and its private setter lets the constructor update the count:

:::code language="csharp" source="snippets/properties/Program.cs" id="FactoryUsage":::

A get-only property prevents assignment after construction, but doesn't freeze an object referenced by the property. A private setter permits changes within the containing type after construction. For a comparison with `init`, see [Declare and initialize properties](../../fundamentals/classes/properties.md#initialize-a-get-only-property-in-a-constructor).

## C# Language Specification

[!INCLUDE[CSharplangspec](~/includes/csharplangspec-md.md)]

## See also

- [C# Keywords](./index.md)
- [Properties](../../fundamentals/classes/properties.md)
