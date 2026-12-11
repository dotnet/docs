---
title: "Recommended XML documentation tags"
description: This article provides the syntax and definitions for recommended tags on types, and their members for XML documentation.
ms.date: 12/09/2026
ai-usage: ai-assisted
f1_keywords:
  - "<summary>"
  - "summary"
  - "remarks"
  - "<remarks>"
  - "returns"
  - "<returns>"
  - "param"
  - "<param>"
  - "paramref"
  - "<paramref>"
  - "<value>"
  - "exception"
  - "<exception>"
  - "typeparam"
  - "typeparamref"
  - "inheritdoc"
  - "<inheritdoc>"
  - "include"
  - "<include>"
  - "c"
  - "<c>"
  - "code"
  - "<code>"
  - "<example>"
  - "example"
  - "list"
  - "<list>"
  - "<para>"
  - "para"
  - "<see>"
  - "see"
  - "<seealso>"
  - "seealso"
helpviewer_keywords:
  - "XML [C#], tags"
  - "XML documentation [C#], tags"
  - "C# language, XML documentation features"
  - "<summary> C# XML tag"
  - "summary C# XML tag"
  - "remarks C# XML tag"
  - "<remarks> C# XML tag"
  - "<returns> C# XML tag"
  - "returns C# XML tag"
  - "<param> C# XML tag"
  - "param C# XML tag"
  - "<paramref> C# XML tag"
  - "paramref C# XML tag"
  - "<value> C# XML tag"
  - "value C# XML tag"
  - "cref [C#]"
  - "<exception> C# XML tag"
  - "exception C# XML tag"
  - "<typeparam> C# XML tag"
  - "typeparam C# XML tag"
  - "typeparamref C# XML tag"
  - "<typeparamref> C# XML tag"
  - "<inheritdoc> C# XML tag"
  - "inheritdoc C# XML tag"
  - "<include> C# XML tag"
  - "include C# XML tag"
  - "text, marking as code [C#]"
  - "code, marking text as [C#]"
  - "c C# XML tag"
  - "<c> C# XML tag"
  - "code XML tag"
  - "<code> C# XML tag"
  - "<example> C# XML tag"
  - "example C# XML tag"
  - "list C# XML tag"
  - "listheader C# XML tag"
  - "<listheader> C# XML tag"
  - "item C# XML tag"
  - "<item> C# XML tag"
  - "<list> C# XML tag"
  - "<para> C# XML tag"
  - "para C# XML tag"
  - "cref [C#], <see> tag"
  - "langword [C#], <see> tag"
  - "<see> C# XML tag"
  - "cross-references [C#]"
  - "see C# XML tag"
  - "cref"
  - "cref [C#], see also"
  - "seealso C# XML tag"
  - "cref [C#]"
  - "cross-references [C#], tags"
  - "<seealso> C# XML tag"
  - "safety"
  - "<safety>"
  - "safety C# XML tag"
  - "<safety> C# XML tag"
---
# Recommended XML tags for C# documentation comments

C# documentation comments use XML elements to define the structure of the output documentation. One consequence of this feature is that you can add any valid XML in your documentation comments. The C# compiler copies these elements into the output XML file. While you can use any valid XML in your comments (including any valid HTML element), documenting code is recommended for many reasons.

[!INCLUDE[csharp-version-note](../includes/initial-version.md)]

What follows are some recommendations, general use case scenarios, and things that you should know when using XML documentation tags in your C# code. While you can put any tags into your documentation comments, this article describes the recommended tags for the most common language constructs. Adhere to these recommendations:

- For the sake of consistency, document all publicly visible types and their public members.
- You can also document private members by using XML comments. However, this approach exposes the inner (potentially confidential) workings of your library.
- At a bare minimum, types and their members should have a `<summary>` tag.
- Write documentation text using complete sentences that end with full stops.
- Partial classes are fully supported, and documentation information is concatenated into a single entry for each type. If both declarations of a partial member have documentation comments, the comments on the implementing declaration are written to the output XML.

XML documentation starts with `///`. When you create a new project, the templates put some starter `///` lines in for you. The processing of these comments has some restrictions:

