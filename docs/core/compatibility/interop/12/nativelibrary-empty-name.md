---
title: "Breaking change: NativeLibrary load methods reject empty names"
description: "Learn about the breaking change in .NET 12 where NativeLibrary.Load and TryLoad reject an empty library name."
ms.date: 12/15/2026
ai-usage: ai-assisted
---

# NativeLibrary load methods reject empty names

The `NativeLibrary.Load` and `NativeLibrary.TryLoad` overloads that take an assembly now throw an exception if the library name is an empty string.

## Version introduced

.NET 12 Preview 1

## Previous behavior

Previously, with default native library resolution, the behavior for an empty library name depended on the runtime and platform:

- On CoreCLR, `Load` threw <xref:System.DllNotFoundException> and `TryLoad` returned `false`.
- On Native AOT with glibc-based Linux, both methods returned the main program handle.
- On Native AOT on other platforms, `Load` threw <xref:System.DllNotFoundException> and `TryLoad` returned `false`.

## New behavior

Starting in .NET 12, both overloads throw <xref:System.ArgumentException> if `libraryName` is an empty string, on all runtimes and platforms. A `null` library name continues to throw <xref:System.ArgumentNullException>.

The <xref:System.Runtime.InteropServices.NativeLibrary.Load(System.String)> and <xref:System.Runtime.InteropServices.NativeLibrary.TryLoad(System.String,System.IntPtr@)> overloads aren't affected.

## Type of breaking change

This change is a [behavioral change](../../categories.md#behavioral-change).

## Reason for change

An empty string isn't a valid library name. The change makes the behavior consistent across runtimes and prevents the library search from probing names such as `lib.so` and `.so`. The validation also matches <xref:System.Runtime.Loader.AssemblyLoadContext.LoadUnmanagedDllFromPath(System.String)>, which rejects an empty path.

For more information, see the [runtime pull request](https://github.com/dotnet/runtime/pull/138940).

## Recommended action

Pass a nonempty library name to these overloads. To get a handle for the main program, use <xref:System.Runtime.InteropServices.NativeLibrary.GetMainProgramHandle>.

## Affected APIs

- <xref:System.Runtime.InteropServices.NativeLibrary.Load(System.String,System.Reflection.Assembly,System.Nullable{System.Runtime.InteropServices.DllImportSearchPath})>
- <xref:System.Runtime.InteropServices.NativeLibrary.TryLoad(System.String,System.Reflection.Assembly,System.Nullable{System.Runtime.InteropServices.DllImportSearchPath},System.IntPtr@)>
