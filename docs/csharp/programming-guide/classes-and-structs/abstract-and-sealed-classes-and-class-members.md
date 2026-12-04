---
title: "Abstract and Sealed Classes and Class Members"
description: Learn how to use the abstract and sealed modifiers in C# to create incomplete base classes or prevent class inheritance and further overriding of virtual members.
ms.date: 11/01/2026
helpviewer_keywords: 
  - "abstract classes [C#]"
  - "sealed classes [C#]"
  - "C# language, abstract classes"
  - "C# language, sealed"
ms.assetid: 99aa52f7-b435-43f9-936e-2470af734c4e
---
# Abstract and Sealed Classes and Class Members (C# Programming Guide)

In object-oriented programming, classes can participate in an inheritance hierarchy where a *base class* supplies common characteristics and *derived classes* customize or extend that behavior. C# provides two modifiers to control this inheritance:

- The [`abstract`](../../language-reference/keywords/abstract.md) keyword allows you to define incomplete classes and members that derived classes must implement.
- The [`sealed`](../../language-reference/keywords/sealed.md) keyword prevents other classes from inheriting from a class, or prevents derived classes from overriding specific virtual members.

The `abstract` and `sealed` modifiers are mutually exclusive for classes: an `abstract` class requires derived classes, whereas a `sealed` class forbids inheritance.

## Abstract classes and class members

You declare an abstract class by adding the `abstract` keyword before the class definition:

[!code-csharp[csProgGuideInheritance#13](~/samples/snippets/csharp/VS_Snippets_VBCSharp/csProgGuideInheritance/CS/Inheritance.cs#13)]

You cannot *instantiate* an abstract class&mdash;that is, you cannot create an object directly from it using the `new` operator. Attempting to write `new A()` generates compiler error CS0144.

Instead, the purpose of an abstract class is to serve as a shared base class for multiple derived classes. For example, a class library might define an abstract `Shape` class with shared properties like `Color`, and require applications to create concrete derived classes such as `Circle` or `Rectangle` that supply shape-specific logic.

### Abstract members

Abstract classes can also define abstract members, including methods, properties, indexers, and events. To declare an abstract member, include the `abstract` modifier in its declaration—for example, before a method's return type:

[!code-csharp[csProgGuideInheritance#14](~/samples/snippets/csharp/VS_Snippets_VBCSharp/csProgGuideInheritance/CS/Inheritance.cs#14)]

All `abstract` members are `virtual`; `abstract` applies an additional restriction to a `virtual` member by omitting its implementation body. Any concrete (non-abstract) class derived from the abstract class must provide an implementation for all inherited abstract members using the [`override`](../../language-reference/keywords/override.md) keyword.

When an abstract class inherits a virtual member from a base class, it can override the virtual member and optionally declare it `abstract`:

[!code-csharp[csProgGuideInheritance#15](~/samples/snippets/csharp/VS_Snippets_VBCSharp/csProgGuideInheritance/CS/Inheritance.cs#15)]

Because an `abstract` member remains `virtual`, `DoWork` is still virtual to classes inheriting from `E`. However, redeclaring a `virtual` member as `abstract` hides the original implementation from further derived classes—in the preceding example, `DoWork` on class `F` cannot call `DoWork` on class `D`. In this way, an abstract class can force subsequent derived classes to provide new implementations for inherited virtual members.

## Sealed classes and class members

You declare a class as [`sealed`](../../language-reference/keywords/sealed.md) by putting the `sealed` keyword before the class definition:

[!code-csharp[csProgGuideInheritance#16](~/samples/snippets/csharp/VS_Snippets_VBCSharp/csProgGuideInheritance/CS/Inheritance.cs#16)]

A sealed class cannot be used as a base class; other classes cannot derive (inherit) from it. Sealed classes prevent unintended extension and allow the runtime to perform devirtualization optimizations that can make calling class members slightly faster.

### Sealed members

You can also seal an individual member on a derived class that is overriding a virtual member of a base class. Sealing an overridden member stops the virtual behavior for any further derived classes. To seal a member, place the `sealed` keyword before the `override` keyword in the member declaration:

[!code-csharp[csProgGuideInheritance#17](~/samples/snippets/csharp/VS_Snippets_VBCSharp/csProgGuideInheritance/CS/Inheritance.cs#17)]

In the preceding example, any class derived from `D` inherits `DoWork`, but cannot override it because `D` declared it `sealed`.

## See also

- [The C# type system](../../fundamentals/types/index.md)
- [Inheritance](../../fundamentals/object-oriented/inheritance.md)
- [Methods](./methods.md)
- [Fields](./fields.md)
- [How to define abstract properties](./how-to-define-abstract-properties.md)
