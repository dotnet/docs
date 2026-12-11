---
description: "Learn more about: Resolving External Resources"
title: "Resolving External Resources"
ms.date: "12/10/2026"
ai-usage: ai-assisted
dev_langs:
  - "csharp"
  - "vb"
ms.assetid: ad3fa320-4b8f-4e5c-b549-01157591007a
---
# Resolving External Resources

The **XmlResolver** property of the **XmlDocument** is used by the **XmlDocument** class to locate resources that are not inline in the XML data, such as external document type definitions (DTDs), entities, and schemas. These items can be located on a network or on a local drive, and are identifiable by a Uniform Resource Identifier (URI). This allows the **XmlDocument** to resolve **EntityReference** nodes that are present in the document and validate the document according to the external DTD or schema.  
  
> [!IMPORTANT]
> When the input XML comes from an untrusted source, don't let the **XmlDocument** open external resources:
>
> - Set the **XmlResolver** property to `null`, not to <xref:System.Xml.XmlResolver.ThrowingResolver?displayProperty=nameWithType>. If you set it to `ThrowingResolver`, the **XmlDocument** also uses that resolver to open the file or URL that you pass to <xref:System.Xml.XmlDocument.Load(System.String)>, so that call throws.
> - If you load the document from an <xref:System.Xml.XmlReader>, the **XmlResolver** property of the **XmlDocument** doesn't affect what the reader resolves. Also set <xref:System.Xml.XmlReaderSettings.XmlResolver?displayProperty=nameWithType> to `null` when you create the reader.
>
> For more information, see [CA3075: Insecure DTD processing](../../../fundamentals/code-analysis/quality-rules/ca3075.md).

In .NET 7 and later versions, if the reader reads the XML from a string or a stream, you can set <xref:System.Xml.XmlReaderSettings.XmlResolver?displayProperty=nameWithType> to <xref:System.Xml.XmlResolver.ThrowingResolver?displayProperty=nameWithType> instead of `null`. If you pass a file path or URL to <xref:System.Xml.XmlReader.Create*?displayProperty=nameWithType>, use `null` instead. To open that file or URL, the reader calls the <xref:System.Xml.XmlResolver.GetEntity*> or <xref:System.Xml.XmlResolver.GetEntityAsync*> method of the resolver that you set in `XmlReaderSettings.XmlResolver`. `ThrowingResolver` throws an <xref:System.Xml.XmlException> from both methods, so you get that exception even if the XML is safe. With `null`, the reader still opens the file or URL that you pass, but it doesn't load external resources that the XML refers to.

Here's how `ThrowingResolver` and `null` compare:

- With the default <xref:System.Xml.XmlReaderSettings.DtdProcessing?displayProperty=nameWithType> setting, both work the same way. The reader throws an exception if the XML contains a DTD.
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
  
## Fully-Trusted XmlDocument  

 The **XmlResolver** property affects the functionality of the **XmlDocument.Load** method. The table below shows how the **XmlDocument.XmlResolver** property works when the **XmlDocument** object is fully trusted. The following table shows the **XmlDocument.Load** methods when the input to the Load is a **TextReader**, **String**, **Stream**, or **URI**. This table does not apply to the **Load** method if the **XmlDocument** is loaded from an **XmlReader**.  
  
|XmlResolver property|Function|Notes|  
|--------------------------|--------------|-----------|  
|The property is set to an **XmlResolver** class that has been previously created and has properties already set on it by the user.|The **XmlDocument** uses the **XmlResolver** that is given to resolve file names, to resolve references to external resources such as DTDs, entities, and schemas.<br /><br /> The **XmlResolver** is also used when resolving external resources that are needed when adding or editing nodes in the **XmlDocument**.|The **XmlResolver** given to the **XmlDocument** is the resolver that is used whenever external resources need to be located and resolved.|  
|The property is set to **null** (**Nothing** in Microsoft Visual Basic .NET).|Features that require an external resource are not supported, such as locating an external schema, or DTD. Nor will external entities be resolved, and performing editing functions, such as inserting entity nodes that require resolution, are not supported.|The **XmlDocument** loads files as anonymous and does not attempt to resolve any other resources.|  
|The property is not set, but left in its default state.|An **XmlUrlResolver** with NULL credentials will be instantiated and used by the **XmlDocument** when resolving file names, locating external DTDs, entities, and schemas, and **null** credentials are used when editing nodes.||  
  
 The following table shows the **XmlDocument.Load** method when the input to the **Load** is an **XmlReader** and the **XmlDocument** is fully trusted.  
  
