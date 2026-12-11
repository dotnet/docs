---
description: "Learn more about: Reading an XML Document into the DOM"
title: "Reading an XML Document into the DOM"
ms.date: "12/10/2026"
ai-usage: ai-assisted
dev_langs:
  - "csharp"
  - "vb"
ms.assetid: a4fb291f-5630-49ba-a49a-5b66c3b71e49
---
# Reading an XML Document into the DOM

XML information is read into memory from different formats. It can be read from a string, stream, URL, text reader, or a class derived from the <xref:System.Xml.XmlReader>.

 The <xref:System.Xml.XmlDocument.Load*> method brings the document into memory and has overloaded methods available to take data from each of the different formats. There is also a <xref:System.Xml.XmlDocument.LoadXml*> method that reads XML from a string.

> [!IMPORTANT]
> When the XML is from an untrusted source, set <xref:System.Xml.XmlDocument.XmlResolver?displayProperty=nameWithType> to `null` before calling the <xref:System.Xml.XmlDocument.Load*> overloads that don't take an <xref:System.Xml.XmlReader>. For <xref:System.Xml.XmlDocument.Load*> overloads that take a reader, configure the reader's <xref:System.Xml.XmlReaderSettings.XmlResolver?displayProperty=nameWithType> to `null`; use the same reader-based pattern instead of <xref:System.Xml.XmlDocument.LoadXml*>. For more information, see [CA3075: Insecure DTD processing](../../../fundamentals/code-analysis/quality-rules/ca3075.md).

In .NET 7 and later versions, if the reader reads the XML from a string or a stream, you can set <xref:System.Xml.XmlReaderSettings.XmlResolver?displayProperty=nameWithType> to <xref:System.Xml.XmlResolver.ThrowingResolver?displayProperty=nameWithType> instead of `null`. If you pass a file path or URL to <xref:System.Xml.XmlReader.Create*?displayProperty=nameWithType>, use `null` instead. To open that file or URL, the reader calls the <xref:System.Xml.XmlResolver.GetEntity*> or <xref:System.Xml.XmlResolver.GetEntityAsync*> method of the resolver that you set in `XmlReaderSettings.XmlResolver`. `ThrowingResolver` throws an <xref:System.Xml.XmlException> from both methods, so you get that exception even if the XML is safe. With `null`, the reader still opens the file or URL that you pass, but it doesn't load external resources that the XML refers to.

Here's how `ThrowingResolver` and `null` compare:

- With the default <xref:System.Xml.XmlReaderSettings.DtdProcessing?displayProperty=nameWithType> setting, both work the same way. The reader throws an exception if the XML contains a Document Type Definition (DTD).
- If you set `DtdProcessing` to `Parse`, they work differently. With `ThrowingResolver`, the reader throws an exception when it tries to load an external DTD or entity. With `null`, the reader skips external DTDs and entities instead.

The following example loads untrusted XML from a string named `xml`:

```csharp
XmlDocument doc = new XmlDocument();
// On .NET Framework and older versions, set XmlResolver to null instead.
XmlReaderSettings settings = new XmlReaderSettings { XmlResolver = XmlResolver.ThrowingResolver };
using XmlReader reader = XmlReader.Create(new StringReader(xml), settings);
doc.Load(reader);
```

```vb
Dim doc As New XmlDocument()
' On .NET Framework and older versions, set XmlResolver to Nothing instead.
Dim settings As New XmlReaderSettings() With {.XmlResolver = XmlResolver.ThrowingResolver}
Using reader As XmlReader = XmlReader.Create(New StringReader(xml), settings)
    doc.Load(reader)
End Using
```

 Different <xref:System.Xml.XmlDocument.Load*> methods affect which nodes are created when the XML Document Object Model (DOM) is loaded. The following table lists the differences between some of the <xref:System.Xml.XmlDocument.Load*> methods and topics that address them.

|Subject|Topic|
|-------------|-----------|
|Creation of white space nodes|The object used to load the DOM has an affect on the white space and significant white space nodes generated in the DOM. For more information, see [White Space and Significant White Space Handling when Loading the DOM](white-space-and-significant-white-space-handling-when-loading-the-dom.md).|
|Loading XML starting from a specific node or loading the entire XML document|Using the <xref:System.Xml.XmlDocument.Load*?displayProperty=nameWithType> method data can be loaded from a specific node into the DOM. For more information, see [Load Data from a Reader](load-data-from-a-reader.md).|
|Validating the XML as it is loaded|The XML data loaded into the DOM can be validated as it is loaded. This is accomplished using a validating <xref:System.Xml.XmlReader>. For more information about validating XML as it is loaded, see [Validating an XML Document in the DOM](validating-an-xml-document-in-the-dom.md).|

 The following example shows XML being loaded with the <xref:System.Xml.XmlDocument.LoadXml*> method and the data subsequently saved to a text file called `data.xml`.

```vb
Imports System
Imports System.IO
Imports System.Xml

Public Class Sample

    Public Shared Sub Main()
        ' Create the XmlDocument.
        Dim doc As New XmlDocument()
        doc.LoadXml(("<book genre='novel' ISBN='1-861001-57-5'>" & _
                    "<title>Pride And Prejudice</title>" & _
                    "</book>"))
        ' Save the document to a file.
        doc.Save("data.xml")
    End Sub 'Main
End Class 'Sample
```

```csharp
using System;
using System.IO;
using System.Xml;

public class Sample
{
    public static void Main()
    {
        // Create the XmlDocument.
        XmlDocument doc = new XmlDocument();
        doc.LoadXml("<book genre='novel' ISBN='1-861001-57-5'>" +
                    "<title>Pride And Prejudice</title>" +
                    "</book>");

        // Save the document to a file.
        doc.Save("data.xml");
    }
}
```

## See also

- [XML Document Object Model (DOM)](xml-document-object-model-dom.md)
