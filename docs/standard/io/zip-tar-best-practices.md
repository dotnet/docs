---
title: Best practices for ZIP and TAR archives
description: Learn best practices for working with ZIP and TAR archives in .NET, including API selection, trusted and untrusted extraction patterns, memory management, and platform considerations.
ms.topic: best-practice
ms.date: 04/10/2026
ai-usage: ai-assisted
dev_langs:
  - "csharp"
helpviewer_keywords:
  - "I/O [.NET], compression"
  - "compression"
  - "ZIP"
  - "TAR"
  - "zip bomb"
  - "path traversal"
  - "Zip Slip"
  - "archive security"
---

# Best practices for working with ZIP and TAR archives in .NET

This article covers best practices for working with ZIP and TAR archives in .NET. You'll learn how to choose the right API for your scenario, use the convenience methods effectively for trusted input, and safely handle untrusted archives to protect against common attacks like path traversal and zip bombs.

.NET provides built-in support for two of the most common archive formats:

- **ZIP** (`System.IO.Compression`): An archive format that bundles multiple files and directories into a single file, with optional per-entry compression. .NET reads Stored (uncompressed), Deflate, and Deflate64 entries, but writes only Stored and Deflate entries. The primary types are <xref:System.IO.Compression.ZipArchive?displayProperty=fullName> for reading and writing archives, <xref:System.IO.Compression.ZipFile?displayProperty=fullName> for file-based convenience methods, and <xref:System.IO.Compression.ZipFileExtensions?displayProperty=fullName> for extraction helpers.

- **TAR** (`System.Formats.Tar`): A Unix-origin archive format that stores files, directories, and metadata (permissions, ownership, timestamps) without general-purpose compression. Sparse file representations can omit zero-filled regions, so their expanded size can exceed their stored size. .NET supports the V7, UStar, PAX, and GNU formats. The primary types are <xref:System.Formats.Tar.TarReader?displayProperty=fullName> and <xref:System.Formats.Tar.TarWriter?displayProperty=fullName> for streaming access, and <xref:System.Formats.Tar.TarFile?displayProperty=fullName> for file-based convenience methods. TAR is often combined with a compression layer (for example, <xref:System.IO.Compression.GZipStream?displayProperty=fullName> for `.tar.gz` files).

## Choose the right API

.NET offers two categories of archive APIs. Pick the category that matches your scenario.

