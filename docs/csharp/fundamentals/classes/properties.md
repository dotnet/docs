---
title: Declare and initialize properties
description: Learn how to use properties to implement a C# type that holds data. Learn to choose how each property stores its value and how callers initialize and change it.
ms.date: 12/18/2026
ms.topic: concept-article
ai-usage: ai-assisted
---

# Declare and initialize properties

When you design a type that holds data, expose that data through *properties*. A property is a member that callers read like a field. Its *accessors* let your type control whether callers can assign a value and how the property stores or calculates that value. Unlike a public field, a property gives the type a place to control access and assignment. Because callers use the same syntax however you implement a property, you can change the implementation later without changing the code that uses it.

> [!NOTE]
> This article is part of the **Fundamentals** section for developers who already know at least one programming language and are learning C#. If you're new to programming, start with the [Get started](../../tour-of-csharp/tutorials/index.md) tutorials first.

For each property, choose how much of the implementation to write yourself:

- An *auto-implemented property* lets the compiler define the storage and the accessors.
- A *field-backed property* lets the compiler define the storage while you write the accessor logic you need, such as validation.
- A full implementation lets you write each accessor yourself, for example to calculate a value from other data.

After you choose how a property gets its value, decide who can change it:

- Its accessibility, and whether one accessor is more restrictive than the other.
- Whether callers can change the value at any time, set it only while they create an object, or only read it.
- Whether callers must supply a value when they create an object.

Start with an auto-implemented property and the modifiers you need. Move to a field-backed property or a full implementation when the compiler-defined behavior doesn't meet your requirements.

Properties are members of a type, so everything you learned in [Class members and instances](index.md) applies to them.

## Declare an auto-implemented property

Choose an auto-implemented property when you only need to store and retrieve a value. The `AudioClip` class exposes its `Title` and `DurationSeconds` values with auto-implemented properties:

:::code language="csharp" source="snippets/properties/Program.cs" id="AutoDeclaration":::

The [`get`](../../language-reference/keywords/get.md) accessor returns the value when you read the property. The [`set`](../../language-reference/keywords/set.md) accessor receives a new value when you assign to the property.

An auto-implemented property declares accessors with semicolons instead of bodies. The compiler supplies the accessors and a private *backing field*, a field that stores the property's value.

Use the property name to read or assign its value, just as you would with a field:

:::code language="csharp" source="snippets/properties/Program.cs" id="AutoUsage":::

A *property initializer* supplies an initial value in the declaration, as `= "Untitled"` does for `Title`. Without an initializer, the backing field starts with its type's [default value](../../language-reference/builtin-types/default-values.md). For example, `DurationSeconds` starts at `0`.

An *object initializer* supplies member values when you create an object, as the braces after `new AudioClip` do. Those assignments run after the constructor and call the property's `set` accessor. See [Object and collection initializers](../../programming-guide/classes-and-structs/object-and-collection-initializers.md) for more examples.

The final assignment in the preceding example changes an existing object. A property with an accessible `set` accessor permits both initialization and subsequent *mutation*: a change to an object's state.

To add to a property's current value, use `+=`:

:::code language="csharp" source="snippets/properties/Program.cs" id="CompoundUsage":::

For this integer property, `+=` reads the current value, adds `3`, and writes the result back.

## Add logic with a field-backed property

When you want to check a value before you store it, keep the compiler-defined storage and give the `set` accessor a body:

:::code language="csharp" source="snippets/properties/Program.cs" id="FieldDeclaration":::

A field-backed property uses the [`field`](../../language-reference/keywords/field.md) keyword to access its compiler-generated backing field. This syntax is available in C# 14 and later. The compiler implements `get;`, and the custom `set` accessor checks the supplied value before it updates `field`.

> [!NOTE]
> If a field named `field` conflicts with the keyword, see the [`field` keyword reference](../../language-reference/keywords/field.md) for the naming guidance.

Inside an accessor, the [`value`](../../language-reference/keywords/value.md) keyword names the value the caller supplied. In this example, a value outside the range 0 through 100 causes an <xref:System.ArgumentOutOfRangeException>. Because the checks precede the assignment to `field`, a rejected assignment leaves the stored value unchanged:

:::code language="csharp" source="snippets/properties/Program.cs" id="FieldUsage":::

The `} = 50;` at the end of the property declaration is a *property initializer*. It writes the backing field directly, without calling the `set` accessor. Choose an initial value that meets the same rules as later assignments.

For a field-backed property, implement only the accessors that need custom behavior; semicolon accessors use the compiler-defined behavior. You can also declare a separate private backing field when your implementation needs one. Callers use the same property syntax regardless of how you store or calculate the value.

## Write a full implementation

When a value depends on other members, write the accessor logic yourself. For example, calculate the value when callers read the property:

:::code language="csharp" source="snippets/properties/Program.cs" id="ComputedDeclaration":::

