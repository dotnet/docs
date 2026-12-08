---
title: December 2026 cumulative update
description: Learn about the improvements in the .NET Framework December 2026 cumulative update.
ms.date: 12/08/2026
ai-usage: ai-generated
---
# December 2026 cumulative update

_Released December 8, 2026_

## Summary of what's new in this release

- [Security improvements](#security-improvements)
- [Quality and reliability improvements](#quality-and-reliability-improvements)

### Security improvements

#### CVE-2026-142748 – Remote Code Execution vulnerability

This security update addresses a remote code execution vulnerability detailed in [CVE-2026-142748](https://msrc.microsoft.com/update-guide/vulnerability/CVE-2026-142748).

### Quality and reliability improvements

#### .NET Runtime

Addresses an issue with Canadian time zone settings where the wrong daylight saving time rule caused the inaccurate UTC offset for the first hour of January 1, 2027. (*Applies to: .NET Framework 3.5, 4.6.2, 4.7, 4.7.1, 4.7.2, 4.8, 4.8.1*)

## Summary tables

The following table outlines the updates in this release.

| Product version | Cumulative update |
| --- | --- |
| **Windows 11, version 26H2** | |
| .NET Framework 3.5, 4.8.1 | [5137299](https://support.microsoft.com/kb/5137299) |
| **Windows 11, version 26H1** | |
| .NET Framework 4.8.1 | [5137297](https://support.microsoft.com/kb/5137297) |
| **Windows 11, version 25H2** | |
| .NET Framework 3.5, 4.8.1 | [5137282](https://support.microsoft.com/kb/5137282) |
| **Windows 11, version 24H2** | |
| .NET Framework 3.5, 4.8.1 | [5137282](https://support.microsoft.com/kb/5137282) |
| **Windows Server 2025** | |
| .NET Framework 3.5, 4.8.1 | [5137282](https://support.microsoft.com/kb/5137282) |
| **Windows Server 2022** | **[5139776](https://support.microsoft.com/kb/5139776)**|
| .NET Framework 3.5, 4.8 | [5137287](https://support.microsoft.com/kb/5137287) |
| .NET Framework 3.5, 4.8.1 | [5137284](https://support.microsoft.com/kb/5137284) |
| **Windows 10, version 22H2** | **[5139773](https://support.microsoft.com/kb/5139773)**|
| .NET Framework 3.5, 4.8 | [5137288](https://support.microsoft.com/kb/5137288) |
| .NET Framework 3.5, 4.8.1 | [5137285](https://support.microsoft.com/kb/5137285) |
| **Windows 10, version 21H2** | **[5139806](https://support.microsoft.com/kb/5139806)**|
| .NET Framework 3.5, 4.8 | [5137288](https://support.microsoft.com/kb/5137288) |
| .NET Framework 3.5, 4.8.1 | [5137285](https://support.microsoft.com/kb/5137285) |
| **Windows 10 1809 and Windows Server 2019** | **[5139772](https://support.microsoft.com/kb/5139772)**|
| .NET Framework 3.5, 4.7.2 | [5137290](https://support.microsoft.com/kb/5137290) |
| .NET Framework 3.5, 4.8 | [5137289](https://support.microsoft.com/kb/5137289) |
| **Windows 10 1607 and Windows Server 2016** | |
| .NET Framework 3.5, 4.6.2, 4.7, 4.7.1, 4.7.2 | [5134786](https://support.microsoft.com/kb/5134786) |
| .NET Framework 4.8 | [5137295](https://support.microsoft.com/kb/5137295) |

The operating system rows list a KB that's used for update-offering purposes. When the operating system KB is offered, the applicability logic determines the specific .NET Framework updates that will be installed. Updates for individual .NET Framework versions are installed based on the version of .NET Framework that's already present on the device. Because of this, the operating system KB is not expected to be listed as an installed update on the device. The expected updates to be installed are the .NET Framework specific version updates listed in the preceding table.

This update installs the complete .NET Framework 3.5 product for Windows 11, version 26H1 (build version 28000) and newer. Unlike traditional cumulative updates that patch individual components, this update delivers the full .NET Framework 3.5 product as a standalone installer. It replaces any previously installed version.

| Product version | .NET Framework 3.5 product update |
| --- | --- |
| .NET Framework 3.5 | [5138063](https://support.microsoft.com/kb/5138063) |
