---
title: "Breaking change: NativeLibrary load methods reject empty names"
description: "Learn about the breaking change in .NET 12 where NativeLibrary.Load and TryLoad reject an empty library name."
ms.date: 12/16/2026
ai-usage: ai-assisted
---

# NativeLibrary load methods reject empty names

The `NativeLibrary.Load` and `NativeLibrary.TryLoad` methods now throw an exception if the library name or path is an empty string.

## Version introduced

.NET 12 Preview 1

## Previous behavior

Previously, the behavior for an empty library name depended on the overload, the runtime, and the platform.

For the overloads that take an assembly, with default native library resolution:

- On CoreCLR, `Load` threw <xref:System.DllNotFoundException> and `TryLoad` returned `false`.
- On Native AOT with glibc-based Linux, both methods returned the main program handle.
- On Native AOT on other platforms, `Load` threw <xref:System.DllNotFoundException> and `TryLoad` returned `false`.

For the overloads that take only a path, on all runtimes:

- On glibc-based Linux, both methods returned the main program handle.
- On other platforms, `Load` threw <xref:System.DllNotFoundException> and `TryLoad` returned `false`.

## New behavior

Starting in .NET 12, all `Load` and `TryLoad` overloads throw <xref:System.ArgumentException> if the library name or path is an empty string, on all runtimes and platforms. A `null` library name or path continues to throw <xref:System.ArgumentNullException>.

## Type of breaking change

This change is a [behavioral change](../../categories.md#behavioral-change).

## Reason for change

An empty string isn't a valid library name. The change makes the behavior consistent across runtimes and prevents the library search from probing names such as `lib.so` and `.so`. The validation also matches <xref:System.Runtime.Loader.AssemblyLoadContext.LoadUnmanagedDllFromPath(System.String)>, which rejects an empty path.

For more information, see the runtime pull requests [dotnet/runtime#138940](https://github.com/dotnet/runtime/pull/138940) and [dotnet/runtime#139378](https://github.com/dotnet/runtime/pull/139378).

## Recommended action

Pass a nonempty library name or path to these methods. To get a handle for the main program, use <xref:System.Runtime.InteropServices.NativeLibrary.GetMainProgramHandle>.

## Affected APIs

- <xref:System.Runtime.InteropServices.NativeLibrary.Load(System.String)>
- <xref:System.Runtime.InteropServices.NativeLibrary.TryLoad(System.String,System.IntPtr@)>
- <xref:System.Runtime.InteropServices.NativeLibrary.Load(System.String,System.Reflection.Assembly,System.Nullable{System.Runtime.InteropServices.DllImportSearchPath})>
- <xref:System.Runtime.InteropServices.NativeLibrary.TryLoad(System.String,System.Reflection.Assembly,System.Nullable{System.Runtime.InteropServices.DllImportSearchPath},System.IntPtr@)>