- The documentation must be well-formed XML. If the XML isn't well formed, the compiler generates a warning. The documentation file contains a comment that says that an error was encountered.
- Some of the recommended tags have special meanings:
  - The `<param>` tag describes parameters. If you use this tag, the compiler verifies that the parameter exists and that all parameters are described in the documentation. If the verification fails, the compiler issues a warning.
  - Attach the `cref` attribute to any tag to reference a code element. The compiler verifies that this code element exists. If the verification fails, the compiler issues a warning. The compiler respects any `using` directives when it looks for a type described in the `cref` attribute.
  - IntelliSense inside Visual Studio uses the `<summary>` tag to display additional information about a type or member.
    > [!NOTE]
    > The XML file doesn't provide full information about the type and members (for example, it doesn't contain any type information). To get full information about a type or member, use the documentation file together with reflection on the actual type or member.
- Developers are free to create their own set of tags. The compiler copies these tags to the output file.

Some of the recommended tags can be used on any language element. Others have more specialized usage. Finally, some of the tags are used to format text in your documentation. This article describes the recommended tags organized by their use.

The compiler verifies the syntax of the elements followed by a single \* in the following list. Visual Studio provides IntelliSense for the tags verified by the compiler and all tags followed by \*\* in the following list. In addition to the tags listed here, the compiler and Visual Studio validate the `<b>`, `<i>`, `<u>`, `<br/>`, and `<a>` tags. The compiler also validates `<tt>`, which is deprecated HTML.

> [!NOTE]
> HTML tags like `<br/>` are useful for formatting within documentation comments. The `<br/>` tag creates line breaks, while other HTML tags provide text formatting. These tags work in IntelliSense tooltips and generated documentation.

