---
title: dotnet tool exec command
description: The dotnet tool exec command downloads and invokes a .NET tool in one step without permanent installation.
ms.date: 01/01/2027
ai-usage: ai-assisted
---
# dotnet tool exec

**This article applies to:** ✔️ .NET 10.0.100 SDK and later versions

## Name

`dotnet tool exec` - Downloads and invokes a .NET tool without permanently installing it.

## Synopsis

```dotnetcli
dotnet tool exec <PACKAGE_NAME>[@<VERSION>]
    [--add-source <SOURCE>] [--allow-roll-forward] [--configfile <FILE>]
    [--disable-parallel] [--ignore-failed-sources] [--interactive]
    [--no-http-cache] [--prerelease] [--source <SOURCE>]
    [-v|--verbosity <LEVEL>] [--version <VERSION>] [-y|--yes]
    [--] [<tool-arguments>...]

dotnet tool exec -h|--help
```

## Description

The `dotnet tool exec` command provides a one-shot tool invocation mode for .NET Tools. It automatically downloads the specified tool package to the NuGet cache and invokes it without modifying your system `PATH` or requiring permanent installation.

When you run `dotnet tool exec`, the command:

1. Checks the version (or version range) you specify (or the latest version if none is specified) against your configured NuGet feeds to decide which package to download. Starting with the .NET 11 SDK, if you specify an exact version that's already in the NuGet cache, the command runs it without contacting the feeds. For a version range or no version, if a matching version is cached and the feeds don't respond quickly, the command runs the newest cached match.
2. Downloads the specified package to the NuGet cache (if not already present).
3. Invokes the tool with any provided arguments.
4. Returns the tool's exit code.

`dotnet tool exec` works seamlessly with both global and local tools. If you have a local tool manifest available, it uses the manifest to determine which version of the tool to run.

`exec` is an alias for `execute`, which is the name that `dotnet tool exec --help` shows. This command also exists in two other forms for easier use:

* `dotnet dnx` - A hidden alias for `dotnet tool exec` that is used as a way to easily implement the `dnx` script itself
* `dnx` - A shell script provided by the installer and available on `PATH`. It allows for simple use of tools directly via `dnx <toolname>`.

## Arguments

- **`PACKAGE_NAME`**

  The NuGet package ID of the .NET tool to execute. You can optionally specify a version using the `@` syntax, for example `dotnetsay@2.1.0`.

- **`tool-arguments`**

  Arguments to pass to the tool being executed. Everything after `--` is passed directly to the tool.

## Options

- **`--allow-roll-forward`**

  Allow the tool to use a newer version of the .NET runtime if the runtime it targets isn't installed.

- **`--add-source <SOURCE>`**

  Adds an additional NuGet package source to use during installation. Feeds are accessed in parallel, not in a fallback cascade sequence. If the same package and version is available in multiple feeds, the fastest feed wins. For more information, see [What happens when a NuGet package is installed](/nuget/concepts/package-installation-process#what-happens-when-a-nuget-package-is-installed).

  Starting with .NET SDK 10.0.300, if [package source mapping](/nuget/consume-packages/package-source-mapping) is enabled, the command fails when it contacts the feeds with this option, unless you also specify `--source`. Instead, add the source and its mapping to your NuGet configuration file. Earlier SDK versions search the added source without applying the mapping.

- [!INCLUDE [configfile](includes/cli-configfile.md)]

- [!INCLUDE [disable-parallel](includes/cli-disable-parallel.md)]

- **`--ignore-failed-sources`**

  Treats package source failures as warnings.

- [!INCLUDE [interactive](includes/cli-interactive.md)]

- **`--no-http-cache`**

  Doesn't cache HTTP requests to the configured NuGet feeds.

- **`--prerelease`**

  Allows prerelease packages to be selected when resolving the version to install.

- **`-y|--yes`**

  In .NET SDK versions earlier than 10.0.300, accepts all confirmation prompts, including the prompt to download and run the tool package. Use this option only with packages and package sources that you trust. Later versions don't prompt before they download a package, so the option has no effect.

- [!INCLUDE [source](includes/cli-tool-source.md)]

- [!INCLUDE [verbosity](includes/cli-verbosity-normal.md)]

- **`--version <VERSION>`**

  The version (or version range) of the tool package to run. This option is equivalent to `<PACKAGE_NAME>@<VERSION>`. You can't use both forms in the same command.

- [!INCLUDE [help](includes/cli-help.md)]

## Examples

- **`dotnet tool exec dotnetsay`**

  Downloads (if necessary) and runs the latest version of the `dotnetsay` tool.

- **`dotnet tool exec dotnetsay@2.1.0`**

  Downloads (if necessary) and runs version 2.1.0 of the `dotnetsay` tool.

- **`dotnet tool exec dotnetsay@2.*`**

  Downloads (if necessary) and runs the latest version of the `dotnetsay` tool in the 2.x version range.

- **`dotnet tool exec dotnetsay -- Hello World`**

  Runs the `dotnetsay` tool and passes "Hello World" as arguments to the tool.

- **`dotnet tool exec --add-source https://api.nuget.org/v3/index.json mytool`**

  Downloads and runs `mytool` using the specified NuGet source.

## Comparison with other commands

This command is intended to be a unified way to work with .NET Tools. While the previously available tool installation commands remain available, `dotnet tool exec` provides a simpler and more flexible experience for most users.

| Command | Purpose | Installation | Scope |
|---------|---------|--------------|-------|
| `dotnet tool exec` | One-shot execution | None (cached only) | Temporary |
| `dotnet tool install -g` | Permanent global installation | Global | System-wide |
| `dotnet tool install` | Permanent local installation | Local manifest | Project |
| `dotnet tool run` | Run an already-installed local tool | Requires prior installation | Project |

The `dotnet tool install -g` command does still serve an important purpose for users who want to permanently install a tool. However, for users who want to try out a tool or run it in a CI/CD pipeline, `dotnet tool exec` is often a better fit.

## See also

- [.NET tools](global-tools.md)
- [dotnet tool install](dotnet-tool-install.md)
- [dotnet tool run](dotnet-tool-run.md)
- [Tutorial: Install and use a .NET global tool using the .NET CLI](global-tools-how-to-use.md)
- [Tutorial: Install and use a .NET local tool using the .NET CLI](local-tools-how-to-use.md)
