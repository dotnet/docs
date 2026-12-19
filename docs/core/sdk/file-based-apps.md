---
title: File-based apps
description: Learn how to create, build, and run C# applications from a single file without a project file.
ms.date: 12/18/2026
ai-usage: ai-assisted
---
# File-based apps

**This article applies to:** ✔️ .NET 10 SDK and later versions

File-based apps let you build, run, and publish .NET applications from a single C# file without creating a traditional project file. They offer a lightweight alternative to traditional .NET projects. This approach simplifies development for scripts, utilities, and small applications. The .NET SDK automatically generates the necessary project configuration based on the directives in your source file.

Key benefits include:

- Reduced boilerplate for simple applications.
- Self-contained source files with embedded configuration.
- Native AOT publishing enabled by default.
- Automatic packaging as .NET tools.

In this article, learn how to create, configure, and work with file-based apps effectively.

## Supported directives

File-based apps use directives prefixed with `#:` to configure the build and run the application. Supported directives are: `#:include`, `#:package`, `#:project`, `#:property`, `#:ref`, and `#:sdk`. Place these directives at the top of the C# file.

### `#:include`

> [!NOTE]
> This directive is available in .NET 11 and .NET SDK 10.0.300 and later.

Includes another file in the file-based app.

The SDK maps included files to item types based on file extension:

- `*.cs` to `Compile`
- `*.resx` to `EmbeddedResource`
- `*.json` to `None`
- `*.razor` to `Content`
- `*.dll` to `Reference`

The compiler includes `.cs` files as part of app compilation. These files can add types, methods, namespaces, and other declarations, but they cannot add top-level statements.

```csharp
#:include helpers.cs
#:include models/customer.cs
#:include shared/**/*.cs
#:include $(MSBuildProjectName).*.cs
```

The `#:include` directive supports literal paths, glob patterns, and MSBuild properties. When you use glob patterns, file-based app build caching is currently disabled. For more information about available properties, see [MSBuild reserved and well-known properties](/visualstudio/msbuild/msbuild-reserved-and-well-known-properties).

> [!NOTE]
> Referencing a compiled DLL with `#:include` is available in .NET 11 and later.

You can also use `#:include` to reference a compiled DLL directly, without a feature flag:

```csharp
#:include ./libs/MyLibrary.dll
```

`#:sdk`, `#:property`, and `#:package` directives can appear as duplicates across included files as long as their values match. This support enables self-contained library files that declare their own dependencies without conflicting when multiple entry points include them.

### `#:package`

Adds a NuGet package reference to your application.

```csharp
#:package Newtonsoft.Json
#:package Serilog@3.1.1
#:package Spectre.Console@*
```

> [!NOTE]
> Omitting the version number after the package name currently only works when you use central package management with a `Directory.Packages.props` file. Otherwise, specify the version number explicitly, or add `@*` after the package name to use the latest version.

### `#:project`

References another project file or directory that contains a project file.

```csharp
#:project ../SharedLibrary/SharedLibrary.csproj
```

### `#:ref`

> [!NOTE]
> This directive is available in .NET 11 and later.

References another file-based app or library:

```csharp
#:ref ./library.cs
```

Unlike `#:include`, which adds source files to the same compilation, `#:ref` builds the referenced file separately and adds a project reference to it. If the referenced file defines a library without an entry point, add `#:property OutputType=Library` to that file.

### `#:property`

Sets an MSBuild property value.

```csharp
#:property TargetFramework=net10.0
#:property PublishAot=false
```

Starting with .NET 11, you can quote property values that contain spaces:

```csharp
#:property AssemblyTitle="Contoso Directive Demo"
```

#### Conditional property values

Property directives support MSBuild properties and expressions, so you can set conditional property values based on environment variables or other MSBuild properties. Use this capability to read environment variables with sensible defaults, or to set different MSBuild property values based on conditions.

**Use environment variables with defaults:**

```csharp
#:property LogLevel=$([MSBuild]::ValueOrDefault('$(LOG_LEVEL)', 'Information'))
```

The `ValueOrDefault` function provides a default value when an environment variable isn't set. Alternatively, you can reference environment variables directly using `$(VARIABLE_NAME)` syntax, but this doesn't provide a fallback value if the variable is missing.

**Use conditional expressions:**

```csharp
#:property EnableLogging=$([System.Convert]::ToBoolean($([MSBuild]::ValueOrDefault('$(ENABLE_LOGGING)', 'true'))))
```

