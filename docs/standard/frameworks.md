---
title: Target frameworks in SDK-style projects - .NET
description: Learn about target frameworks for .NET apps and libraries.
ms.date: 11/30/2026
ms.service: dotnet
ms.custom: updateeachrelease
ms.subservice: standard-library
f1_keywords:
- http://schemas.microsoft.com/developer/msbuild/2003#TargetFramework
---
# Target frameworks in SDK-style projects

When you target a framework in an app or library, you're specifying the set of APIs that you'd like to make available to the app or library. You specify the target framework in your project file using a target framework moniker (TFM).

An app or library can target a version of [.NET Standard](net-standard.md). .NET Standard versions represent standardized sets of APIs across all .NET implementations. For example, a library can target .NET Standard 1.6 and gain access to APIs that function across .NET Core and .NET Framework using the same codebase.

An app or library can also target a specific .NET implementation to gain access to implementation-specific APIs. For example, an app that targets Universal Windows Platform (UWP, `uap10.0`) has access to APIs that compile for devices that run Windows 10.

For some target frameworks, such as .NET Framework, the APIs are defined by the assemblies that the framework installs on a system and may include application framework APIs (for example, ASP.NET).

For package-based target frameworks (for example, .NET 5+, .NET Core, and .NET Standard), the APIs are defined by the NuGet packages included in the app or library.

## Latest versions

The following table defines the most common target frameworks, how they're referenced, and which version of [.NET Standard](net-standard.md) they implement. These target framework versions are the latest stable versions. Prerelease versions aren't shown. A *target framework moniker* (TFM) is a standardized token format for specifying the target framework of a .NET app or library.

| Target framework | Latest <br/> stable version | Target framework moniker (TFM) | Implemented <br/> .NET Standard version |
|:----------------:|:---------------------------:|:------------------------------:|:---------------------------------------:|
| .NET 11          | 11                          | net11.0                        | 2.1                                     |
| .NET 10          | 10                          | net10.0                        | 2.1                                     |
| .NET 9           | 9                           | net9.0                         | 2.1                                     |
| .NET 8           | 8                           | net8.0                         | 2.1                                     |
| .NET Standard    | 2.1                         | netstandard2.1                 | N/A                                     |
| .NET Core        | 3.1                         | netcoreapp3.1                  | 2.1                                     |
| .NET Framework   | 4.8.1                       | net481                         | 2.0                                     |

## Supported target frameworks

A target framework is typically referenced by a TFM. The following table shows the target frameworks supported by the .NET SDK and the NuGet client. Equivalents are shown within brackets. For example, `win81` is an equivalent TFM to `netcore451`.

| Target Framework           | TFM |
| -------------------------- | --- |
| .NET 5+ (and .NET Core)    | netcoreapp1.0<br>netcoreapp1.1<br>netcoreapp2.0<br>netcoreapp2.1<br>netcoreapp2.2<br>netcoreapp3.0<br>netcoreapp3.1<br>net5.0*<br>net6.0*<br>net7.0*<br>net8.0*<br>net9.0*<br>net10.0*<br>net11.0* |
| .NET Standard              | netstandard1.0<br>netstandard1.1<br>netstandard1.2<br>netstandard1.3<br>netstandard1.4<br>netstandard1.5<br>netstandard1.6<br>netstandard2.0<br>netstandard2.1 |
| .NET Framework             | net11<br>net20<br>net35<br>net40<br>net403<br>net45<br>net451<br>net452<br>net46<br>net461<br>net462<br>net47<br>net471<br>net472<br>net48<br>net481 |
| Windows Store              | netcore [netcore45]<br>netcore45 [win] [win8]<br>netcore451 [win81] |
| .NET nanoFramework         | netnano1.0 |
| .NET Micro Framework       | netmf |
| Silverlight                | sl4<br>sl5 |
| Windows Phone              | wp [wp7]<br>wp7<br>wp75<br>wp8<br>wp81<br>wpa81 |
| Universal Windows Platform | uap [uap10.0]<br>uap10.0 [win10] [netcore50] |

