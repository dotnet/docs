---
description: "The C# set keyword declares a set accessor in a property or indexer. It defines the code to set the value of the property or indexed property."
title: "The `set` keyword: property accessor"
ms.date: 11/30/2026
ai-usage: ai-assisted
f1_keywords: 
  - "set"
  - "set_CSharpKeyword"
helpviewer_keywords: 
  - "set keyword [C#]"
---
# The set keyword (C# Reference)

The `set` keyword defines an *accessor* method in a property or indexer that assigns a value to the property or the indexer element. For more information and examples, see [Properties](../../fundamentals/classes/properties.md), [Automatically implemented properties](../../fundamentals/classes/properties.md#declare-an-auto-implemented-property), and [Indexers](../../programming-guide/indexers/index.md).

[!INCLUDE[csharp-version-note](../includes/initial-version.md)]

For simple cases where a property's `get` and `set` accessors perform no other operation than setting or retrieving a value in a private backing field, use automatically implemented properties. The following example implements `Hours` as an automatically implemented property.

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="AutoImplementedProperties":::

> [!IMPORTANT]
> You can't use automatically implemented properties for [instance interface property declarations](interface.md#interface-properties) or the implementing declaration for a [partial property](./partial-member.md). The compiler interprets syntax matching an automatically implemented property as the declaring declaration, not an implementing declaration.

You might need to implement one of the accessor bodies. The `field` keyword, added in C# 14, declares a *field backed property*. Use a field backed property to let the compiler generate one accessor while you write the other by hand. Use the `field` keyword to access the compiler synthesized backing field:

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="FieldBackedProperty":::

Often, the `set` accessor consists of a single statement that assigns a value, as it did in the previous example. You can implement the `set` accessor as an expression-bodied member. The following example implements both the `get` and the `set` accessors as expression-bodied members.

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="GetSetExpressions":::

The following example defines both a `get` and a `set` accessor for a property named `Seconds`. It uses a private field named `_seconds` to back the property value.

:::code language="csharp" source="./snippets/PropertyAccessors.cs" id="GetSetAccessors":::

## Accessor accessibility

An accessor normally has the accessibility of its property or indexer. To restrict one accessor, declare both `get` and `set` (or `get` and `init`) and apply a more restrictive access modifier to one of them. For the basic rules and a `private set` example, see [Restrict accessor access](../../fundamentals/classes/properties.md#restrict-accessor-access).

When you override a property or indexer, match the accessibility required by the base declaration. The overridden accessors must also be accessible to the derived class. This example preserves the `protected set` accessor:

:::code language="csharp" source="snippets/properties/Program.cs" id="Override":::

The inherited `Update` method invokes the overridden setter:

:::code language="csharp" source="snippets/properties/Program.cs" id="OverrideUsage":::

For a `protected internal` member declared in another assembly, the override uses `protected`; see [`protected internal`](protected-internal.md).

An accessor that implicitly implements an interface member must be public. If the interface requires only `get`, the implementing property can add a restricted setter:

:::code language="csharp" source="snippets/properties/Program.cs" id="Interface":::

An explicit interface implementation has no access modifiers on either the property or its accessors. See [Interface properties](interface.md#interface-properties).

Property lookup and accessor accessibility are separate steps. If a derived class declares a public property with a private setter, an assignment through the derived type fails even if the base class has a public property of the same name with a public setter. The compiler doesn't fall back to that base setter. If the entire derived property is private and inaccessible to the caller, lookup can instead find an accessible base property. See [Hidden properties](new-modifier.md#hidden-properties).

For the precise visibility of a restricted accessor, see [Accessibility domain](accessibility-domain.md).

## C# language specification

[!INCLUDE[CSharplangspec](~/includes/csharplangspec-md.md)]

## See also

- [Properties](../../fundamentals/classes/properties.md)