For more information about MSBuild property functions, see [Property functions](/visualstudio/msbuild/property-functions).

### `#:sdk`

Specifies the SDK to use. Defaults to `Microsoft.NET.Sdk`.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:sdk Aspire.AppHost.Sdk@13.0.2
```

### Item metadata

Starting with .NET 11, `#:package`, `#:project`, and `#:ref` directives accept MSBuild item metadata as trailing `Name=Value` pairs. Separate multiple pairs with spaces, and quote values that contain spaces. For example, the following directives specify the `Aliases` metadata for each reference:

```csharp
#:package System.CommandLine@2.0.1 Aliases=CommandLine
#:project ../SharedLibrary/SharedLibrary.csproj Aliases=Shared
#:ref ./library.cs Aliases=Library
```

In C#, use an [`extern alias`](../../csharp/language-reference/keywords/extern-alias.md) declaration to access a reference with an alias. For more information about package reference metadata, see [PackageReference in project files](/nuget/consume-packages/package-references-in-project-files). For project reference metadata, see [ProjectReference items](/visualstudio/msbuild/common-msbuild-project-items#projectreference).

## CLI commands

The .NET CLI provides full support for file-based apps through familiar commands.

### Run applications

Run a file-based app by using the `dotnet run` command with the `--file` option:

```dotnetcli
dotnet run --file file.cs
```

Or use the `dotnet run` command followed by the name of the file:

```dotnetcli
dotnet run file.cs
```

> [!NOTE]
> When a project file exists in the current working directory, `dotnet run file.cs` without the `--file` option runs that project and passes `file.cs` as an argument to the target app to preserve backwards compatibility.

Or use the shorthand syntax:

```dotnetcli
dotnet file.cs
```

#### Pass arguments

Pass arguments to your application by placing them after `--`:

```dotnetcli
dotnet run file.cs -- arg1 arg2
```

#### Pipe code from stdin

Pipe C# code directly to `dotnet run` by using standard input with the `-` argument. The `-` argument indicates that `dotnet run` reads the code from standard input instead of a file. With the `-` argument, `dotnet run` doesn't search the current working directory for other files, such as launch profiles. The current directory is still the working directory to build and run the program.

**PowerShell:**

```powershell
'Console.WriteLine("hello from stdin!");' | dotnet run -
```

**Bash:**

```bash
echo 'Console.WriteLine("hello from stdin!");' | dotnet run -
```

This approach is useful for quick testing, running one-off commands, or integrating with shell scripts that generate C# code dynamically.

### Build applications

Compile your file-based app by using the `dotnet build` command:

```dotnetcli
dotnet build file.cs
```

The SDK generates a virtual project and builds your application. By default, the build output goes to a per-user directory under `<base>/dotnet/runfile/<appname>-<appfilesha>/bin/<configuration>/`. On Windows, `<base>` is the current user's temporary directory (`Path.GetTempPath()`). On other operating systems, it's the local application data directory (`Environment.SpecialFolder.LocalApplicationData`), for example, `~/Library/Application Support` on macOS.

Use the `--output` option with the `dotnet build` command to specify a different path. To define a new default output path, set the `OutputPath` property at the top of your file by using the directive: `#:property OutputPath=./output`.

### Clean build outputs

Remove build artifacts by using the `dotnet clean` command:

```dotnetcli
dotnet clean file.cs
```

Delete cache for file-based apps in a directory:

```dotnetcli
dotnet clean file-based-apps
```

Use the `--days` option with the preceding command to specify how many days an artifact folder needs to be unused before removal. The default number of days is 30.

### Publish applications

File-based apps enable native AOT publishing by default, producing optimized, self-contained executables. Disable this feature by adding `#:property PublishAot=false` at the top of your file.

Use the `dotnet publish` command to create an independent executable:

```dotnetcli
dotnet publish file.cs
```

The default location of the executable is an `artifacts` directory next to the `.cs` file, with a subdirectory named after the application. Use the `--output` option with the `dotnet publish` command to specify a different path.

### Package as tool

Package your file-based app as a .NET tool by using the `dotnet pack` command:

```dotnetcli
dotnet pack file.cs
```

File-based apps set `PackAsTool=true` by default. Disable this setting by adding `#:property PackAsTool=false` at the top of your file.

### Convert to project

Convert your file-based app to a traditional project by using the `dotnet project convert` command:

```dotnetcli
dotnet project convert file.cs
```

This command makes a copy of the `.cs` file and creates a `.csproj` file with equivalent SDK items, properties, and package references based on the original file's `#:` directives.  Both files are placed in a directory named for the application next to the original `.cs` file, which is left untouched.