> [!NOTE]
> Support for a .NET Framework TFM doesn't mean that `dotnet build` or `dotnet pack` supports every project build feature. For example, .NET Framework projects with non-string resources, such as Windows Forms icons or images, might require a different resource-embedding process when built with the .NET SDK. To use the default .NET Framework resource-embedding process, build with MSBuild.exe or Visual Studio. Alternatively, set `GenerateResourceUsePreserializedResources` to `true` and reference the `System.Resources.Extensions` package, which is required at runtime. For more information, see [MSB3822](/visualstudio/msbuild/errors/msb3822) and [MSB3823](/visualstudio/msbuild/errors/msb3823).

\* .NET 5 and later TFMs include some operating system-specific variations. For more information, see the following section, [OS-specific TFMs](#os-specific-tfms).

### OS-specific TFMs

The `net8.0`, `net9.0`, `net10.0`, and `net11.0` TFMs include technologies that work across different platforms. Specifying an *OS-specific TFM* makes APIs that are specific to an operating system available to your app, for example, Windows Forms or iOS bindings. OS-specific TFMs also inherit every API available to their base TFM, for example, the `net11.0` TFM.

The following table shows the compatibility of the .NET 8+ TFMs.

| TFM                  | Compatible with                                                  |
|----------------------|------------------------------------------------------------------|
| `net8.0`             | (Subsequent version of `net7.0`)                                 |
| `net8.0-android`     | (Subsequent version of `net7.0-android`)                         |
| `net8.0-browser`     | Everything inherited from `net8.0`                               |
| `net8.0-ios`         | (Subsequent version of `net7.0-ios`)                             |
| `net8.0-maccatalyst` | (Subsequent version of `net7.0-maccatalyst`)                     |
| `net8.0-macos`       | (Subsequent version of `net7.0-macos`)                           |
| `net8.0-tizen`       | (Subsequent version of `net7.0-tizen`)                           |
| `net8.0-tvos`        | (Subsequent version of `net7.0-tvos`)                            |
| `net8.0-windows`     | (Subsequent version of `net7.0-windows`)                         |
| `net9.0`             | (Subsequent version of `net8.0`)                                 |
| `net9.0-android`     | (Subsequent version of `net8.0-android`)                         |
| `net9.0-browser`     | (Subsequent version of `net8.0-browser`)                         |
| `net9.0-ios`         | (Subsequent version of `net8.0-ios`)                             |
| `net9.0-maccatalyst` | (Subsequent version of `net8.0-maccatalyst`)                     |
| `net9.0-macos`       | (Subsequent version of `net8.0-macos`)                           |
| `net9.0-tizen`       | (Subsequent version of `net8.0-tizen`)                           |
| `net9.0-tvos`        | (Subsequent version of `net8.0-tvos`)                            |
| `net9.0-windows`     | (Subsequent version of `net8.0-windows`)                         |
| `net10.0`             | (Subsequent version of `net9.0`)                                |
| `net10.0-android`     | (Subsequent version of `net9.0-android`)                        |
| `net10.0-browser`     | (Subsequent version of `net9.0-browser`)                        |
| `net10.0-ios`         | (Subsequent version of `net9.0-ios`)                            |
| `net10.0-maccatalyst` | (Subsequent version of `net9.0-maccatalyst`)                    |
| `net10.0-macos`       | (Subsequent version of `net9.0-macos`)                          |
| `net10.0-tizen`       | (Subsequent version of `net9.0-tizen`)                          |
| `net10.0-tvos`        | (Subsequent version of `net9.0-tvos`)                           |
| `net10.0-windows`     | (Subsequent version of `net9.0-windows`)                        |
| `net11.0`             | (Subsequent version of `net10.0`)                               |
| `net11.0-android`     | (Subsequent version of `net10.0-android`)                       |
| `net11.0-browser`     | Everything inherited from `net11.0`                            |
| `net11.0-ios`         | (Subsequent version of `net10.0-ios`)                           |
| `net11.0-maccatalyst` | (Subsequent version of `net10.0-maccatalyst`)                   |
| `net11.0-macos`       | (Subsequent version of `net10.0-macos`)                         |
| `net11.0-tizen`       | (Subsequent version of `net10.0-tizen`)                         |
| `net11.0-tvos`        | (Subsequent version of `net10.0-tvos`)                          |
| `net11.0-windows`     | (Subsequent version of `net10.0-windows`)                       |

To make your app portable across different platforms but still have access to OS-specific APIs, you can target multiple OS-specific TFMs and add platform guards around OS-specific API calls using `#if` preprocessor directives. For a list of the available symbols, see [Preprocessor symbols](#preprocessor-symbols).

#### Suggested targets

Use these guidelines to determine which TFM to use in your app:

- Apps that are portable to multiple platforms should target a base TFM, for example, `net11.0`. This includes most libraries but also ASP.NET Core and Entity Framework.
- Platform-specific libraries should target platform-specific flavors. For example, WinForms and WPF projects should target `net11.0-windows`.
- Cross-platform application models (for example, ASP.NET Core) should at least target the base TFM, for example, `net11.0`, but might also target additional platform-specific flavors to light-up more APIs or features.

#### OS version in TFMs

You can also specify an optional OS version at the end of an OS-specific TFM, for example, `net8.0-ios17.2`. The version indicates which APIs are available to your app or library. It doesn't control the OS version that your app or library supports at runtime. It's used to select the reference assemblies that your project compiles against, and to select assets from NuGet packages. Think of this version as the "platform version" or "OS API version" to disambiguate it from the runtime OS version.

The .NET SDK is designed to be able to support newly released APIs for an individual platform without a new version of the base TFM. This enables you to access platform-specific functionality without waiting for a major release of .NET. You can gain access to these newly released APIs by incrementing the platform version in the TFM. For example, if the Android platform added API level 34 APIs in a .NET 8.0.x SDK update, you could access them by using the TFM `net8.0-android34.0`.

When an OS-specific TFM doesn't specify the platform version explicitly, it has an implied value that can be inferred from the base TFM and platform name. For example, the default platform version for Android in .NET 11 is `37.0`, which means that `net11.0-android` is shorthand for the canonical `net11.0-android37.0` TFM. The shorthand form is intended for use in project files only, and is expanded to the canonical form by the .NET SDK's MSBuild targets before being passed to other tools, such as NuGet.

The following table shows the *default* target platform version (TPV) for Android and iOS for each .NET release. **If you want to use the latest bindings, use the default (that is, don't specify an OS version).**

| .NET version | Android | iOS  |
|--------------|--------:|-----:|
| .NET 8       |    34.0 | 17.2 |
| .NET 9       |    35.0 | 18.0 |
| .NET 10      |    36.0 | 18.7 |
| .NET 11      |    37.0 | 27.2 |

Starting in .NET 9, when service releases introduce support for a later TPV (which will always have the same *major* version number as when the .NET version was initially released), the earliest supported TPV for that .NET version will remain supported. For example, for .NET 9, the earliest supported iOS version, 18.0, will remain supported, even when a service release adds support for the latest iOS 18.x version. **If you need to use the earliest bindings for a .NET release, use a specific OS version number in your TFM.**

> [!NOTE]
> On Apple platforms (iOS, macOS, tvOS, and Mac Catalyst) in .NET 8 and earlier,
> the default TPV is the latest supported version in the currently installed workload.
> That means that updating the iOS workload in .NET 8, for example, might result in a higher default
> TPV, if support for a new version of iOS has been added in that workload. In the preceding table,
> the default TPV is the version in the initial release for the stated .NET version.
>
> Starting in .NET 9, this special behavior only applies to *executable* projects. The default TPV for library projects now stays the same for the entirety of a major .NET release, like all other platforms.

#### Precedence

If your app references a package that has multiple assets for different TFMs, the assets that are closer in version number are preferred. For example, if your app targets `net9.0-ios` and the package offers assets for `net9.0` and `net8.0-ios`, the `net9.0` assets are used. For more information, see [Precedences](https://github.com/dotnet/designs/blob/main/accepted/2020/net5/net5.md#precedences).

#### Support older OS versions

Although a platform-specific app or library is compiled against APIs from a specific version of that OS, you can make it compatible with earlier OS versions by adding the `SupportedOSPlatformVersion` property to your project file. The `SupportedOSPlatformVersion` property indicates the minimum OS version required to run your app or library. If you don't explicitly specify this minimum runtime OS version in the project, it defaults to the platform version from the TFM.

For your app to run correctly on an older OS version, it can't call APIs that don't exist on that version of the OS. However, you can add guards around calls to newer APIs so they are only called when running on a version of the OS that supports them. This pattern allows you to design your app or library to support running on older OS versions while taking advantage of newer OS functionality when running on newer OS versions.

The `SupportedOSPlatformVersion` value (whether explicit or default) is used by the [platform compatibility analyzer](analyzers/platform-compat-analyzer.md), which detects and warns about unguarded calls to newer APIs. It's burned into the project's compiled assembly as an <xref:System.Runtime.Versioning.UnsupportedOSPlatformAttribute> assembly attribute, so that the platform compatibility analyzer can detect unguarded calls to that assembly's APIs from projects with a lower `SupportedOSPlatformVersion` value. On some platforms, the `SupportedOSPlatformVersion` value affects platform-specific app packaging and build processes, which is covered in the documentation for those platforms.

The following example is an excerpt of a project file that uses the `TargetFramework` and `SupportedOSPlatformVersion` MSBuild properties to specify that the app or library has access to iOS 15.0 APIs but supports running on iOS 13.0 and higher:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0-ios15.0</TargetFramework>
    <SupportedOSPlatformVersion>13.0</SupportedOSPlatformVersion>
  </PropertyGroup>
  ...

</Project>
```

## How to specify a target framework

Target frameworks are specified in a project file. When a single target framework is specified, use the [TargetFramework element](../core/project-sdk/msbuild-props.md#targetframework). The following console app project file demonstrates how to target .NET 11:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
  </PropertyGroup>

</Project>
```

When you specify multiple target frameworks, you can conditionally reference assemblies for each target framework. In your code, you can conditionally compile against those assemblies by using [preprocessor symbols](#preprocessor-symbols) with *if-then-else* logic.

The following library project targets APIs of .NET Standard (`netstandard1.4`) and .NET Framework (`net40` and `net45`). Use the plural [TargetFrameworks element](../core/project-sdk/msbuild-props.md#targetframeworks) with multiple target frameworks. The `Condition` attributes include implementation-specific packages when the library is compiled for the two .NET Framework TFMs:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFrameworks>netstandard1.4;net40;net45</TargetFrameworks>
  </PropertyGroup>

  <!-- Conditionally obtain references for the .NET Framework 4.0 target -->
  <ItemGroup Condition=" '$(TargetFramework)' == 'net40' ">
    <Reference Include="System.Net" />
  </ItemGroup>

  <!-- Conditionally obtain references for the .NET Framework 4.5 target -->
  <ItemGroup Condition=" '$(TargetFramework)' == 'net45' ">
    <Reference Include="System.Net.Http" />
    <Reference Include="System.Threading.Tasks" />
  </ItemGroup>

</Project>
```

Within your library or app, you write conditional code using [preprocessor directives](../csharp/language-reference/preprocessor-directives.md#conditional-compilation) to compile for each target framework:

```csharp
public class MyClass
{
    static void Main()
    {
#if NET40
        Console.WriteLine("Target framework: .NET Framework 4.0");
#elif NET45
        Console.WriteLine("Target framework: .NET Framework 4.5");
#else
        Console.WriteLine("Target framework: .NET Standard 1.4");
#endif
    }
}
```

### TargetFramework values are aliases

The `TargetFramework` property value (for example, `net11.0`) is a friendly name—an alias—that the .NET SDK translates into canonical moniker properties. Specifically, the SDK sets the following properties from the `TargetFramework` value:

- `TargetFrameworkMoniker` (for example, `.NETCoreApp,Version=v11.0`)
- `TargetFrameworkIdentifier` (for example, `.NETCoreApp`)
- `TargetFrameworkVersion` (for example, `v11.0`)
- `TargetPlatformMoniker`, `TargetPlatformIdentifier`, and `TargetPlatformVersion` (when targeting a specific platform)

NuGet and the .NET SDK use these moniker properties—not the `TargetFramework` string—for package compatibility checks and build logic. This translation already happens for OS-specific TFMs. For example, `net11.0-windows` translates to `TargetFrameworkMoniker` = `.NETCoreApp,Version=v11.0` and `TargetPlatformMoniker` = `Windows,Version=7.0`.

Because the alias is just a name, the `TargetFramework` value can be any alphanumeric string, as long as the corresponding moniker properties are set correctly. The following project file uses a custom alias named `banana` and explicitly sets the moniker properties so that the project builds and restores for .NET 11.0:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>banana</TargetFramework>
  </PropertyGroup>

  <PropertyGroup Condition=" '$(TargetFramework)' == 'banana' ">
    <TargetFrameworkIdentifier>.NETCoreApp</TargetFrameworkIdentifier>
    <TargetFrameworkVersion>v11.0</TargetFrameworkVersion>
    <TargetFrameworkMoniker>.NETCoreApp,Version=v11.0</TargetFrameworkMoniker>
  </PropertyGroup>
</Project>
```

For more information about these properties, see the [TargetFramework](../core/project-sdk/msbuild-props.md#targetframework) MSBuild property reference.

## Preprocessor symbols

The build system is aware of preprocessor symbols representing the target frameworks shown in the [Supported target framework versions](#supported-target-frameworks) table when you're using SDK-style projects. To convert a .NET Standard, .NET Core, or .NET 5+ TFM to a preprocessor symbol, replace dots and hyphens with an underscore, and change lowercase letters to uppercase (for example, the symbol for `netstandard2.0` is `NETSTANDARD2_0`).

You can disable generation of these symbols via the `DisableImplicitFrameworkDefines` property. For more information about this property, see [DisableImplicitFrameworkDefines](../core/project-sdk/msbuild-props.md#disableimplicitframeworkdefines).

The complete list of preprocessor symbols for .NET target frameworks is:

[!INCLUDE [Preprocessor symbols](../../includes/preprocessor-symbols.md)]

## Deprecated target frameworks

The following target frameworks are deprecated. Packages that target these target frameworks should migrate to the indicated replacements.

| Deprecated TFM                                                                             | Replacement |
| ------------------------------------------------------------------------------------------ | ----------- |
| aspnet50<br>aspnetcore50<br>dnxcore50<br>dnx<br>dnx45<br>dnx451<br>dnx452                  | netcoreapp  |
| dotnet<br>dotnet50<br>dotnet51<br>dotnet52<br>dotnet53<br>dotnet54<br>dotnet55<br>dotnet56 | netstandard |
| netcore50                                                                                  | uap10.0     |
| win                                                                                        | netcore45   |
| win8                                                                                       | netcore45   |
| win81                                                                                      | netcore451  |
| win10                                                                                      | uap10.0     |
| winrt                                                                                      | netcore45   |

## See also

- [Target framework names in .NET 5](https://github.com/dotnet/designs/blob/main/accepted/2020/net5/net5.md)
- [.NET Standard](net-standard.md)
- [.NET versioning](../core/versions/index.md)
- [Windows 11 release information](/windows/release-health/windows11-release-information)