A *computed property* calculates its value when you read it. `Area` has no backing field. Its *expression body*, the `=>` followed by an expression, is shorthand for `get { return Width * Height; }`. See [Expression body definitions](../../language-reference/operators/lambda-operator.md#expression-body-definition).

The explicit private-field and getter/setter pattern is common in Java and older C#. Modern C# properties usually make it unnecessary for a plain stored value.

Each read uses the current width and height:

:::code language="csharp" source="snippets/properties/Program.cs" id="ComputedUsage":::

`Area` is read-only to callers: it has a `get` accessor and no `set` accessor, so callers can't assign to it. Assign to `Width` or `Height` to change the result. The computed property then returns a different value.

## Restrict accessor access

If callers should read a property while your class controls later updates, give the `set` accessor a more restrictive access level:

:::code language="csharp" source="snippets/properties/Program.cs" id="PrivateSetDeclaration":::

The `public` property makes `get` accessible to callers. The `private set` accessor allows assignments only inside `Counter`, so the `Increment` method can update `Count` after construction:

:::code language="csharp" source="snippets/properties/Program.cs" id="PrivateSetUsage":::

By default, an accessor has the accessibility of its property. When a property has both `get` and `set`, you can restrict one accessor. That accessor must be more restrictive than the property. For example, a `public` property can have `private set`, but a `private` property can't have `public set`. See [Class accessibility](access-modifiers.md) for access levels and the [`set` reference](../../language-reference/keywords/set.md#accessor-accessibility) for inheritance and interface rules.

## Choose when callers can assign a value

If callers should supply a value during initialization but not change it later, use `init` instead of `set`:

:::code language="csharp" source="snippets/properties/Program.cs" id="InitDeclaration":::

An [`init`](../../language-reference/keywords/init.md) accessor permits assignment during object initialization, including an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="InitUsage":::

After initialization, `export.Format = "pdf";` is a compile-time error. An `init` accessor is different from a get-only property: it allows the caller to assign a value during initialization, while a get-only property has no caller-accessible assignment accessor.

An `init` accessor permits an initial assignment, but doesn't require one. The final line creates options without an object initializer, so `Format` keeps its property initializer value, `"png"`.

If no caller assignment should be permitted, declare an auto-implemented property with only `get` and assign it in a constructor:

:::code language="csharp" source="snippets/properties/Program.cs" id="GetOnlyDeclaration":::

The caller supplies the constructor argument and then reads the property:

:::code language="csharp" source="snippets/properties/Program.cs" id="GetOnlyUsage":::

Unlike the computed `Area` property, `Code` stores a value. A get-only auto-implemented property permits assignments in its declaration or the containing type's instance constructors, but not in other methods or object initializers. See [Constructors](../../programming-guide/classes-and-structs/constructors.md).

## Require an initial assignment

When every object needs a value that only the caller knows, such as a title, add [`required`](../../language-reference/keywords/required.md) to the property declaration:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredDeclaration":::

The `required` modifier makes initialization a compile-time requirement. Callers satisfy it with an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredUsage":::

Code that creates the object must assign each required property. If a caller leaves `Title` out, the compiler reports **CS9035**, meaning the required member must be set in the object initializer or constructor:

:::code language="csharp" source="snippets/properties/expected-errors/MissingRequired.cs" id="MissingRequired":::

To let callers supply required values through a constructor instead, mark that constructor with <xref:System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute>. Add `using System.Diagnostics.CodeAnalysis;` to use the short attribute name, `[SetsRequiredMembers]`:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredConstructorDeclaration":::

Callers can choose the constructor or an object initializer:

:::code language="csharp" source="snippets/properties/Program.cs" id="RequiredConstructorUsage":::

The attribute tells the compiler to treat the constructor as initializing every required member, but the compiler doesn't check the constructor body. See the [`required` reference](../../language-reference/keywords/required.md) for inheritance and constructor-chaining rules.

The `required` modifier checks that an assignment exists, not what value it contains: `new Playlist { Title = "" }` satisfies the requirement with an empty string. A required nullable property such as `string?` still needs an assignment, but that assignment can be `null`. Neither `required` nor nullable annotations add a runtime check. To validate a value, write an `init` accessor that checks it:

:::code language="csharp" source="snippets/properties/Program.cs" id="ValidatedInitDeclaration":::

The object initializer calls the `init` accessor, which trims the accepted text:

:::code language="csharp" source="snippets/properties/Program.cs" id="ValidatedInitUsage":::

See [Nullable reference types](../null-safety/nullable-reference-types.md) and the [`required` reference](../../language-reference/keywords/required.md) for more details.

## Which one should I use?

Start with an auto-implemented property and choose its caller contract:

- Use `get; set;` for a stored value that callers can change.
- Use `get; init;` when callers provide the value only during initialization, or use `get` only with a constructor when only the type should assign it.
- Use `private set` when callers can read the value but only the class can update it.
- Add `required` when callers must supply an initial value.
- Use a field-backed property to validate or customize access while keeping compiler-managed storage. Write a full implementation for a calculated value.

## Next steps

- [Fields and constants](fields-constants.md) explains the storage that your type manages.
- [Object and collection initializers](../../programming-guide/classes-and-structs/object-and-collection-initializers.md) covers more ways to supply initial values.
- [The `get` reference](../../language-reference/keywords/get.md) covers cached values and constructor-based creation.
- [The `set` reference](../../language-reference/keywords/set.md) covers accessor accessibility in inheritance.
- [Records](../types/records.md) introduces data-focused types with compiler-generated members.
- [Properties in the C# specification](~/_csharpstandard/standard/classes.md#157-properties) documents the complete property rules.
- [Expression body definitions](../../language-reference/operators/lambda-operator.md#expression-body-definition) describes expression-bodied members.