### Restore dependencies

Restore NuGet packages referenced in your file by using the `dotnet restore` command:

```dotnetcli
dotnet restore file.cs
```

By default, restore runs implicitly when you build or run your application. However, you can pass `--no-restore` to both the `dotnet build` and `dotnet run` commands to build or run without implicitly restoring.

### Manage references

Starting with .NET 11, use `dotnet reference` to manage references to project files and other file-based apps. Specify the app to update with `--file`:

```dotnetcli
dotnet reference add --file app.cs ../SharedLibrary/SharedLibrary.csproj library.cs
dotnet reference list --file app.cs
dotnet reference remove --file app.cs ../SharedLibrary/SharedLibrary.csproj library.cs
```

The `add` command adds a `#:project` directive for a project or a `#:ref` directive for a file-based app. The `remove` command removes the corresponding directive.

Use `dotnet package` to manage NuGet package references, and `dotnet nuget why` to inspect why a package is in the dependency graph:

```dotnetcli
dotnet package add System.CommandLine@2.0.1 --file app.cs
dotnet package list --file app.cs
dotnet package update System.CommandLine --file app.cs
dotnet nuget why app.cs System.CommandLine
dotnet package remove System.CommandLine --file app.cs
```

### Format code

Starting with .NET 11, use `dotnet format` to format a file-based app:

```dotnetcli
dotnet format app.cs
```

## Default included items

File-based apps automatically include specific file types for compilation and packaging.

By default, the single C# file is included.

Different SDKs include other file types:

- `Microsoft.NET.Sdk.Web` includes `*.json` configuration files.
- Non-default SDKs include ResX resource files.

## Native AOT publishing

File-based apps enable native ahead-of-time (AOT) compilation by default. This feature produces optimized, self-contained executables with faster startup and a smaller memory footprint.

The `PublishAot` setting also affects builds, including builds initiated by `dotnet run`. If you target a framework that doesn't support Native AOT, such as UWP (`uap`), the build reports `NETSDK1207`. To disable Native AOT, add the following directive at the top of your file:

```csharp
#:property PublishAot=false
```

Disabling Native AOT resolves that error, but doesn't guarantee that the target framework supports file-based apps or that the app can run.

For more information about native AOT, see [Native AOT deployment](../deploying/native-aot/index.md).

### Reuse Native AOT build outputs

> [!NOTE]
> This behavior is available in .NET 11 and later.

The native AOT command-line path can reuse existing build outputs when it runs an unchanged file-based app. Supported cached launches include `dotnet run --file app.cs`, `dotnet run app.cs`, and `dotnet app.cs`. If the cached output doesn't match the current command arguments, the CLI falls back to the managed path.

When a repository enables the SDK artifacts layout, file-based app outputs are placed under that repository's artifacts directory instead of the default per-user cache.

## User secrets

File-based apps generate a stable user secrets ID based on a hash of the full file path. This ID lets you store sensitive configuration separately from your source code.

Access user secrets the same way as traditional projects:

```dotnetcli
dotnet user-secrets set "ApiKey" "your-secret-value" --file file.cs
```

List user secrets for file-based apps:

```dotnetcli
dotnet user-secrets list --file file.cs
```

The `dotnet user-secrets list` command prints the value of your secrets. Don't put this command in scripts that run in public contexts.

For more information, see [Safe storage of app secrets in development](/aspnet/core/security/app-secrets).

## Launch profiles

File-based apps support launch profiles for configuring how the application runs during development. Instead of placing launch profiles in `Properties/launchSettings.json`, file-based apps can use a flat launch settings file named `[ApplicationName].run.json` in the same directory as the source file.

