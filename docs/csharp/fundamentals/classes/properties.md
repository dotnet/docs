---
title: Declare and initialize properties
description: Learn how to implement a C# type that holds data by choosing how each property stores its value and how callers initialize and change it.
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

When you design a type that holds data, you expose that data through *properties*. A property is a member that callers read and assign like a field, while methods called *accessors* let your type control how the value is stored, read, and changed. Because callers use the same syntax however you implement a property, you can change the implementation later without changing the code that uses it.

> [!NOTE]
> This article is part of the **Fundamentals** section for developers who already know at least one programming language and are learning C#. If you're new to programming, start with the [Get started](../../tour-of-csharp/tutorials/index.md) tutorials first.

For each property, you choose how much of the implementation to write yourself:

- An *auto-implemented property* lets the compiler define the storage and the accessors.
- A *field-backed property* lets the compiler define the storage while you write the accessor logic you need, such as validation.
- A full implementation lets you write each accessor yourself, for example to calculate a value from other data.

Independently of that choice, you decide how callers work with the property:

- Its accessibility, and whether one accessor is more restrictive than the other.
- Whether callers can change the value at any time, set it only while they create an object, or only read it.
- Whether callers must supply a value when they create an object.

Start with an auto-implemented property and the modifiers you need. Move to a field-backed property or a full implementation when the compiler-defined behavior doesn't meet your requirements.

