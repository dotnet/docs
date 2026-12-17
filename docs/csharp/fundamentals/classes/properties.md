---
title: Declare and initialize properties
description: Learn how to declare auto-implemented, computed, and field-backed properties in C#, control accessor access, and use init and required for initialization.
ms.date: 12/17/2026
ms.topic: concept-article
ai-usage: ai-assisted
f1_keywords:
  - "cs.properties"
  - "propertyInitializer_CSharpKeyword"
helpviewer_keywords:
  - "properties [C#]"
  - "auto-implemented properties [C#]"
---

# Declare and initialize properties

A *property* is a member that exposes a value through methods called *accessors*. Use properties to expose a class's data while the class controls how callers read or change it. A property can store a value, calculate a result, or validate an assignment without changing how callers use the member.

> [!NOTE]
> This article is part of the **Fundamentals** section for developers who already know at least one programming language and are learning C#. If you're new to programming, start with the [Get started](../../tour-of-csharp/tutorials/index.md) tutorials first.

Use this article to declare properties, supply initial values, and control later changes. For an introduction to class members, see [Class members and instances](index.md).

## Declare an auto-implemented property

When you want a property to store a value without accessor bodies, declare an auto-implemented property. The `AudioClip` class exposes its `Title` and `DurationSeconds` values with auto-implemented properties:

:::code language="csharp" source="snippets/properties/Program.cs" id="AutoDeclaration":::

The [`get`](../../language-reference/keywords/get.md) accessor returns the value when you read the property. The [`set`](../../language-reference/keywords/set.md) accessor receives a new value when you assign to the property.

An *auto-implemented property* declares accessors with semicolons instead of bodies. The compiler supplies the accessors and a private *backing field*, a field that stores the property's value. For the complete property rules, see [Properties in the C# specification](~/_csharpstandard/standard/classes.md#157-properties).

Use the property name to read or assign its value, just as you would with a field:

:::code language="csharp" source="snippets/properties/Program.cs" id="AutoUsage":::

A *property initializer* supplies an initial value in the declaration, as `= "Untitled"` does for `Title`. Without an initializer, the backing field starts with its type's [default value](../../language-reference/builtin-types/default-values.md). For example, `DurationSeconds` starts at `0`.

An *object initializer* supplies member values when you create an object, as the braces after `new AudioClip` do. Those assignments run after the constructor and call the property's `set` or `init` accessor. See [Object and collection initializers](../../programming-guide/classes-and-structs/object-and-collection-initializers.md) for more examples.

The final assignment changes an existing object. A property with an accessible `set` accessor permits both initialization and subsequent *mutation*, a change to an object's state.

To add to a property's current value, use `+=`:

:::code language="csharp" source="snippets/properties/Program.cs" id="CompoundUsage":::