For the general profile format and properties that `dotnet run` supports, see [Launch profiles](../tools/dotnet-run.md#launch-profiles).

### Flat launch settings file

Create a launch settings file named after your application. For example, if your file-based app is `app.cs`, create `app.run.json` in the same directory:

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:5001;http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

### Multiple file-based apps

When you have multiple file-based apps in the same directory, each app can have its own launch settings file:

```Directory
📁 myapps/
├── foo.cs
├── foo.run.json
├── bar.cs
└── bar.run.json
```

### Profile selection

The .NET CLI selects launch profiles using the following priority:

1. The profile specified by the `--launch-profile` option.
1. The profile specified by the `DOTNET_LAUNCH_PROFILE` environment variable.
1. The first profile defined in the launch settings file.

To run with a specific profile:

```dotnetcli
dotnet run app.cs --launch-profile https
```

### Traditional launch settings

File-based apps also support the traditional `Properties/launchSettings.json` file. If both files exist, the traditional location takes priority. If both files are present, the .NET CLI logs a warning to clarify which file is used.

## Shell execution

Enable direct execution of file-based apps on Unix-like systems by using a shebang line and executable permissions.

Add a shebang at the top of your file:

```csharp
#!/usr/bin/env -S dotnet --
#:package Spectre.Console

using Spectre.Console;

AnsiConsole.MarkupLine("[green]Hello, World![/]");
```

Make the file executable:

```bash
chmod +x file.cs
```

Run directly:

```bash
./file.cs
```

> [!NOTE]
> Use `LF` line endings instead of `CRLF` when you add a shebang. Don't include a BOM in the file.

To prevent `dotnet` from consuming arguments that match its own parameters (such as `--help`), the shebang uses `--` as a separator. The `--` separator tells `dotnet` to forward all subsequent command-line arguments directly to your app. The `-S` flag lets `env` split the remaining text into separate arguments so you can include `--` in the shebang.

> [!NOTE]
> If `-S` isn't supported on your system, use `#!/usr/bin/env dotnet` instead. With this shebang, `dotnet` might consume arguments that match its own CLI parameters.

## Implicit build files

File-based apps respect MSBuild and NuGet configuration files in the same directory or parent directories. These files affect how the SDK builds your application. Be mindful of these files when organizing your file-based apps.

### `Directory.Build.props`

Defines MSBuild properties that apply to all projects in a directory tree. File-based apps inherit these properties.

### `Directory.Build.targets`

Defines MSBuild targets and custom build logic. File-based apps execute these targets during build.

### `Directory.Packages.props`

Enables central package management for NuGet dependencies. File-based apps can use centrally managed package versions.

### `nuget.config`

Configures NuGet package sources and settings. File-based apps use these configurations when restoring packages.

### `global.json`

Specifies the .NET SDK version to use. File-based apps respect this version selection.

## Build caching

The .NET SDK caches build outputs to improve performance on subsequent invocations of `dotnet run`. This caching system is unique to file-based apps.

### Cache behavior

The SDK caches build outputs based on:

- Source file content.
- Directive configuration.
- SDK version.
- Implicit build file existence and content.

Caching improves build performance but can cause confusion when:

- Changes to implicit build files don't trigger rebuilds.
- Moving files to different directories doesn't invalidate cache.

> [!NOTE]
> Concurrent invocations of a file-based app (for example, running more than one instance of the same file-based app in parallel) can cause errors due to contention over the build output files. To avoid this, first build the file-based app via `dotnet build file.cs` before starting the concurrent instances via `dotnet run file.cs --no-build`.

### Workarounds

- Clear cache artifacts for file-based apps by using the following command:

  ```dotnetcli
  dotnet clean file-based-apps
  ```

- Force a clean build to bypass cache:

  ```dotnetcli
  dotnet clean file.cs
  dotnet build file.cs
  ```

## Folder layout recommendations

Organize your file-based apps carefully to avoid conflicts with traditional projects and implicit build files.

### Avoid project file cones

Don't place file-based apps within the directory structure of a `.csproj` project. The project file's implicit build files and settings can interfere with your file-based app.

❌ **Not recommended:**

```Directory
📁 MyProject/
├── MyProject.csproj
├── Program.cs
└──📁 scripts/
    └── utility.cs  // File-based app - bad location
```

✅ **Recommended:**

```Directory
📁 MyProject/
├── MyProject.csproj
└── Program.cs
📁 scripts/
└── utility.cs  // File-based app - good location
```

### Be mindful of implicit files

Implicit build files in parent directories affect all file-based apps in subdirectories. Create isolated directories for file-based apps when you need different build configurations.

❌ **Not recommended:**

```Directory
📁 repo/
├── Directory.Build.props  // Affects everything below
├── app1.cs
└── app2.cs
```

✅ **Recommended:**

```Directory
📁 repo/
├── Directory.Build.props
├──📁 projects/
│   └── MyProject.csproj
└──📁 scripts/
    ├── Directory.Build.props  // Isolated configuration
    ├── app1.cs
    └── app2.cs
```

## See also

- [.NET SDK overview](../sdk.md)
- [dotnet run command](../tools/dotnet-run.md)
- [dotnet build command](../tools/dotnet-build.md)
- [Native AOT deployment](../deploying/native-aot/index.md)
