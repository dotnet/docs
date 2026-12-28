---
title: "Breaking change: Relative paths to macOS system frameworks"
description: "Learn about the breaking change in .NET 10 where relative paths to macOS system frameworks might not resolve."
ms.date: 12/14/2026
ai-usage: ai-generated
---

# Relative paths to macOS system frameworks

On macOS, P/Invoke declarations that use a relative path to a system framework might throw <xref:System.DllNotFoundException> when invoked.

## Version introduced

.NET 8.0.12, .NET 9.0.1, and .NET 10

## Previous behavior

Previously, a declaration such as `[DllImport("CoreFoundation.framework/CoreFoundation")]` could resolve the framework through the system loader's default fallback search paths.

## New behavior

Starting in .NET 8.0.12 and .NET 9.0.1, declarations that rely on the system loader's default framework fallback search path no longer resolve the framework. The same behavior applies to .NET 10. When invoked, these declarations throw <xref:System.DllNotFoundException>.

## Type of breaking change

This change is a [behavioral change](../../categories.md#behavioral-change).

## Reason for change

The affected .NET releases use newer tooling to build macOS binaries. According to Apple's [`dyld` documentation](https://github.com/apple-oss-distributions/dyld/blob/9307719dd8dc9b385daa412b03cfceb897b2b398/doc/man/man1/dyld.1#L74-L80), binaries built with newer tooling no longer have a default framework fallback search path.

## Recommended action

To resolve a system framework without relying on the fallback search path, use its absolute path in `DllImport` or `LibraryImport`. For example:

```csharp
[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
private static extern IntPtr CFRunLoopGetCurrent();
```

## Affected APIs

- <xref:System.Runtime.InteropServices.DllImportAttribute.%23ctor(System.String)>
- <xref:System.Runtime.InteropServices.LibraryImportAttribute.%23ctor(System.String)>