|XmlResolver property|Function|Notes|  
|--------------------------|--------------|-----------|  
|The **XmlResolver** class used by the **XmlDocument** is the same class being used by the **XmlReader**.|The **XmlDocument** uses the **XmlResolver** that was assigned to the **XmlReader**.<br /><br /> The **XmlDocument.Resolver** property cannot be set, regardless of the **XmlDocument** trust level, because it is getting an **XmlResolver** from the **XmlReader**. You cannot attempt to override the settings of the **XmlReaders**' **XmlResolver** by setting the **XmlResolver** property of the **XmlDocument**.|The **XmlReader** can be the **XmlTextReader**, **XmlValidatingReader**, or a custom-written reader. If the reader used supports entity resolution, external entities are resolved. If the reader passed does not support entity references, then entity references are not resolved.|  
  
## Semi-Trusted XmlDocument  

 The following table shows how the **XmlDocument.XmlResolver** property works when the object is semi-trusted. This table applies to the **XmlDocument.Load** methods when the input to the Load is a **TextReader**, **String**, **Stream**, or **URI**. This table does not apply to the **Load** method if the **XmlDocument** is loaded from an **XmlReader**.  
  
|XmlResolver property|Function|Notes|  
|--------------------------|--------------|-----------|  
|In the semi-trusted scenario, the **XmlResolver** property cannot be set to anything other than null.|An **XmlUrlResolver** with **null** credentials will be instantiated and used by the **XmlDocument** when resolving file names, locating external DTDs, entities, and schemas, and **null** credentials are used when editing nodes.|This behavior is identical to the behavior when the **XmlResolver** property is not set, but left in its default state.<br /><br /> The **XmlDocument** uses anonymous permissions for all actions.|  
|The property is set to **null** (**Nothing** in Microsoft Visual Basic .NET).|No features that require an external resource are supported, such as locating an external schema or DTD. Nor will external entities be resolved, and performing editing functions such as inserting entity nodes that require resolution, are not supported.|When the property is **null**, the behavior is the same regardless if the **XmlDocument** is fully trusted or semi-trusted.|  
|The property is not set, but left in its default state.|An **XmlUrlResolver** with **null** credentials will be instantiated and used by the **XmlDocument** when resolving file names, locating external DTDs, entities, and schemas, and **null** credentials are used when editing nodes.|The **XmlDocument** uses anonymous permissions for all actions.|  
  
 This table applies to the **XmlDocument.Load** method when the input to the **Load** is an **XmlReader**, and the **XmlDocument** is semi-trusted.  
  
|XmlResolver property|Function|Notes|  
|--------------------------|--------------|-----------|  
|The **XmlResolver** class used by the **XmlDocument** is the same one being used by the **XmlReader**.|The **XmlDocument** uses the **XmlResolver** that was assigned to the **XmlReader**.<br /><br /> The **XmlDocument.Resolver** property cannot be set, regardless of the **XmlDocument** trust level, because it is getting an **XmlResolver** from the **XmlReader**. You cannot attempt to override the settings of the **XmlReaders** **XmlResolver** by setting the **XmlResolver** property of the **XmlDocument**.|The **XmlReader** can be the **XmlTextReader**, validating <xref:System.Xml.XmlReader>, or a custom-written reader. If the reader used supports entity resolution, external entities are resolved. If the reader passed in does not support entity references, then entity references are not resolved.|  
  
 Setting the XmlResolver to contain the correct credentials allows access to external resources.  
  
> [!NOTE]
> There is no way to retrieve the **XmlResolver** property. This helps to prevent a user from reusing an **XmlResolver** on which credentials have been set. Also, if an **XmlTextReader** or validating <xref:System.Xml.XmlReader> is used to load the **XmlDocument** and the **XmlDocument** has a resolver that has been set, the resolvers from these readers are not cached by the **XmlDocument** after the **Load** phase, since this also presents a security risk.  
  
 For more information, see the Remarks section of the <xref:System.Xml.XmlResolver> reference page.  
  
## See also

- [XML Document Object Model (DOM)](xml-document-object-model-dom.md)
