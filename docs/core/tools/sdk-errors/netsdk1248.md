---
title: "NETSDK1248: A package folder listed in the project assets file doesn't exist"
description: Learn how to resolve .NET SDK error NETSDK1248, which occurs when the project assets file was created by a restore on a different operating system or machine.
ms.topic: error-reference
ms.date: 12/03/2026
ai-usage: ai-generated
f1_keywords:
- NETSDK1248
---
# NETSDK1248: A package folder listed in the project assets file doesn't exist

This error occurs when the project assets file (*obj/project.assets.json*) lists a NuGet package folder that doesn't exist on the current machine. The full error message is similar to the following example:

> NETSDK1248: The package folder '\<path>' listed in the project assets file does not exist. The assets file might have been created by a restore on a different operating system or machine, for example when Windows and WSL build the same project folder. Restore the project on this machine, or use a separate intermediate output (obj) or artifacts path for each operating system.

The SDK reports this error in either of the following cases:

- A fallback package folder listed in the assets file doesn't exist.
- A package can't be found, and the user package folder listed in the assets file doesn't exist. If the user package folder exists, the SDK reports [NETSDK1064](netsdk1064.md) instead.

## Common causes

The assets file records the package folders that were used for the most recent restore. If a different operating system or machine then reads that file without restoring again, those folders might not exist. For example:

- Windows and Linux (including WSL) build the same project folder, so they share one *obj* folder. A restore on a Windows machine that has Visual Studio installed writes Windows paths into the assets file, such as the Visual Studio offline fallback folder (*C:\Program Files (x86)\Microsoft Visual Studio\Shared\NuGetPackages*) and the Windows user package folder.
- A build on the other operating system skips restore, for example with `dotnet build --no-restore` or `dotnet test --no-restore`.
- Visual Studio restores the project again while a build in WSL is running. Visual Studio rewrites the assets file with Windows paths between the WSL restore and build, so the failure can appear intermittent.
- Build intermediates, including the *obj* folder, were copied to another machine or container where the package folders don't exist.

## Resolve the error

To regenerate the assets file for the current machine, restore the project on that machine before you build. For example, run `dotnet build` without `--no-restore`, or run `dotnet restore` first:

```dotnetcli
dotnet restore
dotnet build --no-restore
```

If more than one operating system builds the same project folder, give each operating system its own output root so they don't overwrite each other's restore output. Add a *Directory.Build.props* file to a folder that's above every project in the build, including referenced projects in other folders:

```xml
<Project>
  <PropertyGroup>
    <ArtifactsPath Condition="'$(OS)' == 'Windows_NT'">$(MSBuildThisFileDirectory)artifacts-windows</ArtifactsPath>
    <ArtifactsPath Condition="'$(OS)' != 'Windows_NT'">$(MSBuildThisFileDirectory)artifacts-unix</ArtifactsPath>
  </PropertyGroup>
</Project>
```

Then delete the existing *bin* and *obj* folders once. For more information, see [Artifacts output layout](../../sdk/artifacts-output.md). Setting `UseArtifactsOutput` to `true` alone isn't enough, because both operating systems still share the same artifacts folder. Alternatively, build from a separate clone on each operating system, for example a clone inside the WSL file system.

Setting `RestoreFallbackFolders` to `clear` doesn't resolve this error when the folders are shared. It removes the fallback folder, but the assets file still records the Windows user package folder.

## See also

- [dotnet restore](../dotnet-restore.md)
- [Artifacts output layout](../../sdk/artifacts-output.md)
- [NETSDK1064: Package not found](netsdk1064.md)
- [.NET SDK error and warning reference](index.md)