- [General Tags](#general-tags) used for multiple elements - These tags are the minimum set for any API.
  - [`<summary>`](#summary): The value of this element is displayed in IntelliSense in Visual Studio.
  - [`<remarks>`](#remarks) \*\*
  - [`<completionlist>`](#completionlist): Not part of the minimum set. An IntelliSense hint that lists the static fields and properties editors offer for a type.
- [Tags used for members](#document-members) - These tags are used when documenting methods and properties.
  - [`<returns>`](#returns): The value of this element is displayed in IntelliSense in Visual Studio.
  - [`<param>`](#param) \*: The value of this element is displayed in IntelliSense in Visual Studio.
  - [`<paramref>`](#paramref)
  - [`<exception>`](#exception) \*
  - [`<value>`](#value): The value of this element is displayed in IntelliSense in Visual Studio.
- [Format documentation output](#format-documentation-output) - These tags provide formatting directions for tools that generate documentation.
  - [`<para>`](#para)
  - [`<list>`](#list)
  - [`<c>`](#c)
  - [`<code>`](#code)
  - [`<example>`](#example) \*\*
  - [`<b>`](#b)
  - [`<i>`](#i)
  - [`<u>`](#u)
  - [`<br/>`](#br)
  - [`<a>`](#a)
- [Reuse documentation text](#reuse-documentation-text) - These tags provide tools that make it easier to reuse XML comments.
  - [`<inheritdoc>`](#inheritdoc) \*\*
  - [`<include>`](#include) \*
- [Generate links and references](#generate-links-and-references) - These tags generate links to other documentation.
  - [`<see>`](#see) \*
  - [`<seealso>`](#seealso) \*
  - [`cref`](#cref-attribute)
  - [`href`](#href-attribute)
- [Tags for generic types and methods](#generic-types-and-methods) - Use these tags only on generic types and methods.
  - [`<typeparam>`](#typeparam) \*: IntelliSense in Visual Studio shows the value of this element.
  - [`<typeparamref>`](#typeparamref)

> [!NOTE]
> You can't apply documentation comments to a namespace.

If you want angle brackets to appear in the text of a documentation comment, use the HTML encoding of `<` and `>`, which is `&lt;` and `&gt;` respectively. The following example shows this encoding.

```csharp
/// <summary>
/// This property always returns a value &lt; 1.
/// </summary>
```

## General tags

### `<summary>`

```xml
<summary>description</summary>
```

Use the `<summary>` tag to describe a type or a type member. Use [`<remarks>`](#remarks) to add supplemental information to a type description. Use the [cref attribute](#cref-attribute) to enable documentation tools such as [DocFX](https://dotnet.github.io/docfx/) and [Sandcastle](https://github.com/EWSoftware/SHFB) to create internal hyperlinks to documentation pages for code elements. The text for the `<summary>` tag appears in IntelliSense and in the Object Browser window.

### `<remarks>`

```xml
<remarks>
description
</remarks>
```

Use the `<remarks>` tag to add information about a type or a type member, supplementing the information specified with [`<summary>`](#summary). This information appears in the Object Browser window. This tag can include more lengthy explanations. You might find that using `CDATA` sections for markdown make writing it more convenient. Tools such as [docfx](https://dotnet.github.io/docfx/) process the markdown text in `CDATA` sections.

### `<completionlist>`

```xml
<completionlist cref="KnownColors"/>
```

The `<completionlist>` tag is an IntelliSense hint, not documentation that gets rendered, so it isn't part of the minimum set of tags for an API. Put it in the documentation comment of a type, and Roslyn-based editors such as Visual Studio offer the static fields and properties of the type named by `cref` wherever a value of the documented type is expected, the same way they offer the members of an enum:

```csharp
/// <summary>Represents a color value.</summary>
/// <completionlist cref="KnownColors"/>
public readonly struct Color
{
    // ...
}

public static class KnownColors
{
    public static Color Black => new(0, 0, 0);
    public static Color White => new(255, 255, 255);
}
```

The compiler doesn't act on the tag beyond resolving the `cref`. If the `cref` can't be resolved and the project generates a documentation file, the compiler reports warning CS1574. The tag has no effect on members other than types, on special types such as `string` or `int`, or when the XML documentation file of the assembly that defines the type isn't available to the editor. Only the static fields and properties of the referenced type are offered; methods aren't.

## Document members

### `<returns>`

```xml
<returns>description</returns>
```

Use the `<returns>` tag in the comment for a method declaration to describe the return value.

### `<param>`

```xml
<param name="name">description</param>
```

- `name`: The name of a method parameter. Enclose the name in quotation marks ("). The names for parameters must match the API signature. If one or more parameters aren't covered, the compiler issues a warning. The compiler also issues a warning if the value of `name` doesn't match a formal parameter in the method declaration.

Use the `<param>` tag in the comment for a method declaration to describe one of the parameters for the method. To document multiple parameters, use multiple `<param>` tags. The text for the `<param>` tag appears in IntelliSense, the Object Browser, and the Code Comment Web Report.

### `<paramref>`

```xml
<paramref name="name"/>
```

- `name`: The name of the parameter to refer to. Enclose the name in quotation marks (").

The `<paramref>` tag provides a way to indicate that a word in the code comments, such as in a `<summary>` or `<remarks>` block, refers to a parameter. You can process the XML file to format this word in a distinct way, such as by using a bold or italic font.

### `<exception>`

```xml
<exception cref="member">description</exception>
```

- cref = "`member`": A reference to an exception that's available from the current compilation environment. The compiler checks that the given exception exists and translates `member` to the canonical element name in the output XML. `member` must appear within quotation marks (").

The `<exception>` tag lets you specify which exceptions a member can throw. Apply this tag to definitions for methods, properties, events, and indexers.

### `<value>`

```xml
<value>property-description</value>
```

The `<value>` tag lets you describe the value that a property represents. When you add a property by using the code wizard in the Visual Studio .NET development environment, it adds a [`<summary>`](#summary) tag for the new property. You manually add a `<value>` tag to describe the value that the property represents.

### `<safety>`

```xml
<safety>description</safety>
```

Use the `<safety>` tag to document the contract that a caller of a *requires-unsafe* member must satisfy under the [updated memory safety model](../unsafe-code.md#the-updated-memory-safety-model-preview), a preview feature in C# 15 and .NET 11. When the updated rules are enabled, marking a member `unsafe` pushes the obligation to audit safety onto the caller, and the `<safety>` block states the conditions the caller must guarantee. The updated rules can be enabled in preview with the `updated-memory-safety-rules` compiler feature; see [Enable the updated memory safety rules](../compiler-options/language.md#enable-the-updated-memory-safety-rules). You can also place a `<safety>` block on an `unsafe` field to record the invariant that the enclosing type maintains.

The C# compiler doesn't recognize or process the `<safety>` tag. Like any custom tag, the compiler copies it verbatim to the output XML file. A memory safety analyzer might flag a requires-unsafe member that's missing a `<safety>` block, but the compiler itself doesn't enforce its presence or contents. For more information, see [Safety documentation](../unsafe-code.md#safety-documentation).

## Format documentation output

### `<para>`

```xml
<remarks>
    <para>
        This is an introductory paragraph.
    </para>
    <para>
        This paragraph contains more details.
    </para>
</remarks>
```

Use the `<para>` tag inside a tag, such as [`<summary>`](#summary), [`<remarks>`](#remarks), or [`<returns>`](#returns), to add structure to the text. The `<para>` tag creates a double spaced paragraph. Use the `<br/>` tag if you want a single spaced paragraph.

Here's an example showing the difference between `<para>` and `<br/>`:

:::code language="csharp" source="./snippets/xmldoc/HrefAndBrExamples.cs" id="FormattingExample":::

### `<list>`

```xml
<list type="bullet|number|table">
    <listheader>
        <term>term</term>
        <description>description</description>
    </listheader>
    <item>
        <term>Assembly</term>
        <description>The library or executable built from a compilation.</description>
    </item>
    <item>
        <term>Namespace</term>
        <description>A logical grouping of related types such as classes and interfaces.</description>
    </item>
    <item>
        <term>Class</term>
        <description>A blueprint used to create objects, containing properties and methods.</description>
    </item>
</list>
```

Use the `<listheader>` block to define the heading row of either a table or definition list.

When defining a table:

* Supply an entry for `term` in the heading.
* Specify each item in the list with an `<item>` block. For each `item`, supply an entry for `description`.

When creating a definition list:

* Supply an entry for `term` in the heading.
* Specify each item in the list with an `<item>` block. Each `item` must contain both a `term` and `description`.

A list or table can have as many `<item>` blocks as needed.

### `<c>`

```xml
<c>text</c>
```

Use the `<c>` tag to mark text within a description as code. Use [`<code>`](#code) to indicate multiple lines as code.

### `<code>`

```xml
<code>
    var index = 5;
    index++;
</code>
```

Use the `<code>` tag to indicate multiple lines of code. Use [`<c>`](#c) to mark single-line text within a description as code.

### `<example>`

```xml
<example>
This shows how to increment an integer.
<code>
    var index = 5;
    index++;
</code>
</example>
```

Use the `<example>` tag to provide an example of how to use a method or other library member. An example commonly involves using the [`<code>`](#code) tag.

### `<b>`

```xml
<b>text</b>
```

Use the `<b>` tag to make text bold within documentation comments. The compiler and Visual Studio validate this HTML formatting tag. The formatted text appears in IntelliSense and generated documentation.

### `<i>`

```xml
<i>text</i>
```

Use the `<i>` tag to make text italic within documentation comments. The compiler and Visual Studio validate this HTML formatting tag. The formatted text appears in IntelliSense and generated documentation.

### `<u>`

```xml
<u>text</u>
```

Use the `<u>` tag to underline text within documentation comments. The compiler and Visual Studio validate this HTML formatting tag. The formatted text appears in IntelliSense and generated documentation.

### `<br/>`

```xml
Line one<br/>Line two
```

Use the `<br/>` tag to insert a line break within documentation comments. Use this tag when you want a single spaced paragraph, as opposed to the `<para>` tag which creates double spaced paragraphs.

### `<a>`

```xml
<a href="https://example.com">Link text</a>
```

Use the `<a>` tag to create hyperlinks within documentation comments. The `href` attribute specifies the URL to link to. The compiler and Visual Studio validate this HTML formatting tag.

> [!NOTE]
> The compiler also validates the `<tt>` tag, which is deprecated HTML. Use the [`<c>`](#c) tag instead for inline code formatting.

## Reuse documentation text

### `<inheritdoc>`

```xml
<inheritdoc [cref=""] [path=""]/>
```

Inherit XML comments from base classes, interfaces, and similar methods. By using `inheritdoc`, you eliminate unwanted copying and pasting of duplicate XML comments and automatically keep XML comments synchronized. When you add the `<inheritdoc>` tag to a type, all members inherit the comments as well.

- `cref`:  Specify the member to inherit documentation from. The inherited tags don't override already defined tags on the current member.
- `path`: The XPath expression query that results in a node set to show. Use this attribute to filter the tags to include or exclude from the inherited documentation.

> [!NOTE]
> Visual Studio automatically inherits XML documentation for undocumented members that override or implement documented members. This feature displays inherited documentation in IntelliSense and Quick Info without requiring the `<inheritdoc>` tag. However, this automatic inheritance only applies within the Visual Studio IDE and doesn't affect the XML documentation file generated by the compiler.
>
> For public APIs in libraries that you distribute, explicitly use the `<inheritdoc>` tag or provide complete documentation to ensure the generated XML documentation file includes all necessary information for consumers of your library.

Add your XML comments in base classes or interfaces and let inheritdoc copy the comments to implementing classes. Add your XML comments to your synchronous methods and let inheritdoc copy the comments to your asynchronous versions of the same methods. To copy the comments from a specific member, use the `cref` attribute to specify the member.

### `<include>`

```xml
<include file='filename' path='tagpath' />
<include file='filename' path='tagpath[@attribName]' />
<include file='filename' path='tagpath[@attribName="attribValue"]' />
<include file='filename' path='tagpath[@attribName1="attribValue1"][@attribName2="attribValue2"][@attribName3]' />
```

Recommendation:

```xml
<include file='filename' path='tagpath[@name="id"]' />
```

- `filename`: The name of the XML file containing the documentation. Qualify the file name with a path relative to the source code file. Enclose `filename` in single quotation marks (' ').
- `path`: The path of the tags in `filename` that leads to the XML comment to use. The path can include one or multiple attributes like `name`, but they're not required. The attributes can have values like `id`, but values aren't required either. Enclose the path, including possible attributes, in single quotation marks (' ').
- `attribName`, `attribName1`: The names of optional attributes.
- `attribValue`, `attribValue1`: The optional values of the attributes. If you don't specify a value, any value is accepted when searching for the comment in `filename`. Enclose the attribute value in quotation marks (").

By using the `<include>` tag, you can refer to comments in another file that describe the types and members in your source code. Including an external file is an alternative to placing documentation comments directly in your source code file. By putting the documentation in a separate file, you can apply source control to the documentation separately from the source code. One person can check out the source code file and someone else can check out the documentation file. The `<include>` tag uses the XML XPath syntax. Refer to XPath documentation for ways to customize your `<include>` use.

For example, the following source code uses the `<include>` tag to include remarks. The file path is relative to the source.

:::code language="csharp" source="./snippets/xmldoc/MyClass.cs":::

The XML source for the include file is shown in the following sample. It's structured the same as the XML file generated by the C# compiler. The XML file can contain text for multiple methods or types, as long as an XPath expression can identify them.

:::code language="xml" source="./snippets/xmldoc/MyAssembly.xml":::

The XML output for this method is shown in the following example:

```xml
<member name="M:MyNamespace.MyType.MyMethod(System.Int32)">
    <summary>This is the summary of MyMethod. It comes from the included file.</summary>
    <returns>This is the returns text of MyMethod. It comes from triple slash comments.</returns>
    <remarks>This is the remarks text of MyMethod. It comes from triple slash comments.</remarks>
    <param name="p">This is the description of the parameter p of MyMethod. It comes from the included file.</param>
</member>
```

> [!TIP]
> The .NET Runtime team uses the `<include>` tag extensively in its documentation. You can see many examples by [searching the `dotnet/runtime` repository](https://github.com/search?q=repo%3Adotnet%2Fruntime+language%3Acsharp+%3Cinclude+file+&type=code).

## Generate links and references

### `<see>`

```xml
<see cref="member"/>
<!-- or -->
<see cref="member">Link text</see>
<!-- or -->
<see href="link">Link Text</see>
<!-- or -->
<see langword="keyword"/>
```

- `cref="member"`: A reference to a member or field that you can call from the current compilation environment. The compiler checks that the given code element exists and passes `member` to the element name in the output XML. Place *member* within quotation marks ("). You can provide different link text for a `cref`, by using a separate closing tag.
- `href="link"`: A clickable link to a given URL. For example, `<see href="https://github.com">GitHub</see>` produces a clickable link with text :::no-loc text="GitHub"::: that links to `https://github.com`. Use `href` instead of `cref` when linking to external web pages, as `cref` is designed for code references and doesn't create clickable links for external URLs.
- `langword="keyword"`: A language keyword, such as `true` or one of the other valid [keywords](../keywords/index.md).

The `<see>` tag lets you specify a link from within text. Use [`<seealso>`](#seealso) to indicate that text should be placed in a See Also section. Use the [cref attribute](#cref-attribute) to create internal hyperlinks to documentation pages for code elements. Include the type parameters to specify a reference to a generic type or method, such as `cref="IDictionary{T, U}"`. Also, ``href`` is a valid attribute that functions as a hyperlink.

Here's an example showing the difference between `cref` and `href` when referencing external URLs:

:::code language="csharp" source="./snippets/xmldoc/HrefAndBrExamples.cs" id="UrlLinkingExample":::

### `<seealso>`

```xml
<seealso cref="member"/>
<!-- or -->
<seealso href="link">Link Text</seealso>
```

- `cref="member"`: A reference to a member or field that you can call from the current compilation environment. The compiler checks that the given code element exists and passes `member` to the element name in the output XML. `member` must appear within quotation marks (").
- `href="link"`: A clickable link to a given URL. For example, `<seealso href="https://github.com">GitHub</seealso>` produces a clickable link with text :::no-loc text="GitHub"::: that links to `https://github.com`.

The `<seealso>` tag lets you specify the text that you might want to appear in a **See Also** section. Use [`<see>`](#see) to specify a link from within text. You can't nest the `seealso` tag inside the `summary` tag.

### cref attribute

The `cref` attribute in an XML documentation tag means "code reference." It specifies that the inner text of the tag is a code element, such as a type, method, or property. Documentation tools like [DocFX](https://dotnet.github.io/docfx/) and [Sandcastle](https://github.com/EWSoftware/SHFB) use the `cref` attributes to automatically generate hyperlinks to the page where the type or member is documented.

### href attribute

The `href` attribute means a reference to a web page. You can use it to directly reference online documentation about your API or library. When you need to link to external URLs in your documentation comments, use `href` instead of `cref` to ensure the links are clickable in IntelliSense tooltips and generated documentation.

## Generic types and methods

### `<typeparam>`

```xml
<typeparam name="TResult">The type returned from this method</typeparam>
```

- `TResult`: The name of the type parameter. Enclose the name in quotation marks (").

Use the `<typeparam>` tag in the comment for a generic type or method declaration to describe a type parameter. Add a tag for each type parameter of the generic type or method. The text for the `<typeparam>` tag appears in IntelliSense.

### `<typeparamref>`

```xml
<typeparamref name="TKey"/>
```

- `TKey`: The name of the type parameter. Enclose the name in quotation marks (").

Use this tag to enable consumers of the documentation file to format the word in some distinct way, such as in italics.

### User-defined tags

All the tags outlined in this article represent tags recognized by the C# compiler. However, you can define your own tags.
Tools like [Sandcastle](https://ewsoftware.github.io/XMLCommentsGuide/html/81bf7ad3-45dc-452f-90d5-87ce2494a182.htm) bring support for extra tags like [`<event>`](https://ewsoftware.github.io/XMLCommentsGuide/html/81bf7ad3-45dc-452f-90d5-87ce2494a182.htm) and [`<note>`](https://ewsoftware.github.io/XMLCommentsGuide/html/4302a60f-e4f4-4b8d-a451-5f453c4ebd46.htm),
and even support [documenting namespaces](https://ewsoftware.github.io/XMLCommentsGuide/html/BD91FAD4-188D-4697-A654-7C07FD47EF31.htm).
You can also use custom or in-house documentation generation tools with the standard tags, and support multiple output formats from HTML to PDF.
