---
title: Native interoperability ABI support - .NET
description: Defines the current support for interoperability with various ABIs.
ms.date: 12/15/2026
ai-usage: ai-assisted
---
# Native interoperability ABI support

The [Application Binary Interface](https://wikipedia.org/wiki/Application_binary_interface) (ABI) is the interface that runtimes and operating systems use to express low-level binary details. Those details can include calling conventions (that is, how parameters are passed and results returned), exception handling, and symbol mangling. The list that follows contains the names of languages, runtimes, and even general technologies that you might use when looking for guidance on interoperability.

## C

The C language represents a stable ABI across all platforms where .NET is supported. In general, C is the assumed target for .NET interop APIs and is the recommended target language for most interop scenarios.

In .NET 7+, <xref:System.Runtime.InteropServices.LibraryImportAttribute> provides source-generated support for calling C functions. If you're targeting .NET 6 or earlier, use <xref:System.Runtime.InteropServices.DllImportAttribute>. For more information, see [Interop best practices](./best-practices.md).

Additional links:

* [`LibraryImportAttribute` walkthrough](pinvoke-source-generation.md)
* [CsWin32](https://github.com/microsoft/CsWin32) is a source generator for accessing the Windows Win32 API surface.

## C++

The [C++ language](https://isocpp.org/) has no defined ABI across all .NET supported platforms and the most popular C++ compiler implementations (that is, MSVC, clang, and GCC). This lack of a consistent ABI makes it difficult to target directly.

The recommended way to interoperate with C++ is to export functions marked with [`extern "C"`](/cpp/cpp/extern-cpp) and call them as C functions. Don't let C++ exceptions propagate into .NET; for more information, see [Exceptions and interoperability](exceptions-interoperability.md).

Additional links:

* [ClangSharp](https://github.com/dotnet/ClangSharp) binding generator

## Rust

The [Rust language](https://www.rust-lang.org/) doesn't define a stable ABI, so you can't target Rust functions or types directly.

The recommended way to interoperate with Rust is to export functions that use the C ABI and call them as C functions. Declare the functions `extern "C"`, mark them with `#[unsafe(no_mangle)]`, use C-compatible types for values that cross the boundary, and apply `#[repr(C)]` to structs whose layout must match C.

Don't let Rust panics unwind into .NET. A panic that unwinds out of an `extern "C"` function aborts the process. To report failures to .NET, catch unwinding panics with [`std::panic::catch_unwind`](https://doc.rust-lang.org/std/panic/fn.catch_unwind.html) and return an error value instead. This function doesn't catch panics that abort the process. For more information, see [Exceptions and interoperability](exceptions-interoperability.md).

Additional links:

* [Rust FFI guide](https://doc.rust-lang.org/nomicon/ffi.html)
* [Interoptopus](https://github.com/ralfbiedert/interoptopus) generates C# bindings from Rust code.
* [cbindgen](https://github.com/mozilla/cbindgen) generates C headers from Rust code, which you can pass to [ClangSharp](https://github.com/dotnet/ClangSharp).

## COM and `IUnknown`

The COM and `IUnknown` ABI was defined to align with the C language. It was specifically designed to support object-oriented programming, similar to C++, but to provide a stable ABI. .NET has a deep history with COM and `IUnknown`, and as this ABI was originally designed to align with C, it's supported on all .NET platforms.

In .NET 5+, low-level, cross-platform, `IUnknown` lifetime support is provided by <xref:System.Runtime.InteropServices.ComWrappers>. In .NET 8+, <xref:System.Runtime.InteropServices.Marshalling.GeneratedComInterfaceAttribute> and <xref:System.Runtime.InteropServices.Marshalling.GeneratedComClassAttribute> provide source generated C# projections. If you're targeting versions prior to .NET 5, you must use the [built-in COM interop system](cominterop.md), and this support is limited to Windows.

The WinRT platform represents an evolution of the COM and `IUnknown` ABI. Support for this is provided by the [CsWinRT toolkit](/windows/apps/develop/platform/csharp-winrt/) and is built upon <xref:System.Runtime.InteropServices.ComWrappers>.

Additional links:

* [`ComWrappers` walkthrough](tutorial-comwrappers.md)
* [COM source generator sample](comwrappers-source-generation.md)
* [ClangSharp](https://github.com/dotnet/ClangSharp) binding generator

## Java Virtual Machine (JVM) based languages

The Java Virtual Machine (JVM) defines a foreign function interface (FFI) in C to interoperate with other platforms. Interoperability between .NET and Java can be achieved via this interface.

Additional links:

* [Java binding generator](https://github.com/dotnet/java-interop)

## Swift

The Swift programming environment has a well-defined stable ABI that is [supported in .NET](https://github.com/dotnet/designs/blob/main/proposed/swift-interop.md). In .NET 9+, specific APIs that support interop with Swift can be found under the <xref:System.Runtime.InteropServices.Swift> namespace.

## Objective-C

The Objective-C language follows the C language's ABI and is [supported in .NET](https://github.com/dotnet/designs/blob/main/accepted/2021/objectivec-interop.md). In .NET 8+, specific APIs that support interop with Objective-C can be found under the <xref:System.Runtime.InteropServices.ObjectiveC> namespace.

Additional links:

* [Objective-C binding walkthrough](/dotnet/maui/migration/ios-binding-projects)

## Python

The reference implementation of the Python runtime, [CPython](https://github.com/python/cpython), defines a foreign function interface (FFI) in C to interoperate with other platforms. Interoperability between .NET and Python can be achieved via this interface.

Additional links:

* [Providing a C API for an Extension Module](https://docs.python.org/3/extending/extending.html#providing-a-c-api-for-an-extension-module)
* [Python for .NET](https://github.com/pythonnet/pythonnet)
* [CSnakes](https://tonybaloney.github.io/CSnakes/) - consuming Python from .NET.

<a name="golang"></a>
## Go (golang)

The [Go programming language](https://go.dev/) isn't supported for in-process interoperability. The Go runtime [imposes requirements](https://pkg.go.dev/os/signal#hdr-Non_Go_programs_that_call_Go_code) on being hosted in a process with another runtime. Specifically, all signal handlers must be registered with the `SA_ONSTACK` flag. .NET doesn't currently meet these requirements.

The recommended way to interoperate with Go is to run Go code in a separate process and communicate through an inter-process communication mechanism.

## ARM64EC

The [ARM64EC](/cpp/build/arm64ec-windows-abi-conventions) ABI isn't supported.