- [Convenience APIs (one-shot operations)](#convenience-apis-one-shot-operations)
- [Streaming APIs (entry-by-entry control)](#streaming-apis-entry-by-entry-control)

If you control the archive source (your own build output, known-safe backups), the convenience APIs are the simplest choice. If the archive comes from an external source (user uploads, downloads, network transfers), use the streaming APIs with the safety checks described in this article.

> [!CAUTION]
> ZIP and TAR archives differ significantly in what they store. ZIP primarily transmits files, while TAR transmits a complete filesystem topology, including file types, symbolic links, hard links, permissions, and other metadata. This difference has important security implications: TAR's richer structure gives an adversary more ways to influence how data is represented on disk, well beyond just filenames and file contents. Exercise extra caution when processing untrusted TAR archives.

### Convenience APIs (one-shot operations)

Use these APIs to create or extract an entire archive in a single call. They're ideal for simple, trusted scenarios.

- <xref:System.IO.Compression.ZipFile.CreateFromDirectory*?displayProperty=fullName>
- <xref:System.IO.Compression.ZipFile.ExtractToDirectory*?displayProperty=fullName>
- <xref:System.Formats.Tar.TarFile.CreateFromDirectory*?displayProperty=fullName>
- <xref:System.Formats.Tar.TarFile.ExtractToDirectory*?displayProperty=fullName>

Best for: simple workflows with trusted input, quick scripts, and build tooling.

### Streaming APIs (entry-by-entry control)

Use these APIs for full control over each archive entry. They're essential for large archives or untrusted input.

- **ZIP:** Use <xref:System.IO.Compression.ZipArchive?displayProperty=fullName> to open an archive and iterate, read, or write entries selectively. Use <xref:System.IO.Compression.ZipFileExtensions.ExtractToFile*> to extract individual entries.

- **TAR:** Use <xref:System.Formats.Tar.TarReader?displayProperty=fullName> and <xref:System.Formats.Tar.TarWriter> for sequential entry-by-entry access. Use <xref:System.Formats.Tar.TarEntry.ExtractToFile*?displayProperty=fullName> to extract individual entries.

Best for: large archives, selective extraction, untrusted input, and custom processing.

> [!TIP]
> Import the `System.IO.Compression` namespace to access the extension methods on <xref:System.IO.Compression.ZipArchive> and <xref:System.IO.Compression.ZipArchiveEntry>.

## Work with trusted archives

When the archive source is known and trusted, the [convenience methods](#convenience-apis-one-shot-operations) give you a one-line extraction path:

- <xref:System.IO.Compression.ZipFile.ExtractToDirectory*?displayProperty=nameWithType> and <xref:System.Formats.Tar.TarFile.ExtractToDirectory*?displayProperty=nameWithType> automatically validate entry paths against the specified destination directory boundary. These checks don't guarantee containment on disk: a pre-existing junction or symbolic link in the destination path can redirect writes outside that directory.

- <xref:System.IO.Compression.ZipFile.ExtractToDirectory*?displayProperty=nameWithType> has overloads that default to not overwriting existing files. All <xref:System.Formats.Tar.TarFile.ExtractToDirectory*?displayProperty=nameWithType> overloads require the `overwriteFiles` parameter, so you must always choose explicitly.

- When overwriting is enabled during ZIP extraction, .NET extracts to a temporary file first and only replaces the target after successful extraction. This prevents partial corruption if the extraction fails.

- TAR extraction handles overwriting differently: it deletes the existing file before writing the replacement. If extraction fails after deletion (for example, due to an I/O error or process interruption), the original file is lost and the replacement might be incomplete. Consider backing up critical files before overwriting with TAR extraction.

> [!WARNING]
> Use the `ExtractToDirectory` convenience methods only on trusted inputs. For both ZIP and TAR, their path validation provides only a best-effort attempt to keep extraction within the specified destination directory, not a guarantee. For example, a pre-existing junction or symbolic link in the destination directory or one of its parents can redirect writes even when the validated paths appear to stay within the destination. See [Validate destination paths](#validate-destination-paths) for guidance on a fresh, application-controlled destination.
>
> These helpers also don't enforce size limits, entry count limits, or other policies needed for safe extraction of untrusted archives. To enforce these limits, even for trusted input, use the streaming approach described in [Handle untrusted archives safely](#handle-untrusted-archives-safely). Streaming APIs don't provide a containment guarantee either: you must validate paths yourself and control the destination directory.

## Handle untrusted archives safely

For untrusted input—user uploads, third-party downloads, or network transfers—iterate over entries manually and enforce your own safety checks. The following subsections describe what you need to enforce and why.

- [Enforce size and entry count limits](#enforce-size-and-entry-count-limits)
- [Validate file names](#validate-file-names)
- [Validate destination paths](#validate-destination-paths)
- [Handle symbolic and hard links (TAR)](#handle-symbolic-and-hard-links-tar)
- [Entry permission bits (Unix only)](#entry-permission-bits-unix-only)
- [Complete safe extraction examples](#complete-safe-extraction-examples)

### Enforce size and entry count limits

Neither <xref:System.IO.Compression.ZipArchive> nor <xref:System.Formats.Tar.TarReader> limits the total uncompressed size or the number of entries extracted, and neither do the `ExtractToDirectory` convenience methods. You must enforce these limits yourself.

Before you read or extract entry data, check <xref:System.IO.Compression.ZipArchiveEntry.Length?displayProperty=nameWithType> or <xref:System.Formats.Tar.TarEntry.Length?displayProperty=nameWithType> against your per-entry and cumulative-size limits. The entry data stream doesn't produce more than the declared `Length` bytes, so these checks bound the output size. Use `checked` arithmetic for cumulative sizes and counters so overflow can't bypass your limits.

Also enforce an application-defined maximum directory depth. Size and entry count limits alone don't prevent an archive from creating a deeply nested directory tree.

> [!IMPORTANT]
> A small compressed file can expand to terabytes of data—this is known as a *zip bomb*. Zip bombs come in two forms:
>
> - **Flat (non-recursive):** A single archive contains many entries that each decompress to a large size. DEFLATE achieves ratios up to ~1032×, so 100 KB of compressed data can expand to ~100 MB. Scaling up the entry count or entry size produces terabytes of output in a single extraction pass. These bombs are effective against any zip parser, including .NET.
> - **Recursive (nested):** An archive contains inner archives, each containing more archives, multiplying the expansion at every layer. The classic `42.zip` uses five layers of 16 nested zips to reach 4.5 PB. However, .NET's `ExtractToDirectory` doesn't recursively extract inner archives—it treats them as opaque files—so recursive bombs aren't a concern unless your code opens the extracted archives again.
>
> Always enforce limits on decompressed size and entry count when extracting untrusted archives.

- Enforce per-entry size limits

  :::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="SafeExtractEntry":::

- Track aggregate size and entry count

  :::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="SafeExtractArchive":::

> [!TIP]
> The same approach applies to TAR archives. Since TAR files are read entry-by-entry via <xref:System.Formats.Tar.TarReader.GetNextEntry*>, track both the cumulative data size and entry count as you iterate. In .NET 11, `TarReader` expands supported GNU sparse file entries into their logical contents, including zero-filled regions. A sparse entry's logical size can greatly exceed the archive's size even without an external compression layer. Apply limits to the expanded `Length`, not just the input archive's size.

### Validate file names

Depending on the filesystem, some characters might not be allowed in filenames (or allowed only in certain positions), or have special meaning. Applications should check that the extracted entry names conform to an acceptable pattern.

### Validate destination paths

When you use the streaming APIs, you're responsible for validating every entry's destination path. They perform no path validation at all.

For every entry, resolve the destination to an absolute path and verify it falls within your target directory:

:::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="PathValidation":::

Key points:

- `Path.GetFullPath()` resolves relative segments like `../` into an absolute path.
- The `StartsWith` check ensures the resolved path is still inside the destination.
- The trailing directory separator on `fullDestDir` is critical—without it, a path like `/safe-dir-evil/file` would incorrectly match `/safe-dir`.

> [!NOTE]
> Boundary validation assumes the destination directory itself is a real directory you control. If the destination directory or one of its parents is already a junction or symbolic link, extraction follows that link and writes to the link's target, even when each entry's resolved path still appears to stay within the destination. When handling untrusted archives, extract into a fresh, application-controlled directory rather than a reused or externally writable location.

> [!WARNING]
> The following APIs leave you completely unprotected against path traversal. You must validate paths yourself before calling them.

- <xref:System.IO.Compression.ZipFileExtensions.ExtractToFile*?displayProperty=nameWithType> writes to whatever path you give it—no sanitization, no boundary check.
- <xref:System.IO.Compression.ZipArchiveEntry.Open*?displayProperty=nameWithType> returns a raw `Stream`—the caller decides where to write.
- <xref:System.Formats.Tar.TarEntry.ExtractToFile*?displayProperty=nameWithType> writes to the given path without validating it against any directory boundary.

**Vulnerable pattern—DO NOT USE without validation:**

:::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="VulnerablePattern":::

### Handle symbolic and hard links (TAR)

TAR archives support symbolic links and hard links, which introduce attack vectors beyond basic path traversal:

- **Symlink escape:** A symlink entry points to an arbitrary location (for example, `/etc/`), then a subsequent file entry relative to the symlink directory writes through the link to that external location.
- **Hard link to sensitive file:** A hard link target references a file outside the extraction directory. Because a hard link shares the same inode as the original, any code that later opens the hard link for writing (for example, with `File.Create` or `File.WriteAllText`) modifies the original file's contents.

The safest approach for untrusted archives is to skip link entries entirely:

```csharp
if (entry.EntryType is TarEntryType.SymbolicLink or TarEntryType.HardLink)
    continue; // Skip link entries for untrusted input
```

Path checks alone don't establish that a chain of links stays within the destination on disk. `Path.GetFullPath` normalizes path strings but doesn't resolve symbolic links. Previously extracted links can redirect subsequent entries or link targets outside the destination, even when their normalized paths appear to stay inside it. If you preserve links, account for links in both entry paths and link targets, and prevent other processes from changing the directory tree during extraction.

If your use case requires extracting archives with hard links but you want to avoid hard links on disk, <xref:System.Formats.Tar.TarHardLinkMode.CopyContents?displayProperty=nameWithType> copies the file content instead of creating a hard link. The copy prevents later writes to the extracted file from modifying the original through a shared inode and produces more portable output on Windows. The mode doesn't make an untrusted link target safe to read or replace path and link-target validation or resource limits.

For reference, <xref:System.Formats.Tar.TarFile.ExtractToDirectory*?displayProperty=nameWithType> validates both the entry path and link target path against the destination directory boundary. If either resolves outside, an <xref:System.IO.IOException> is thrown. <xref:System.Formats.Tar.TarEntry.ExtractToFile*?displayProperty=nameWithType> rejects symbolic and hard link entries entirely—it throws <xref:System.InvalidOperationException>.

### Entry permission bits (Unix only)

On Unix-like systems, the convenience APIs apply permission bits from the archive metadata to the extracted file or directory. These permissions might be too broad for the application scenario. In your application, you might want to prevent extraction of files that have executable permissions set. For more information, see the [Unix file permissions](#unix-file-permissions) section of this article.

### Complete safe extraction examples

Combine path traversal validation, size limits, entry count limits, and link handling in a single extraction loop. These examples assume a fresh, application-controlled destination without pre-existing links. Replace the `ValidateName` placeholder with your application's filename policy, and add your directory-depth limit.

- **ZIP**

  The following method demonstrates ZIP extraction with path, size, entry count, and permission checks:

  :::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="SafeExtractZip":::

- **TAR**

  TAR extraction differs from ZIP in several ways: entries are read sequentially (there's no central directory), link entries need explicit handling, and the `DataStream` must be consumed before advancing to the next entry.

  :::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="SafeExtractTar":::

## Memory and performance considerations

Understanding how .NET manages memory for ZIP and TAR operations helps you avoid unexpected issues with large or untrusted archives.

- [ZipArchive memory usage](#ziparchive-memory-usage)
- [TAR streaming model](#tar-streaming-model)
- [Thread safety](#thread-safety)

### ZipArchive memory usage

Don't use <xref:System.IO.Compression.ZipArchiveMode.Update?displayProperty=nameWithType> for large or untrusted archives. When you open a <xref:System.IO.Compression.ZipArchive> in `Update` mode and call <xref:System.IO.Compression.ZipArchiveEntry.Open*> or <xref:System.IO.Compression.ZipArchiveEntry.OpenAsync*> on an entry, its uncompressed data is loaded into a <xref:System.IO.MemoryStream> to support in-place modifications. Accessing entry metadata (such as <xref:System.IO.Compression.ZipArchiveEntry.FullName>, <xref:System.IO.Compression.ZipArchiveEntry.Length>, or <xref:System.IO.Compression.ZipArchiveEntry.ExternalAttributes>) does not trigger decompression. For large or malicious archives, opening entry content streams can cause <xref:System.OutOfMemoryException>. Check <xref:System.IO.Compression.ZipArchiveEntry.Length> before calling <xref:System.IO.Compression.ZipArchiveEntry.Open*> to avoid decompressing unexpectedly large entries.

Additionally, when you open a <xref:System.IO.Compression.ZipArchive> in <xref:System.IO.Compression.ZipArchiveMode.Read?displayProperty=nameWithType> mode with an **unseekable** stream (for example, a network stream), the runtime buffers the entire archive contents in memory to enable seeking through the central directory.

Entry metadata also consumes memory. The runtime materializes the central directory entries when you first access <xref:System.IO.Compression.ZipArchive.Entries?displayProperty=nameWithType>, or when you open an archive in `Update` mode. A check of `Entries.Count` happens after that allocation, so it doesn't prevent memory exhaustion from a large central directory. Bound the input archive size and use process-level resource limits where your application requires a hard memory limit.

**Recommendation:** Only use `Update` mode for archives you trust and know are small enough to fit in memory. <xref:System.IO.Compression.ZipArchiveMode.Read?displayProperty=nameWithType> and <xref:System.IO.Compression.ZipArchiveMode.Create?displayProperty=nameWithType> modes are safer because they stream entry data rather than buffering it entirely in memory. To modify a large archive, open the original in `Read` mode, create a new archive in `Create` mode, and selectively copy entries:

:::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="StreamingApproach":::

### TAR streaming model

<xref:System.Formats.Tar.TarReader?displayProperty=fullName> reads entries one at a time and doesn't buffer the entire archive. However, for unseekable streams, each entry's <xref:System.Formats.Tar.TarEntry.DataStream?displayProperty=nameWithType> is only valid until the next <xref:System.Formats.Tar.TarReader.GetNextEntry*?displayProperty=nameWithType> call. If you need to retain entry data, copy it immediately to a separate <xref:System.IO.MemoryStream> that remains valid after advancing.

> [!WARNING]
> Avoid using <xref:System.Formats.Tar.TarReader.GetNextEntry*?displayProperty=nameWithType> with `copyData: true` on untrusted archives, as it allocates a potentially large amount of memory for the <xref:System.IO.MemoryStream> to hold the entry contents before you can validate `Length`. This risk applies to both seekable and unseekable streams. Pass `copyData: false` and validate the entry size before materializing the contents manually.

:::code language="csharp" source="./snippets/zip-tar-best-practices/csharp/Program.cs" id="TarStreaming":::

### Thread safety

<xref:System.IO.Compression.ZipArchive?displayProperty=fullName>, <xref:System.Formats.Tar.TarReader?displayProperty=fullName>, and <xref:System.Formats.Tar.TarWriter?displayProperty=fullName> are not thread-safe. Don't access an instance from multiple threads concurrently. If you need to read multiple archives in parallel, open a separate instance per thread. For writing, synchronize access externally—multiple writers can't safely target the same archive file concurrently.

## Platform considerations

Archive behavior can vary between Windows and Unix. Keep these differences in mind when writing cross-platform code.

- [Unix file permissions](#unix-file-permissions)
- [Special entry types (TAR)](#special-entry-types-tar)
- [File name sanitization differs by platform](#file-name-sanitization-differs-by-platform)

### Unix file permissions

- **ZIP:** Unix permissions are stored in the upper 16 bits of <xref:System.IO.Compression.ZipArchiveEntry.ExternalAttributes?displayProperty=nameWithType>. When extracting on Unix via `ExtractToDirectory` or `ExtractToFile`, the runtime restores ownership permissions (read/write/execute for user/group/other), subject to the process umask. SetUID, SetGID, and StickyBit are stripped. Permissions are not applied if the upper bits are zero. This happens when the ZIP was created on Windows, because .NET on Windows sets `DefaultFileExternalAttributes` to `0`. On Windows, these attributes are always ignored during extraction.
- **TAR:** The <xref:System.Formats.Tar.TarEntry.Mode?displayProperty=nameWithType> property represents `UnixFileMode` and can store all 12 permission bits (read/write/execute for user/group/other, plus SetUID, SetGID, and StickyBit). When extracting on Unix via `ExtractToDirectory` or `ExtractToFile`, the runtime applies only the 9 ownership bits (rwx for user/group/other), subject to the process umask. SetUID, SetGID, and StickyBit are stripped for security.

When processing untrusted archives, be aware that extracted files might have executable permissions set by the archive author. Untrusted archives could contain malicious executable files. Since <xref:System.IO.Compression.ZipArchiveEntry.ExternalAttributes?displayProperty=nameWithType> and <xref:System.Formats.Tar.TarEntry.Mode?displayProperty=nameWithType> are writable, you can modify them before extraction:

```csharp
foreach (ZipArchiveEntry entry in archive.Entries)
{
    // Unset the external attributes to force extraction with default Unix permission bits.
    entry.ExternalAttributes = 0;

    // .. other validation omitted for brevity

    Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
    entry.ExtractToFile(destPath, overwrite: false);
}
```

```csharp

const UnixFileMode PermittedFileModes =
    UnixFileMode.UserRead | UnixFileMode.UserWrite |
    UnixFileMode.GroupRead |
    UnixFileMode.OtherRead;

const UnixFileMode PermittedDirectoryModes =
    PermittedFileModes |
    UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;

while ((entry = reader.GetNextEntry()) is not null)
{
    if (entry.EntryType == TarEntryType.Directory)
    {
        entry.Mode &= PermittedDirectoryModes;
    }
    else
    {
        entry.Mode &= PermittedFileModes;
    }
}
```

### Special entry types (TAR)

Block devices, character devices, and FIFOs can only be created on Unix. Extracting these on Windows throws an exception. Elevated privileges are required to create block and character device entries.

For untrusted TAR archives, allow only the entry types your application needs, such as regular files and directories. Skip or reject device and FIFO entries rather than relying on platform restrictions or the current process's privileges.

### File name sanitization differs by platform

On Windows, when using `ExtractToDirectory`, the runtime replaces control characters and `"*:<>?|` with underscores in entry names. On Unix, only null characters are replaced. Archive entries with names like `file:name.txt` are renamed to `file_name.txt` on Windows but extracted as-is on Unix. The per-entry APIs (`Open()`, `ExtractToFile()`) do not perform any name sanitization, so when using them with entry names from untrusted archives, validate the name and path before extracting (as shown in the [Validate destination paths](#validate-destination-paths) section).

## Data integrity

ZIP and TAR archives use different integrity checks. ZIP stores CRC-32 values for entry data. TAR stores a header checksum for each entry header.

Starting with .NET 11, the runtime validates ZIP CRC-32 values automatically when reading ZIP entries. When you read an entry's data stream to completion, the runtime compares the computed CRC-32 value of the decompressed data against the value stored in the archive. If the values don't match, an <xref:System.IO.InvalidDataException> is thrown. Starting with .NET 11, the runtime also validates TAR header checksums when reading TAR entry headers.

> [!NOTE]
> In versions earlier than .NET 11, the runtime didn't validate ZIP CRC-32 values on read. The runtime computed CRC-32 values when writing ZIP entries for storage in the archive, but didn't verify them during extraction. If you target a runtime earlier than .NET 11, corrupt or tampered ZIP entries might be accepted silently.
>
> Neither ZIP CRC-32 values nor TAR header checksums authenticate archive contents. An attacker can modify an archive and recalculate its checksums. To verify authenticity, validate a cryptographic signature or compare a cryptographic hash obtained through a trusted, out-of-band channel before you process the archive. A hash supplied alongside an untrusted archive through the same untrusted channel doesn't establish authenticity.

## Untrusted metadata

Treat all archive-supplied metadata as untrusted, including entry sizes, names, types, permissions, ownership, and timestamps. Apply your application's policy before you use metadata to create files, display information, or make trust decisions.

### ZIP comments and extra fields

- **Archive and entry comments** are arbitrary strings. If your application displays or processes comments, sanitize them appropriately.
- **Extra fields** are binary key-value pairs attached to each entry. The runtime preserves unknown extra fields and trailing data when reading and writing archives in <xref:System.IO.Compression.ZipArchiveMode.Update?displayProperty=nameWithType> mode and round-trips them as-is. If your application reads or interprets extra fields, validate their contents.
- **Entry name encoding:** By default, when you write an archive, the runtime uses ASCII for entry names that contain only ASCII printable characters (32-126) and UTF-8 (with the language encoding flag set) for names that contain other characters. When you read an archive without a custom encoding, entries with or without the language encoding flag are decoded as UTF-8 (which also correctly decodes ASCII). The `entryNameEncoding` parameter on <xref:System.IO.Compression.ZipArchive> overrides the read encoding only for entries without the UTF-8 language encoding flag. Entries with that flag always use UTF-8. Validate the decoded names rather than assuming a custom encoding applies to every entry.

### TAR extended attributes and link names

- **PAX extended attributes** (<xref:System.Formats.Tar.PaxTarEntry.ExtendedAttributes?displayProperty=nameWithType>) are an arbitrary, archive-supplied set of key-value strings. A PAX entry can carry many attributes, and individual values can be large. The format also uses these attributes to override standard header fields such as the entry path, link name, and size. Treat them as untrusted input: if your application reads or acts on extended attributes, validate their contents and set limits on how many you process and how large they can be.
- **Link names** (<xref:System.Formats.Tar.TarEntry.LinkName?displayProperty=nameWithType>) on symbolic-link and hard-link entries are archive-supplied paths. Validate them the same way you validate entry names—see [Handle symbolic and hard links (TAR)](#handle-symbolic-and-hard-links-tar).

## Create archives from trusted sources

Archive creation also crosses a filesystem trust boundary. Control the source directory and its contents, not just the output archive path.

- **ZIP:** `ZipFile.CreateFromDirectory` follows symbolic links in the source tree and archives their targets as regular files or directories. A link can cause the archive to include data outside the intended source directory. ZIP extraction in .NET doesn't recreate symbolic or hard links from ZIP link metadata.
- **TAR:** `TarFile.CreateFromDirectory` preserves supported symbolic and hard links as link entries. Review those links before you distribute the archive, and apply the link policy described in [Handle symbolic and hard links (TAR)](#handle-symbolic-and-hard-links-tar) when you extract it.

## Encryption considerations (.NET 11+)

.NET 11 adds support for reading and writing encrypted ZIP archives. The following subsections explain how to choose an encryption method, read encrypted entries, and use encrypted archives with the convenience APIs.

- [Choose AES-256 for new archives](#choose-aes-256-for-new-archives)
- [Read encrypted entries](#read-encrypted-entries)
- [Convenience methods with encryption](#convenience-methods-with-encryption)

> [!NOTE]
> ZIP encryption support (ZipCrypto and WinZip AES) is new in .NET 11.

The `ZipEncryptionMethod` enum specifies the encryption method:

| Value | Description |
|-------|-------------|
| `None` | No encryption. |
| `ZipCrypto` | Legacy ZIP encryption. Use only for backward compatibility—vulnerable to known-plaintext attacks. |
| `Aes128` | WinZip AES-128. |
| `Aes192` | WinZip AES-192. |
| `Aes256` | WinZip AES-256. **Recommended**—strongest available option. |
| `Unknown` | Returned when the entry uses an encryption method that .NET does not support. |

### Choose AES-256 for new archives

When creating encrypted entries, always prefer `Aes256`. `ZipCrypto` is a legacy method with known cryptographic weaknesses and shouldn't be relied upon for security—use it only when interoperating with tools that don't support WinZip AES.

```csharp
string password = "your-password-here";

// ⚠️ Weak encryption — use only for backward compatibility
archive.CreateEntry("file.txt", password, ZipEncryptionMethod.ZipCrypto);

// ✅ Prefer AES-256
archive.CreateEntry("file.txt", password, ZipEncryptionMethod.Aes256);
```

### Read encrypted entries

Use `ZipArchiveEntry.EncryptionMethod` to check the encryption method, and provide a password to `Open`:

```csharp
using ZipArchive archive = ZipFile.OpenRead("encrypted.zip");

foreach (ZipArchiveEntry entry in archive.Entries)
{
    if (entry.EncryptionMethod == ZipEncryptionMethod.Unknown)
    {
        // Unsupported encryption method, skip this entry
        continue;
    }

    using Stream stream = entry.Open("myPassword");
    // ... read the decrypted data
}
```

> [!IMPORTANT]
> <xref:System.IO.Compression.ZipArchive> doesn't guarantee the integrity of an archive or its entries. If your application requires integrity guarantees, establish them through a separate trusted channel before extraction.
>
> The runtime doesn't guarantee that the hash-based message authentication code (HMAC) embedded in a WinZip AES entry will be validated. For example, validation might not run if you don't read the data stream to the end or if the input is malformed. Read the stream to the end to allow validation to run, but don't treat that step as an integrity guarantee. The runtime can return all entry data to your application before validation completes.

Attempting to open an entry that uses an unsupported encryption method (`ZipEncryptionMethod.Unknown`) throws <xref:System.NotSupportedException>.

### Convenience methods with encryption

New option types let you pass a password and encryption method to the convenience APIs:

```csharp
// Extract an encrypted archive
ZipFile.ExtractToDirectory("encrypted.zip", destDir, new ZipExtractionOptions
{
    Password = "myPassword".AsMemory(),
    OverwriteFiles = false
});

// Create an encrypted archive
ZipFile.CreateFromDirectory(sourceDir, "encrypted.zip", new ZipFileCreationOptions
{
    Password = "myPassword".AsMemory(),
    EncryptionMethod = ZipEncryptionMethod.Aes256,
    CompressionLevel = CompressionLevel.Optimal
});
```

## Best practices checklist

Before you deploy code that handles archives from untrusted sources, review the following nonexhaustive checklist. Your application's requirements and threat model might call for additional safeguards.

- **Manual iteration:** Don't use `ExtractToDirectory` for untrusted input—iterate entries manually to enforce all limits.
- **Path traversal:** Validate all destination paths with `Path.GetFullPath()` + `StartsWith()`.
- **Special characters in names:** Validate that entry names conform to the application-defined policy.
- **Decompression bombs:** Enforce limits on decompressed size (per-entry and total) and entry count.
- **Directory depth:** Limit the depth of the extracted directory tree.
- **Symlink/hardlink attacks (TAR):** Skip link entries entirely, or validate entry paths and link targets against the filesystem, including previously extracted links. Path normalization alone isn't sufficient.
- **Entry types (TAR):** Allow only the types your application needs. Skip or reject devices and FIFOs for untrusted input.
- **Unix permissions:** Validate each entry's permission bits. Skip entries with too broad permissions or mask/modify the unwanted permission bits before extraction.
- **Memory limits:** Avoid <xref:System.IO.Compression.ZipArchiveMode.Update?displayProperty=nameWithType> for large untrusted archives. Avoid <xref:System.IO.Compression.ZipArchiveMode.Read?displayProperty=nameWithType> mode with unseekable streams from untrusted sources.
- **Thread safety:** Don't share <xref:System.IO.Compression.ZipArchive>, <xref:System.Formats.Tar.TarReader?displayProperty=fullName>, or <xref:System.Formats.Tar.TarWriter?displayProperty=fullName> instances across threads.
- **Untrusted metadata:** Treat all archive-supplied metadata as untrusted input, including names, sizes, types, permissions, ownership, timestamps, comments, ZIP extra fields, and TAR PAX extended attributes. Validate metadata and set limits before display or processing.
- **Authenticity:** When required, verify a signature or a hash obtained through a trusted, out-of-band channel. Archive checksums don't prevent deliberate tampering.
- **Overwrite behavior:** Default to `overwrite: false`.
- **Resource disposal:** Always dispose <xref:System.IO.Compression.ZipArchive?displayProperty=fullName>, <xref:System.Formats.Tar.TarReader>, <xref:System.Formats.Tar.TarWriter>, and their streams.

## Related content

- <xref:System.IO.Compression>
- <xref:System.Formats.Tar>
- <xref:System.IO.Compression.ZipFile>
- <xref:System.Formats.Tar.TarFile>