A *compound assignment* combines an operation with assignment. For the integer property in this example, `+=` reads the current value through `get`, adds `3`, and writes the result through `set`. See [Compound assignment](../../language-reference/operators/assignment-operator.md#compound-assignment) for the complete rules.

## Calculate a value from other properties

If you want a value to reflect other members, you might calculate it in a `get` accessor:

:::code language="csharp" source="snippets/properties/Program.cs" id="ComputedDeclaration":::

A *computed property* calculates its value when you read it. `Area` has no backing field. Its *expression body*, the `=>` followed by an expression, is shorthand for `get { return Width * Height; }`. See [Expression body definitions](../../language-reference/operators/lambda-operator.md#expression-body-definition).

Each read uses the current width and height:

:::code language="csharp" source="snippets/properties/Program.cs" id="ComputedUsage":::

`Area` is *read-only*: it has a `get` accessor and no `set` or `init` accessor. Assign to `Width` or `Height` to change the result. A read-only computed property can return different values as the object's other state changes.

For expensive or stateful calculations, a design might calculate the value eagerly, calculate it lazily on the first read, or cache a result. Choose an approach based on when the input data changes and when callers need the value. See [Cached property values](../../language-reference/keywords/get.md#cached-property-values) for an example.

## Add logic with a field-backed property

When you want to check a value before you store it, give the `set` accessor a body:

:::code language="csharp" source="snippets/properties/Program.cs" id="FieldDeclaration":::

A *field-backed property* uses the [`field`](../../language-reference/keywords/field.md) keyword to access its compiler-generated backing field. This syntax is available in C# 14 and later. The compiler implements `get;`, and the custom `set` accessor checks the supplied value before it updates `field`.

If your code already declares a field named `field`, use `@field` to refer to that field inside an accessor. To avoid conflicts with the contextual keyword and make upgrades easier, don't name fields `field`, even when you target an earlier C# version.

Inside a `set` or `init` accessor, the [`value`](../../language-reference/keywords/value.md) keyword names the value the caller supplied. In this example, a value outside the range 0 through 100 causes an <xref:System.ArgumentOutOfRangeException>. Because the checks precede the assignment to `field`, a rejected assignment leaves the stored value unchanged:

:::code language="csharp" source="snippets/properties/Program.cs" id="FieldUsage":::

A property initializer such as `= 50` writes the backing field directly, without calling the `set` accessor. Choose an initial value that meets the same rules as later assignments.

For a field-backed property, you can implement `get`, `set`, or `init`, or combine an implemented accessor with a semicolon accessor. You can also declare a separate private backing field when your implementation needs one. Callers use the same property syntax regardless of how you store or calculate the value.

## Create a read-only property

To keep a property read-only after initialization, assign its value either in a constructor or while you create the object with an `init` accessor.

### Initialize a get-only property in a constructor

If the value comes from the containing type, declare an auto-implemented property with only `get` and assign it in a constructor:

:::code language="csharp" source="snippets/properties/Program.cs" id="GetOnlyDeclaration":::

The caller supplies the constructor argument and then reads the property:

:::code language="csharp" source="snippets/properties/Program.cs" id="GetOnlyUsage":::

Unlike the computed `Area` property, `Code` stores a value. A get-only auto-implemented property permits assignments in its declaration or the containing type's instance constructors, but not in other methods or object initializers. See [Constructors](../../programming-guide/classes-and-structs/constructors.md).

A class can also expose a *factory method*, a method that creates and returns an instance, to call a private constructor. The same get-only property rules apply. See [Factory methods and get-only properties](../../language-reference/keywords/get.md#factory-methods-and-get-only-properties).

### Allow initialization with init

If callers need to supply a value when they create an object, but shouldn't change it later, use `init` instead of `set`:

:::code language="csharp" source="snippets/properties/Program.cs" id="InitDeclaration":::

An [`init`](../../language-reference/keywords/init.md) accessor permits assignment during object construction, including an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="InitUsage":::

After initialization, `export.Format = "pdf";` is a compile-time error. Use `private set` instead when methods in the containing type need to change the property after construction.

An `init` accessor permits an initial assignment; it doesn't require one. The final line creates options without an object initializer, so `Format` keeps its property initializer value, `"png"`.

`init` controls when you can assign a value; [`required`](../../language-reference/keywords/required.md) requires an assignment. A required property with `set` still permits later mutation.

An init-only property prevents reassignment of the property. If the property holds a reference to a mutable object, that object can still change. For example, an init-only list property doesn't prevent callers from adding list items.

You can also validate a value in an `init` accessor. The `Label` property checks the initial text before it stores the value in its backing field:

:::code language="csharp" source="snippets/properties/Program.cs" id="ValidatedInitDeclaration":::

The object initializer calls the `init` accessor, which trims the accepted text:

:::code language="csharp" source="snippets/properties/Program.cs" id="ValidatedInitUsage":::

The `Label` property also uses `required` to require an initial assignment. See [Require an initial assignment](#require-an-initial-assignment) for details.

## Restrict accessor access

If you want callers to read a property while your class controls later updates, give the `set` accessor a more restrictive access level:

:::code language="csharp" source="snippets/properties/Program.cs" id="PrivateSetDeclaration":::

The `public` property makes `get` accessible to callers. The `private set` accessor allows assignments only inside `Counter`. Unlike `init`, `private set` lets the `Increment` method update `Count` after construction:

:::code language="csharp" source="snippets/properties/Program.cs" id="PrivateSetUsage":::

By default, an accessor has the accessibility of its property. When a property has both `get` and `set` (or `get` and `init`), you can restrict one accessor. That accessor must be more restrictive than the property. For example, a `public` property can have `private set`, but a `private` property can't have `public set`. See [Class accessibility](access-modifiers.md) for access levels and the [`set` reference](../../language-reference/keywords/set.md#accessor-accessibility) for inheritance and interface rules.

## Require an initial assignment

If you want the compiler to require an initial assignment, add `required` to the property declaration:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredDeclaration":::

The [`required`](../../language-reference/keywords/required.md) modifier makes initialization a compile-time requirement. Callers ordinarily satisfy that requirement with an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredUsage":::

Think of `required` as a compile-time definite-assignment check for object creation: code that creates an object must assign each required property or use a constructor marked with <xref:System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute>. A nullable required property still needs an assignment, but that assignment can be `null`. The `required` modifier checks that an assignment exists; it doesn't check whether the value is useful. The earlier `new Playlist { Title = "" }` satisfies the requirement with an empty string.

The following **separate, intentionally invalid example** omits the required assignment. It produces compiler error **CS9035** and is excluded from the runnable examples:

:::code language="csharp" source="snippets/properties/expected-errors/MissingRequired.cs" id="MissingRequired":::

Unlike the `Label` example, `required` doesn't validate the assigned value. A *nullable reference type*, such as `string?`, expresses that a reference can be `null`. See [Nullable reference types](../null-safety/nullable-reference-types.md). A required nullable property still requires an assignment, but that assignment can be `null`:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredNullableDeclaration":::

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredNullable":::

With [nullable warnings enabled](../null-safety/nullable-reference-types.md#nullable-context), `new Playlist { Title = null }` satisfies `required` but produces warning **CS8625** because `Title` is a non-nullable `string`. Neither `required` nor nullable annotations add a runtime check. The `Label` example uses its `init` accessor to validate the value at runtime.

### Let a constructor assign required properties

To let a constructor satisfy the required-member check, mark it with <xref:System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute>. Add `using System.Diagnostics.CodeAnalysis;` to use the short attribute name, `[SetsRequiredMembers]`, as in the following example:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredConstructorDeclaration":::

Callers can choose the constructor or an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredConstructorUsage":::

The attribute is a promise that the constructor initializes **all** required members, including inherited ones. The compiler doesn't inspect the constructor body, so make sure a constructor in a derived type also assigns any required members that it adds. Nullable analysis can still warn about a non-nullable member left uninitialized.

If a constructor calls another constructor marked with `[SetsRequiredMembers]` through `this(...)` or `base(...)`, mark the calling constructor with `[SetsRequiredMembers]` too. See the [`required` reference](../../language-reference/keywords/required.md) for the full rules.

Properties are members of a type. Apply modifiers such as [`static`](../../language-reference/keywords/static.md), [`virtual`](../../language-reference/keywords/virtual.md), [`abstract`](../../language-reference/keywords/abstract.md), and [`override`](../../language-reference/keywords/override.md) to the property declaration, or declare a property in an [interface](../../language-reference/keywords/interface.md#interface-properties). For properties split between a declaration and an implementation, see [Partial properties](../../language-reference/keywords/partial-member.md). A class property can't combine `static` with `virtual`, `abstract`, or `override`.

## Next steps

Use get-only properties for constructor-supplied values, `init` for caller initialization, and `private set` for class-controlled updates. Add `required` when callers must supply an initial value.

- [Fields and constants](fields-constants.md) explains the storage that your type manages.
- [Object and collection initializers](../../programming-guide/classes-and-structs/object-and-collection-initializers.md) covers more ways to supply initial values.
- [The `get` reference](../../language-reference/keywords/get.md) covers cached values and constructor-based creation.
- [The `set` reference](../../language-reference/keywords/set.md) covers accessor accessibility in inheritance.
- [Records](../types/records.md) introduces data-focused types with compiler-generated members.
