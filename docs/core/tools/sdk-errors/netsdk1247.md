---
title: "NETSDK1247: A file required for publishing was not found"
description: Learn how to resolve .NET SDK error NETSDK1247 when single-file publishing with --no-build can't find a required input file.
ms.topic: error-reference
ms.date: 12/09/2026
ai-usage: ai-generated
f1_keywords:
- NETSDK1247
---
# NETSDK1247: A file required for publishing was not found

This error occurs when you publish a single-file app with `--no-build` and a file required for the single-file bundle is missing. The full error message is similar to the following example:

> NETSDK1247: The file '\<path>' required for publishing was not found. Publish without '--no-build', or ensure the project has been built with the appropriate Configuration, TargetFramework, RuntimeIdentifier, and SelfContained properties.

## Common causes

- The properties that influence restore didn't have the same values for every command. For example, you passed a runtime identifier to `dotnet restore` and `dotnet publish` but not to `dotnet build`, so the build didn't produce the runtime-specific inputs that publishing needs.
- The build and publish commands used different configurations. For projects that target .NET 8 or later, `dotnet build` uses the `Debug` configuration by default, but `dotnet publish` uses the `Release` configuration by default.
- Build outputs or intermediate files, such as the assembly in the `obj` directory, were deleted or weren't copied to the environment where you run `dotnet publish`.

## Resolve the error

Build and publish depend on restore getting the correct inputs. To fix the error, set every property that influences restore at restore time, and use the same values in your later build and publish commands. These properties include the target framework, the runtime identifier, and publish properties such as `PublishSingleFile`, `PublishSelfContained`, `PublishTrimmed`, `PublishAot`, and `PublishReadyToRun`.

To keep these values consistent, set them in your project file instead of on the command line. For example:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <RuntimeIdentifier>win-x64</RuntimeIdentifier>
    <PublishSingleFile>true</PublishSingleFile>
    <PublishSelfContained>true</PublishSelfContained>
  </PropertyGroup>

</Project>
```

To publish for more than one runtime, list them in the `RuntimeIdentifiers` property instead, so that restore gets the assets for each one. Then pass the same `-r` option to each later command.

With these properties in the project file, restore the project, and then publish it:

```dotnetcli
dotnet restore
dotnet publish -c Release --no-restore
```

You can also build and publish in separate steps. Use the same configuration for both commands, and keep the build outputs and intermediate files between the steps:

```dotnetcli
dotnet restore
dotnet build -c Release --no-restore
dotnet publish -c Release --no-build --no-restore
```

> [!NOTE]
> Self-contained apps don't currently work with separate build and publish steps. When `PublishSelfContained` is `true`, `dotnet publish --no-build` succeeds, but the published app doesn't start. For more information, see [dotnet/sdk#57491](https://github.com/dotnet/sdk/issues/57491). Until that issue is fixed, publish self-contained apps without `--no-build`.

## See also

- [dotnet publish](../dotnet-publish.md)
- [Single-file deployment](../../deploying/single-file/overview.md)
- [.NET SDK error and warning reference](index.md)
