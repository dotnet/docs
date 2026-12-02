---
title: Install .NET on SUSE Enterprise Linux
description: Learn about which versions of .NET SDK and .NET Runtime are supported, and how to install .NET on SUSE Enterprise Linux (SLES).
author: adegeo
ms.author: wiwagn
ms.date: 11/11/2026
ms.custom: linux-related-content
ai-usage: ai-assisted
---

# Install the .NET SDK or the .NET Runtime on SLES

.NET is supported on SUSE Enterprise Linux (SLES). This article describes how to install .NET on SLES.

[!INCLUDE [linux-intro-sdk-vs-runtime](includes/linux-intro-sdk-vs-runtime.md)]

## Supported distributions

The following table is a list of currently supported .NET releases on SLES. These versions remain supported until either the version of [.NET reaches end-of-support](https://dotnet.microsoft.com/platform/support/policy/dotnet-core) or the version of SLES is no longer supported.

| SLES   | .NET   |
|--------|--------|
| 16.0   | 11, 10 |
| 15.7   | 11, 10 |

[!INCLUDE [versions-not-supported](includes/versions-not-supported.md)]

## Install preview versions

[!INCLUDE [preview installs don't support package managers](./includes/linux-install-previews.md)]

## Remove preview versions

[!INCLUDE [package-manager uninstall notice](./includes/linux-uninstall-preview-info.md)]

## SLES 16

For the scripted .NET 11 installation, skip the package repository setup and select the .NET 11 tab.

[!INCLUDE [linux-prep-intro-generic](includes/linux-prep-intro-generic.md)]

```bash
sudo rpm -Uvh https://packages.microsoft.com/config/sles/16/packages-microsoft-prod.rpm
```

# [.NET 11](#tab/dotnet11)

[!INCLUDE [linux-install-110-script](includes/linux-install-110-script.md)]

# [.NET 10](#tab/dotnet10)

[!INCLUDE [linux-install-package-manager-x64-arm64](includes/linux-install-package-manager-x64-arm64.md)]

[!INCLUDE [linux-zyp-install-100](includes/linux-install-100-zyp.md)]

# [.NET 9](#tab/dotnet9)

SUSE Enterprise Linux 16 is newly supported with .NET. The packages for .NET 9 aren't published yet.

[!INCLUDE [linux-install-package-manager-x64-only](includes/linux-install-package-manager-x64-only.md)]

[!INCLUDE [linux-zyp-install-90](includes/linux-install-90-zyp.md)]

# [.NET 8](#tab/dotnet8)

SUSE Enterprise Linux 16 is newly supported with .NET. The packages for .NET 8 aren't published yet.

[!INCLUDE [linux-install-package-manager-x64-only](includes/linux-install-package-manager-x64-only.md)]

[!INCLUDE [linux-zyp-install-80](includes/linux-install-80-zyp.md)]

---

## SLES 15

For the scripted .NET 11 installation, skip the package repository setup and select the .NET 11 tab.

[!INCLUDE [linux-prep-intro-generic](includes/linux-prep-intro-generic.md)]

```bash
sudo rpm -Uvh https://packages.microsoft.com/config/sles/15/packages-microsoft-prod.rpm
```

Currently, the SLES 15 Microsoft repository setup package installs the `microsoft-prod.repo` file to the wrong directory, preventing zypper from finding the .NET packages. To fix this problem, create a symlink in the correct directory.

```bash
sudo ln -s /etc/yum.repos.d/microsoft-prod.repo /etc/zypp/repos.d/microsoft-prod.repo
```

# [.NET 11](#tab/dotnet11)

[!INCLUDE [linux-install-110-script](includes/linux-install-110-script.md)]

# [.NET 10](#tab/dotnet10)

[!INCLUDE [linux-install-package-manager-x64-arm64](includes/linux-install-package-manager-x64-arm64.md)]

[!INCLUDE [linux-zyp-install-100](includes/linux-install-100-zyp.md)]

# [.NET 9](#tab/dotnet9)

[!INCLUDE [linux-install-package-manager-x64-only](includes/linux-install-package-manager-x64-only.md)]

[!INCLUDE [linux-zyp-install-90](includes/linux-install-90-zyp.md)]

# [.NET 8](#tab/dotnet8)

[!INCLUDE [linux-install-package-manager-x64-only](includes/linux-install-package-manager-x64-only.md)]

[!INCLUDE [linux-zyp-install-80](includes/linux-install-80-zyp.md)]

---

## How to install other versions

[!INCLUDE [package-manager-switcher](./includes/package-manager-heading-hack-pkgname.md)]

## Troubleshoot the package manager

This section provides information on common errors you might get while using the package manager to install .NET.

### Unable to find package

[!INCLUDE [linux-install-package-manager-unsupported-architectures](includes/linux-install-package-manager-unsupported-architectures.md)]

### Failed to fetch

[!INCLUDE [package-manager-failed-to-fetch-rpm](includes/package-manager-failed-to-fetch-rpm.md)]

## Dependencies

When you install with a package manager, these libraries are installed for you. But, if you manually install .NET or you publish a self-contained app, you must make sure these libraries are installed:

- ca-certificates
- glibc
- krb5
- libgcc_s1
- libicu
- libopenssl3
- libstdc++6
- timezone

For .NET 8, `libz1` (zlib) is also required.

Dependencies can be installed with the `zypper install` command. The following snippet demonstrates installing the `krb5` library:

```bash
sudo zypper install krb5
```

For more information about the dependencies, see [Self-contained Linux apps](https://github.com/dotnet/core/blob/main/Documentation/self-contained-linux-apps.md).

## Next steps

- [.NET CLI overview](../tools/index.md)
- [How to enable TAB completion for the .NET CLI](../tools/enable-tab-autocomplete.md)
- [Tutorial: Create a console application with .NET](../tutorials/create-console-app.md)
