---
title: dotnet new install
ai-usage: ai-assisted
description: The dotnet new install command installs a template package.
ms.date: 12/18/2026
---
# dotnet new install

**This article applies to:** ✔️ .NET 6 SDK and later versions

## Name

`dotnet new install` - installs a template package.

## Synopsis

```dotnetcli
dotnet new install <PATH|NUGET_ID>  [--interactive] [--add-source|--nuget-source <SOURCE>] [--force] [--prerelease]
    [-d|--diagnostics] [--verbosity <LEVEL>] [-h|--help]
```

## Description

The `dotnet new install` command installs a template package from the `PATH` or `NUGET_ID` provided. If you want to install a specific version or prerelease version of a template package, specify the version in the format `<package-name>@<package-version>`. (The colon separator `::` was deprecated in favor of the `@` character in .NET 9.0.200 SDK.) By default, `dotnet new` passes \* for the version, which represents the latest stable package version. For more information, see the [Examples](#examples) section.

If a version of the template package was already installed when you run this command, the template package will be updated to the specified version. If no version is specified, the package is updated to the latest stable version unless you specify the `--prerelease` option.
Starting with .NET SDK 6.0.100, if the argument specifies the version, and that version of the NuGet package is already installed, it won't be reinstalled.
If the argument is a `PATH` and it's already installed, it won't be reinstalled.

Prior to .NET SDK 6.0.100, template packages were managed individually for each .NET SDK version, including [patch versions](../releases-and-support.md#servicing-updates).
For example, if you install the template package using `dotnet new --install` in .NET SDK 5.0.100, it will be installed only for .NET SDK 5.0.100. Templates from the package won't be available in other .NET SDK versions installed on your machine.

Starting with .NET SDK 6.0.100, installed template packages are available in later .NET SDK versions installed on your machine. A template package installed in .NET SDK 6.0.100 will also be available in .NET SDK 6.0.101, .NET SDK 6.0.200, and so on. However, these template packages won't be available in .NET SDK versions prior to .NET SDK 6.0.100. To use a template package installed in .NET SDK 6.0.100 or later in earlier .NET SDK versions, you need to install it using `dotnet new install` in that .NET SDK version.

> [!NOTE]
> [!INCLUDE [new syntax](includes/dotnet-new-7-0-syntax.md)]
>
> Examples of old syntax:
>
> - Install the latest version of Azure web jobs project template package:
>
>   ```dotnetcli
>   dotnet new --install Microsoft.Azure.WebJobs.ProjectTemplates
>   ```

> [!WARNING]
> Templates can run MSBuild code and other arbitrary code when triggered. Don't install or run untrusted .NET templates.

### Package signature verification

When signature verification is enabled, `dotnet new install` verifies signed template packages downloaded from NuGet sources before installation. Verification applies to configured and additional NuGet sources, but not to packages installed directly from a local `.nupkg` file or folder.

Verification depends on the operating system:

| Operating system | Default behavior | Configuration |
|---|---|---|
| Windows | Enabled | Can't be disabled with `DOTNET_NUGET_SIGNATURE_VERIFICATION`. |
| Linux | Enabled | Set `DOTNET_NUGET_SIGNATURE_VERIFICATION=false` to disable verification. |
| macOS | Disabled | Set `DOTNET_NUGET_SIGNATURE_VERIFICATION=true` to enable verification. See [NuGet signed-package verification](nuget-signed-package-verification.md#macos) for platform limitations. |

When verification is enabled, unsigned packages are accepted unless the applicable NuGet configuration sets `signatureValidationMode` to `require`, or the source declares that all its packages are repository-signed. For information about configuring the client policy, see [signatureValidationMode](/nuget/reference/nuget-config-file#signaturevalidationmode).

If signature verification fails, the package isn't installed. The `--force` option doesn't bypass signature verification. Run the command with `--diagnostics` to see verification details. For certificate-store requirements and troubleshooting, see [NuGet signed-package verification](nuget-signed-package-verification.md). You can also verify a downloaded package explicitly with [`dotnet nuget verify`](dotnet-nuget-verify.md).

Successful verification doesn't guarantee that a template is safe to run. For more information about this behavior change and affected SDK feature bands, see [Template package installation verifies NuGet signatures](../compatibility/sdk/11/template-package-signature-verification.md).

## Arguments

- **`<PATH|NUGET_ID>`**

  The folder on the file system or the NuGet package identifier to install the template package from. `dotnet new` attempts to install the NuGet package from the NuGet sources available for the current working directory and the sources specified via the `--add-source` option.
  If you want to install a specific version or prerelease version of a template package from NuGet source, specify the version in the format `<package-name>@<package-version>`. (The colon separator `::` was deprecated in favor of the `@` character in .NET 9.0.200 SDK.)

## Options

- **`--add-source|--nuget-source <SOURCE>`**

  By default, `dotnet new install` uses the hierarchy of NuGet configuration files from the current directory to determine the NuGet sources for the operation. Specify `--nuget-source` to use a source in addition to the configured sources.
  To check the configured sources for the current directory, use [`dotnet nuget list source`](dotnet-nuget-list-source.md). For more information, see [Common NuGet Configurations](/nuget/consume-packages/configuring-nuget-behavior).

  The `--add-source` and `--nuget-source` options aren't supported with [package source mapping](/nuget/consume-packages/package-source-mapping).

  > [!NOTE]
  > Following NuGet's [Https Everywhere](https://devblogs.microsoft.com/nuget/https-everywhere/) initiative, `dotnet new` is phasing out `http` feeds. If an `http` feed is passed, it isn't queried for packages and a warning is displayed. The `--force` option can be used to override this behavior if necessary.

- **`-d|--diagnostics`**

  Enables diagnostic output. Available since .NET SDK 7.0.100.

- **`--force`**

  Allows installing template packages from the specified sources even if they would override a template package from another source. Available since .NET SDK 7.0.100.

  This option doesn't bypass [package signature verification](#package-signature-verification).

- [!INCLUDE [help](includes/cli-help.md)]

- [!INCLUDE [interactive](includes/cli-interactive.md)]

- **`--prerelease`**

  Selects the latest available version, including prerelease versions, when you don't specify a template package version. If you specify a package version, such as `Contoso.Templates@2.0.0-preview.3`, the command selects that exact version. Available since .NET SDK 11.

- [!INCLUDE [verbosity](includes/cli-verbosity.md)]

## Examples

- Install the latest version of SPA templates for ASP.NET Core:

  ```dotnetcli
  dotnet new install Microsoft.DotNet.Web.Spa.ProjectTemplates
  ```

- Install version 2.0 of the SPA templates for ASP.NET Core:

  ```dotnetcli
  dotnet new install Microsoft.DotNet.Web.Spa.ProjectTemplates@2.0.0
  ```

- Install version 2.0 of the SPA templates for ASP.NET Core from a custom NuGet source using interactive mode:

  ```dotnetcli
  dotnet new install Microsoft.DotNet.Web.Spa.ProjectTemplates@2.0.0 --add-source "https://api.my-custom-nuget.com/v3/index.json" --interactive
  ```

## See also

- [`dotnet new` command](dotnet-new.md)
- [`dotnet new search` command](dotnet-new-search.md)
- [.NET templates for authors](templates.md)