Properties are members of a type, so everything you learned in [Class members and instances](index.md) applies to them. For example, a property can belong to each instance or be `static` and shared by the type, and a derived class can override a [virtual property](../object-oriented/polymorphism.md#virtual-members).

## Declare an auto-implemented property

Start with an auto-implemented property when your type needs to store a value and let callers read or change it. The `AudioClip` class exposes its `Title` and `DurationSeconds` values with auto-implemented properties:

:::code language="csharp" source="snippets/properties/Program.cs" id="AutoDeclaration":::

The [`get`](../../language-reference/keywords/get.md) accessor returns the value when you read the property. The [`set`](../../language-reference/keywords/set.md) accessor receives a new value when you assign to the property.

An auto-implemented property declares accessors with semicolons instead of bodies. The compiler supplies the accessors and a private *backing field*, a field that stores the property's value. For the complete property rules, see [Properties in the C# specification](~/_csharpstandard/standard/classes.md#157-properties).

Use the property name to read or assign its value, just as you would with a field:

:::code language="csharp" source="snippets/properties/Program.cs" id="AutoUsage":::

A *property initializer* supplies an initial value in the declaration, as `= "Untitled"` does for `Title`. Without an initializer, the backing field starts with its type's [default value](../../language-reference/builtin-types/default-values.md). For example, `DurationSeconds` starts at `0`.

An *object initializer* supplies member values when you create an object, as the braces after `new AudioClip` do. Those assignments run after the constructor and call the property's `set` or `init` accessor. See [Object and collection initializers](../../programming-guide/classes-and-structs/object-and-collection-initializers.md) for more examples.

The final assignment changes an existing object. A property with an accessible `set` accessor permits both initialization and subsequent *mutation*, a change to an object's state.

To add to a property's current value, use `+=`:

:::code language="csharp" source="snippets/properties/Program.cs" id="CompoundUsage":::

A *compound assignment* combines an operation with assignment. For the integer property in this example, `+=` reads the current value through `get`, adds `3`, and writes the result through `set`. See [Compound assignment](../../language-reference/operators/assignment-operator.md#compound-assignment) for the complete rules.

## Add logic with a field-backed property

When you want to check a value before you store it, keep the compiler-defined storage and give the `set` accessor a body:

:::code language="csharp" source="snippets/properties/Program.cs" id="FieldDeclaration":::

A field-backed property uses the [`field`](../../language-reference/keywords/field.md) keyword to access its compiler-generated backing field. This syntax is available in C# 14 and later. The compiler implements `get;`, and the custom `set` accessor checks the supplied value before it updates `field`.

If your code already declares a field named `field`, use `@field` to refer to that field inside an accessor. To avoid conflicts with the contextual keyword and make upgrades easier, don't name fields `field`, even when you target an earlier C# version.

Inside a `set` or `init` accessor, the [`value`](../../language-reference/keywords/value.md) keyword names the value the caller supplied. In this example, a value outside the range 0 through 100 causes an <xref:System.ArgumentOutOfRangeException>. Because the checks precede the assignment to `field`, a rejected assignment leaves the stored value unchanged:

:::code language="csharp" source="snippets/properties/Program.cs" id="FieldUsage":::

A property initializer such as `= 50` writes the backing field directly, without calling the `set` accessor. Choose an initial value that meets the same rules as later assignments.

For a field-backed property, you can implement `get`, `set`, or `init`, or combine an implemented accessor with a semicolon accessor. You can also declare a separate private backing field when your implementation needs one. Callers use the same property syntax regardless of how you store or calculate the value.

## Calculate a value from other properties

When a value depends only on other members, it doesn't need storage of its own. Write the `get` accessor yourself and calculate the value:

:::code language="csharp" source="snippets/properties/Program.cs" id="ComputedDeclaration":::

A *computed property* is a full implementation that calculates its value when you read it. `Area` has no backing field. Its *expression body*, the `=>` followed by an expression, is shorthand for `get { return Width * Height; }`. See [Expression body definitions](../../language-reference/operators/lambda-operator.md#expression-body-definition).

Each read uses the current width and height:

:::code language="csharp" source="snippets/properties/Program.cs" id="ComputedUsage":::

`Area` is *read-only*: it has a `get` accessor and no `set` or `init` accessor. Assign to `Width` or `Height` to change the result. A read-only computed property can return different values as the object's other state changes.

For expensive or stateful calculations, a design might calculate the value eagerly, calculate it lazily on the first read, or cache a result. Choose an approach based on when the input data changes and when callers need the value. See [Cached property values](../../language-reference/keywords/get.md#cached-property-values) for an example.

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

When every object needs a value that only the caller knows, such as a title, add [`required`](../../language-reference/keywords/required.md) to the property declaration:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredDeclaration":::

The `required` modifier makes initialization a compile-time requirement. Callers satisfy it with an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredUsage":::

Code that creates the object must assign each required property. The following **separate, intentionally invalid example** omits the assignment. It produces compiler error **CS9035** and is excluded from the runnable examples:

:::code language="csharp" source="snippets/properties/expected-errors/MissingRequired.cs" id="MissingRequired":::

To let callers supply required values through a constructor instead, mark that constructor with <xref:System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute>. Add `using System.Diagnostics.CodeAnalysis;` to use the short attribute name, `[SetsRequiredMembers]`:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredConstructorDeclaration":::

Callers can choose the constructor or an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredConstructorUsage":::

The attribute is a promise that the constructor initializes **all** required members, including inherited ones. The compiler doesn't inspect the constructor body, so make sure a constructor in a derived type also assigns any required members that it adds. Nullable analysis can still warn about a non-nullable member left uninitialized. If a constructor calls another constructor marked with `[SetsRequiredMembers]` through `this(...)` or `base(...)`, mark the calling constructor with `[SetsRequiredMembers]` too.

The `required` modifier checks that an assignment exists. It doesn't validate the value: the earlier `new Playlist { Title = "" }` satisfies the requirement with an empty string. A *nullable reference type*, such as `string?`, expresses that a reference can be `null`. See [Nullable reference types](../null-safety/nullable-reference-types.md). A required nullable property still requires an assignment, and that assignment can be `null`:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredNullableDeclaration":::

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredNullable":::

Neither `required` nor nullable annotations add a runtime check. To validate the value at runtime, write an `init` accessor that checks it, as the `Label` example does. See the [`required` reference](../../language-reference/keywords/required.md) for the full rules.

## Next steps

Start with an auto-implemented property, and move to a field-backed property or a full implementation when you need custom logic. Use get-only properties for constructor-supplied values, `init` for caller initialization, and `private set` for class-controlled updates. Add `required` when callers must supply an initial value.

- [Fields and constants](fields-constants.md) explains the storage that your type manages.
- [Object and collection initializers](../../programming-guide/classes-and-structs/object-and-collection-initializers.md) covers more ways to supply initial values.
- [The `get` reference](../../language-reference/keywords/get.md) covers cached values and constructor-based creation.
- [The `set` reference](../../language-reference/keywords/set.md) covers accessor accessibility in inheritance.
- [Records](../types/records.md) introduces data-focused types with compiler-generated members.
