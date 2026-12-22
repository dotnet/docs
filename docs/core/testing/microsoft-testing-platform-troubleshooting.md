---
title: Microsoft.Testing.Platform (MTP) troubleshooting
description: Troubleshoot MTP issues, exit codes, and known problems.
author: Evangelink
ms.author: amauryleve
ms.date: 12/22/2026
ai-usage: ai-assisted
---

# Microsoft.Testing.Platform (MTP) troubleshooting

This article contains troubleshooting guidance for MTP.

## `dotnet test` reports `No test projects were found`

When `dotnet test` runs in MTP mode against a solution or project, it evaluates the projects and uses [`IsTestingPlatformApplication`](../project-sdk/msbuild-props.md#istestingplatformapplication) to identify MTP test applications. Test framework and platform packages normally set this property through NuGet MSBuild imports.

An implicit restore makes the package imports available. However, in a multi-stage container build, `dotnet test` can report `No test projects were found` when both of the following conditions apply:

- The test stage uses `--no-restore` or `--no-build`, which implies `--no-restore`.
- The test stage doesn't contain the restore-generated project state in the `obj` folder, or the complete [global packages folder](/nuget/consume-packages/managing-the-global-packages-and-cache-folders) that the restore stage used.

Without the package imports, `IsTestingPlatformApplication` can evaluate to an empty value, so `dotnet test` doesn't classify the project as an MTP test application. This issue isn't specific to MSTest.

To resolve the issue, use one of the following approaches:

- Restore the project in the test stage before you run `dotnet test`.
- Copy or preserve the restore-generated `obj` folder and the complete global packages folder from the restore stage. The `obj` folder includes files such as `project.assets.json`, `*.nuget.g.props`, and `*.nuget.g.targets`. If you set `NUGET_PACKAGES` or `RestorePackagesPath`, preserve the global packages folder at that configured location.
- If the test stage contains already-built test applications but not the project restore state, use [`dotnet test --test-modules <EXPRESSION>`](../tools/dotnet-test-mtp.md#options). This option selects built test modules without project evaluation.

## Missing or incompatible apphost

The apphost is the native executable that launches a .NET test application. It's specific to the operating system and architecture it targets. If you copy test outputs to another operating system, the apphost might be missing or incompatible, even when the managed assemblies are portable.

To run portable, framework-dependent test applications without rebuilding, copy the complete build output folders, including the `.runtimeconfig.json` and `.deps.json` files, dependencies, and content. Install a compatible .NET runtime on each runner and [select MTP in `global.json`](unit-testing-with-dotnet-test.md#mtp-mode-of-dotnet-test). Then choose one of these approaches:

- **Use project or solution discovery.** Restore on the test runner, then run `dotnet test` with `--no-build` and `-p:UseAppHost=false`. Match the build configuration used to produce the copied outputs. Project evaluation still honors target frameworks that the project conditionally excludes on the test runner's operating system.

  ```dotnetcli
  dotnet restore
  dotnet test --no-build -c Release -p:UseAppHost=false
  ```

  Restore on the runner rather than relying on a copied `obj` folder: the generated NuGet imports can point to the build machine's package cache, causing [`No test projects were found`](#dotnet-test-reports-no-test-projects-were-found). Pass `UseAppHost=false` only to the test command. Don't set it at build time for xUnit v3 projects, which reject that setting during the build.

- **Select built test assemblies directly.** Use `--test-modules` with a glob that selects the test DLLs in the build output. This option doesn't require a restore or evaluate project conditions, so select only assemblies compatible with the runner. Scope the pattern to the output folders so it doesn't pick up intermediate and reference assemblies under `obj`. To resolve the glob from a different directory, use `--root-directory`.

  ```dotnetcli
  dotnet test --test-modules "artifacts/**/bin/Release/*/*.Tests.dll"
  ```

Both approaches launch the test DLL through `dotnet exec` rather than the apphost. With `UseAppHost=false`, the project uses `dotnet` from `PATH`. With `--test-modules`, the CLI uses the `dotnet` host that started the command. That host determines the runtime and process architecture, and <xref:System.Environment.ProcessPath> points to `dotnet`. Neither approach tests the native apphost. If your outputs are runtime-specific, self-contained, or depend on platform-specific native assets, produce compatible outputs for each target platform instead.

## Exit codes

MTP uses known exit codes to communicate test failure or app errors. Exit codes start at `0` and are non-negative.

| Exit code | Details |
|-----|----------|
| `0` | The `0` exit code indicates success. All tests that were chosen to run ran to completion and there were no errors. |
| `1` | The `1` exit code indicates unknown errors and acts as a _catch all_. To find additional error information and details, look in the output. |
| `2` | An exit code of `2` is used to indicate that there was at least one test failure. |
| `3` | The exit code `3` indicates that the test session was aborted. A session can be aborted using <kbd>Ctrl</kbd>+<kbd>C</kbd>, as an example. |
| `4` | The exit code `4` indicates that the setup of used extensions is invalid and the tests session cannot run. |
| `5` | The exit code `5` indicates that the command-line arguments passed to the test app were invalid. |
| `6` (no longer used) | Exit code `6` is no longer produced by the platform; it previously indicated that the test session was using a non-implemented feature. |
| `7` | The exit code `7` indicates that a test session was unable to complete successfully, and likely crashed. It's possible that this was caused by a test session that was run via a test controller's extension point. |
| `8` | The exit code `8` indicates that the test session discovered no tests, or that every selected test was skipped under the strict `--zero-tests-policy`. |
| `9` | The exit code `9` indicates that the run executed fewer tests than an explicit `--minimum-expected-tests` value requires, including zero tests. |
| `10` | The exit code `10` indicates that the test adapter, Testing.Platform Test Framework, MSTest, NUnit, or xUnit, failed to run tests for an infrastructure reason unrelated to the test's self. An example is failing to create a fixture needed by tests. |
| `11` | The exit code `11` indicates that the test process will exit if dependent process exits. |
| `12` | The exit code `12` indicates that the test session was unable to run because the client does not support any of the supported protocol versions. |
| `13` | The exit code `13` indicates that the test session was stopped due to reaching the specified number of maximum failed tests using `--maximum-failed-tests` command-line option. For more information, see [the Options section in MTP CLI options reference](microsoft-testing-platform-cli-options.md) |
| `14` | The exit code `14` indicates that a compatible coverage collector published a failed coverage threshold evaluation. |

An explicit `--minimum-expected-tests` value supersedes `--zero-tests-policy`. Without the minimum option, strict zero-test handling continues to use exit code `8`. Exit codes `8` and `9` remain distinct so that an unmet minimum isn't confused with a module that ran no tests.

To enable verbose logging and troubleshoot issues, see [Diagnostic logging](#diagnostic-logging).

### Zero tests in a multi-module run

When `dotnet test` runs several test modules, exit code `8` is a per-module signal, while the zero-tests verdict for the whole run is decided once from the aggregated results. A single empty module therefore doesn't fail the whole run, although the module keeps its `Exit code: 8` diagnostic in the output. When you don't set a global minimum, an all-skipped whole run is treated as a zero-test run regardless of the per-module `--zero-tests-policy` value. For more information, see [Whole-run and per-module minimums](../tools/dotnet-test-mtp.md#whole-run-and-per-module-minimums).

> [!NOTE]
> This whole-run zero-tests verdict requires the .NET 11 SDK or a later version.

### Ignore specific exit codes

MTP is designed to be strict by default but allows for configurability. As such, it's possible for users to decide which exit codes should be ignored (an exit code of `0` will be returned instead of the original exit code).

To ignore specific exit codes, use the `--ignore-exit-code` command line option or the `TESTINGPLATFORM_EXITCODE_IGNORE` environment variable. The valid format accepted is a semi-colon separated list of exit codes to ignore (for example, `--ignore-exit-code 2;3;8`). A common scenario is to consider that test failures shouldn't result in a nonzero exit code (which corresponds to ignoring exit-code `2`).

## Diagnostic logging

The platform provides built-in diagnostic logging to help you troubleshoot test execution. You can enable diagnostic logging through command-line options or environment variables.

### Command-line options

The following [platform options](./microsoft-testing-platform-cli-options.md) provide useful information for troubleshooting your test apps:

- `--info`
- `--diagnostic`
- `--diagnostic-synchronous-write`
- `--diagnostic-verbosity`
- `--diagnostic-file-prefix`
- `--diagnostic-output-directory`

### Environment variables

You can also enable the diagnostic logs using the environment variables:

| Environment variable name | Description |
|--|--|
| `TESTINGPLATFORM_DIAGNOSTIC` | If set to `1`, enables the diagnostic logging. |
| `TESTINGPLATFORM_DIAGNOSTIC_VERBOSITY` | Defines the verbosity level. The available values are `Trace`, `Debug`, `Information`, `Warning`, `Error`, or `Critical`. |
| `TESTINGPLATFORM_DIAGNOSTIC_OUTPUT_DIRECTORY` | The output directory of the diagnostic logging, if not specified the file is generated in the default _TestResults_ directory. |
| `TESTINGPLATFORM_DIAGNOSTIC_FILE_PREFIX` | The prefix for the log file name. The default produces `<asm>_<tfm>_<arch>_<timestamp>.diag`. Available in MTP starting with version 2.3.0; the legacy name `TESTINGPLATFORM_DIAGNOSTIC_OUTPUT_FILEPREFIX` is still honored for backward compatibility. |
| `TESTINGPLATFORM_DIAGNOSTIC_SYNCHRONOUS_WRITE` | Forces the built-in file logger to synchronously write logs. Useful for scenarios where you don't want to lose any log entries (if the process crashes). This does slow down the test execution. Available in MTP starting with version 2.3.0; the legacy name `TESTINGPLATFORM_DIAGNOSTIC_FILELOGGER_SYNCHRONOUSWRITE` is still honored for backward compatibility. |

> [!NOTE]
> Environment variables take precedence over the command line arguments.

MTP writes a diagnostic file for each test source. If two files receive the same timestamp, MTP adds a process and counter suffix instead of overwriting an existing file.

## Resolve configuration errors

### Microsoft.Testing.Platform.MSBuild

The following are common configuration errors related to Microsoft.Testing.Platform.MSBuild.

#### error CS8892: Method 'TestingPlatformEntryPoint.Main(string[])' will not be used as an entry point because a synchronous entry point 'Program.Main(string[])' was found

Manually defining an entry point (`Main`) in a test project or referencing a test project from an application that already has an entry point results in a conflict with the entry point generated by MTP. To avoid this issue, take one of these steps:

- Remove your manually defined entry point, typically `Main` method in _Program.cs_, and let the testing platform generate one for you.

- Disable the generation of the entry point by setting the `<GenerateTestingPlatformEntryPoint>false</GenerateTestingPlatformEntryPoint>` MSBuild property.

- Completely disable the transitive dependency to `Microsoft.Testing.Platform.MSBuild` by setting the `<IsTestingPlatformApplication>false</IsTestingPlatformApplication>` MSBuild property in the project that references a test project. This is needed when you reference a test project from a non-test project, for example, a console app that references a test application.

#### Generated code namespace conflicts with a referenced type

`Microsoft.Testing.Platform.MSBuild` generates the `SelfRegisteredExtensions` and `TestingPlatformEntryPoint` types inside the project's `$(RootNamespace)`. By default, `RootNamespace` matches the project name, which can collide with a type of the same fully qualified name exposed by a referenced assembly.

For example, a project named `System.Security.Cryptography.ProtectedData.Tests` ends up generating code in the `System.Security.Cryptography.ProtectedData` namespace. If the project also references the `System.Security.Cryptography.ProtectedData` NuGet package, which contains a public `ProtectedData` type under the `System.Security.Cryptography` namespace, the compiler can no longer disambiguate between the generated namespace and the referenced type, and emits errors such as `CS0118` ("'ProtectedData' is a namespace but is used like a type").

To resolve the conflict, override `RootNamespace` in your test project to a value that doesn't collide with any referenced type:

```xml
<PropertyGroup>
  <RootNamespace>System.Security.Cryptography.ProtectedDataTests</RootNamespace>
</PropertyGroup>
```

You can also clear `RootNamespace` entirely (`<RootNamespace />`), in which case the generated types are emitted into the global namespace.

### Microsoft.Testing.Extensions.Fakes

#### Fakes error Failed to resolve profiler path from COR_PROFILER_PATH and COR_PROFILER environment variables

This error can occur if not all of the Fakes assemblies are present in the bin folder.

- Ensure that the project either uses the [MSTest.SDK](./unit-testing-mstest-sdk.md) or references [Microsoft.Testing.Extensions.Fakes](./microsoft-testing-platform-fakes.md).
- For .NET Framework projects, avoid setting `<PlatformTarget>AnyCPU</PlatformTarget>` as this results in NuGet not copying all files to the bin folder.

### Unrecognized extension command-line option

An extension-specific command-line option can fail with exit code 5 when a test application doesn't register the package that provides the option. For example, `--report-trx` requires `Microsoft.Testing.Extensions.TrxReport`, either as a direct package reference or through a test SDK configuration or profile that includes the package. MTP core doesn't include report, code coverage, dump, retry, or other extension options.

Run the test application with `--help`, or run `dotnet test --help` in MTP mode, to confirm that the option is available. If the option is missing, add its extension package or enable the extension through your test SDK. See [Extension options by scenario](microsoft-testing-platform-cli-options.md#extension-options-by-scenario) to find the required package.

The same failure occurs when a solution contains projects that use different test frameworks (for example, MSTest and xUnit.net) or different sets of extensions (for example, only some projects reference `Microsoft.Testing.Extensions.HangDump`). The option is valid for one project but unrecognized by another.

To resolve this issue, use the `TestingPlatformCommandLineArguments` MSBuild property with conditions to route arguments to the correct projects. For detailed instructions, see [Solutions with mixed test frameworks or extensions](unit-testing-with-dotnet-test.md#solutions-with-mixed-test-frameworks-or-extensions).
