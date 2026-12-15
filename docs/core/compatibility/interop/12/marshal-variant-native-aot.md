---
title: "Breaking change: Marshal VARIANT APIs throw on Native AOT"
description: "Learn about the breaking change in .NET 12 where Marshal VARIANT APIs throw NotSupportedException on Native AOT."
ms.date: 12/03/2026
ai-usage: ai-generated
---

# Marshal VARIANT APIs throw on Native AOT

In .NET 12, certain <xref:System.Runtime.InteropServices.Marshal> APIs that convert between managed objects and COM VARIANTs throw <xref:System.NotSupportedException> on Native AOT.

## Version introduced

.NET 12 Preview 1

## Previous behavior

Previously, Native AOT used a separate managed implementation to convert a subset of VARIANT types. That implementation had known bugs.

## New behavior

Starting in .NET 12, the affected APIs throw <xref:System.NotSupportedException> on Native AOT. This behavior matches CoreCLR when built-in COM interop is disabled.

## Type of breaking change

This change is a [behavioral change](../../categories.md#behavioral-change).

## Reason for change

Native AOT doesn't support built-in COM interop. To align Native AOT with CoreCLR when built-in COM interop is disabled, the separate VARIANT implementation was removed. For more information, see [dotnet/runtime#138326](https://github.com/dotnet/runtime/pull/138326).

## Recommended action

To work with VARIANT values on Native AOT, use <xref:System.Runtime.InteropServices.Marshalling.ComVariant> directly, or use <xref:System.Runtime.InteropServices.Marshalling.ComVariantMarshaller> with [source-generated COM](../../../../standard/native-interop/comwrappers-source-generation.md). Check that the replacement supports your value types, and release resources owned by any `ComVariant` instances that you create.

## Affected APIs

- <xref:System.Runtime.InteropServices.Marshal.GetNativeVariantForObject(System.Object,System.IntPtr)?displayProperty=fullName>
- <xref:System.Runtime.InteropServices.Marshal.GetNativeVariantForObject``1(``0,System.IntPtr)?displayProperty=fullName>
- <xref:System.Runtime.InteropServices.Marshal.GetObjectForNativeVariant(System.IntPtr)?displayProperty=fullName>
