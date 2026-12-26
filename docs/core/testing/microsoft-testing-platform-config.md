---
title: Microsoft.Testing.Platform (MTP) config options
description: Learn how to configure MTP using testconfig.json configuration settings and environment variables.
author: Evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# Microsoft.Testing.Platform (MTP) configuration settings

MTP supports the use of configuration files and environment variables to configure the behavior of the test platform. This article describes the configuration settings that you can use to configure the test platform.

## testconfig.json

The test platform uses a configuration file named *[appname].testconfig.json* to configure the behavior of the test platform. The *testconfig.json* file is a JSON file that contains configuration settings for the test platform.

The *testconfig.json* file has the following structure:

```json
{
    "platformOptions": {
        "resultDirectory": "./TestResults"
    }
}
```

The platform will automatically detect and load the *[appname].testconfig.json* file located in the output directory of the test project (close to the executable).

When using [Microsoft.Testing.Platform.MSBuild](https://www.nuget.org/packages/Microsoft.Testing.Platform.MSBuild), you can simply create a *testconfig.json* file that will be automatically renamed to *[appname].testconfig.json* and moved to the output directory of the test project.

Starting with MTP 1.5, you can use the command-line argument `--config-file` to specify the path to the *testconfig.json*. This file takes precedence over the *[appname].testconfig.json* file.

> [!NOTE]
> The *[appname].testconfig.json* file will get overwritten on subsequent builds.

### Use a centralized testconfig.json

If you want a single *testconfig.json* shared across multiple test projects, you can place it in a central location and pass it via `--config-file`. When MSBuild is available (for example, `dotnet test` or `dotnet run`), you can use the `TestingPlatformCommandLineArguments` MSBuild property to automatically pass the argument. Adding this to a *Directory.Build.props* at the repository root ensures all test projects use the same configuration:

```xml
<PropertyGroup>
  <TestingPlatformCommandLineArguments>
    $(TestingPlatformCommandLineArguments) --config-file $(MSBuildThisFileDirectory)testconfig.json
  </TestingPlatformCommandLineArguments>
</PropertyGroup>
```

### Configuration precedence

When the same setting can be specified in multiple ways, MTP resolves it in the following order (first match wins):

1. Command-line arguments (for example, `--results-directory`)
1. Environment variables
1. *testconfig.json* settings
1. Built-in defaults

### Platform options

The `platformOptions` section of the *testconfig.json* file configures the core behavior of the test platform. The following table lists all supported platform options:

| Entry | Default | Description |
|-------|---------|-------------|
| `resultDirectory` | `TestResults` | The directory where the test results are placed. Can be a relative path (resolved from [MTP's working directory](microsoft-testing-platform-cli-options.md)) or an absolute path. The `--results-directory` command-line option takes precedence. |
| `exitProcessOnUnhandledException` | `false` | When set to `true`, the test host process exits immediately on unhandled exceptions instead of allowing graceful shutdown. The `TESTINGPLATFORM_EXIT_PROCESS_ON_UNHANDLED_EXCEPTION` environment variable (values `1` or `0`) takes precedence. |
| `slowTestThresholdSeconds` | `60` | The number of seconds after which the terminal reporter shows a slow-test notice for a running test. Set to `0` to disable the notice. The `MTP_PROGRESS_SLOW_TEST_SECONDS` environment variable takes precedence. Available starting with MTP 3.0. |

> [!NOTE]
> Additional internal platform options exist for advanced scenarios (such as named-pipe timeouts for test host controllers). These options are intended for infrastructure use and are not covered here.

Example:

```json
{
  "platformOptions": {
    "resultDirectory": "../../TestResults",
    "exitProcessOnUnhandledException": false
  }
}
```

### Environment variables in testconfig.json

> [!NOTE]
> Available in MTP starting with version 2.3.0.

The `environmentVariables` section sets environment variables for the test process before it starts. Use string values for each variable.

```json
{
  "environmentVariables": {
    "DOTNET_ENVIRONMENT": "Development",
    "FEATURE_FLAG": "true"
  }
}
```

Values in `environmentVariables` always override the value that the test process inherits. To provide a fallback instead, use [`environmentVariableDefaults`](#environment-variable-defaults-in-testconfigjson).

### Environment variable defaults in testconfig.json

> [!NOTE]
> Available in MTP starting with version 3.0.

The `environmentVariableDefaults` section provides fallback values for environment variables. A default applies only when the variable is missing from the environment that MTP inherits, or when the inherited value is empty. This behavior matches the `${VAR:-default}` shell syntax. For example, a committed local placeholder doesn't overwrite the value that your CI pipeline passes in:

```json
{
  "environmentVariables": {
    "DOTNET_ENVIRONMENT": "Test"
  },
  "environmentVariableDefaults": {
    "AZURE_WORKSPACE": "CHANGE_ME"
  }
}
```

When several sources set the same variable, MTP uses the following precedence, highest first:

1. Values set later by extensions, such as user-provided environment variable providers, VSTest bridge *.runsettings* values, and values locked by extensions.
1. The `environmentVariables` section.
1. A non-empty value inherited from the environment.
1. The `environmentVariableDefaults` section.

The section uses the same flat schema as `environmentVariables`. Consider the following details:

- A non-empty section starts the test host controller, so local and CI runs use the same process topology whether or not a default ends up applied. Defaults change only the environment of the test host child process, not the controller's environment.
- The run fails before the test host starts when a value is `null` or empty, when a value contains a NUL character, when the section uses a reserved `TESTINGPLATFORM_DEADLINE*` name, or when the same name also appears in `environmentVariables`. The error message names the variable but doesn't print its value. Reserved-name and duplicate-name checks are case-insensitive on every operating system. Lookups against the inherited environment follow the operating system's casing rules.
- Like `environmentVariables`, the section is ignored on browser WebAssembly, unsupported on WASI, and not forwarded by packaged MSIX activation. A `--list-tests` command-line run skips it.
- Boolean values become `True` or `False`, and numbers can be normalized. To keep the exact text, use string values.

> [!CAUTION]
> Don't store secrets in *testconfig.json*. The file is usually committed to source control, and `--diagnostic` logs include the configuration content.

### CLI options in testconfig.json

Before MTP 2.3.0, extension features such as [crash dump](microsoft-testing-platform-crash-hang-dumps.md), [hang dump](microsoft-testing-platform-crash-hang-dumps.md), [retry](microsoft-testing-platform-retry.md), [TRX reports](microsoft-testing-platform-test-reports.md), and [code coverage](microsoft-testing-platform-code-coverage.md) aren't configurable via *testconfig.json*. These features are configured exclusively through command-line arguments.

Starting with MTP 2.3.0, MTP can read CLI options from *testconfig.json* through `IConfiguration`. This support includes extension options, so you can use JSON entries for options that you don't want to pass on the command line each run. Command-line arguments still take precedence.

Configuration doesn't install or register an extension. Each test application must reference the package that provides an extension option, either directly or through a test SDK configuration or profile. Otherwise, the option remains unrecognized whether you put it in *testconfig.json* or on the command line.

Use the `commandLineOptions` object for active options. Omit the leading `--` from each key. Use `true` for a zero-argument option, and use `false` to disable an option. For one argument, use a string or number. For repeated or multiple arguments, use an array:

```json
{ "commandLineOptions": {
  "report-trx": true,
  "report-trx-filename": "results.trx",
  "filter-uid": ["test-1", "test-2"]
} }
```

MTP treats a string or number scalar as the first argument of an argument-bearing option. To pass a Boolean argument, use an array such as `[true]` or `[false]`. The array distinguishes the argument from a Boolean presence value.

MTP validates configured entries like command-line entries. Unknown options, invalid values, and values with the wrong arity fail validation. An explicit command-line option overrides the corresponding `commandLineOptions` entry.

Bootstrap-only options run before MTP loads configuration. Don't put `config-file`, `diagnostic`, `diagnostic-output-directory`, `diagnostic-file-prefix`, `diagnostic-verbosity`, `diagnostic-synchronous-write`, or `enable-dynamic-extensions` in `commandLineOptions`.

### Passive command-line option defaults

> [!IMPORTANT]
> `commandLineOptionDefaults` is available starting with MTP 2.4.

Use `commandLineOptionDefaults` to supply an argument only when an enabled feature requests that option and no higher-priority value exists. A passive default doesn't enable an option, register an extension, or activate a feature. Omit the leading `--` from each key.

```json
{ "commandLineOptionDefaults": {
  "report-trx-filename": "{asm}.trx",
  "show-test-results": ["failed", "skipped"]
} }
```

MTP resolves an option value by using the first match in this priority order:

- An explicit command-line value.
- An active `commandLineOptions` entry.
- A `commandLineOptionDefaults` entry in *testconfig.json*.
- An MSBuild-provided default.

For an MSBuild-provided default, add a `TestingPlatformCommandLineOptionDefault` item. The `Include` value must omit leading hyphens:

```xml
<TestingPlatformCommandLineOptionDefault Include="report-trx-filename"
                                         Value="{asm}.trx" />
```

For a complete reference of command-line options, see [MTP CLI options reference](microsoft-testing-platform-cli-options.md).

### Test framework-specific settings

Test frameworks can define their own configuration sections in the *testconfig.json* file. Refer to the documentation for your test framework:

- **MSTest**: [Configure MSTest — testconfig.json](unit-testing-mstest-configure.md#testconfigjson)
- **xUnit.net v3**: [xUnit.net testconfig.json](https://xunit.net/docs/config-testconfig-json)
- **NUnit**: See NUnit documentation for the latest Microsoft.Testing.Platform support.
- **TUnit**: See TUnit documentation for the latest Microsoft.Testing.Platform support.

### Example testconfig.json

The following example shows a *testconfig.json* file that configures platform options and MSTest settings:

```json
{
  "platformOptions": {
    "resultDirectory": "./TestResults"
  },
  "mstest": {
    "parallelism": {
      "enabled": true,
      "workers": 4,
      "scope": "method"
    },
    "timeout": {
      "test": 30000
    },
    "execution": {
      "considerFixturesAsSpecialTests": true
    }
  }
}
```

### Migrating from .runsettings to testconfig.json

If you're migrating from a *.runsettings* file, the following table maps common settings to their *testconfig.json* equivalents or alternatives:

| .runsettings setting | testconfig.json equivalent | Notes |
|---|---|---|
| `RunConfiguration/ResultsDirectory` | `platformOptions.resultDirectory` | |
| `RunConfiguration/MaxCpuCount` | No equivalent | Process-level parallelism is controlled by `dotnet test --max-parallel-test-modules` or MSBuild `/m` option. |
| `MSTest/*` | `mstest.*` | See [Configure MSTest — testconfig.json](unit-testing-mstest-configure.md#testconfigjson). |
| `xUnit/*` | `xUnit.*` | See [xUnit.net testconfig.json](https://xunit.net/docs/config-testconfig-json). |
| `LoggerRunSettings/Loggers` | CLI options | Use the option from the installed report extension. For example, `--report-trx` requires `Microsoft.Testing.Extensions.TrxReport`. Starting with MTP 2.3.0, MTP can read CLI options from *testconfig.json*. See [Test reports](microsoft-testing-platform-test-reports.md). |
| `DataCollectionRunSettings` (blame) | CLI options | Use `--crashdump` from `Microsoft.Testing.Extensions.CrashDump` or `--hangdump` from `Microsoft.Testing.Extensions.HangDump`. Starting with MTP 2.3.0, MTP can read CLI options from *testconfig.json*. See [Crash and hang dumps](microsoft-testing-platform-crash-hang-dumps.md). |
| `DataCollectionRunSettings` (coverage) | CLI options | Use `--coverage` from `Microsoft.Testing.Extensions.CodeCoverage`. Starting with MTP 2.3.0, MTP can read CLI options from *testconfig.json*. See [Code coverage](microsoft-testing-platform-code-coverage.md). |
| `TestRunParameters` | `--test-parameter` CLI | Use `--test-parameter key=value` on the command line. |

## MSBuild configuration

> [!IMPORTANT]
> `TestingPlatformEnvironmentVariable` is available starting with MTP 2.4.

To set an environment variable on the test process that `InvokeTestingPlatform` launches, add a `TestingPlatformEnvironmentVariable` item:

```xml
<TestingPlatformEnvironmentVariable Include="MY_OPTIONS"
                                    Value="first;second" />
```

The `Value` metadata preserves semicolons instead of splitting them into MSBuild items. Declared values overlay the environment that the MSBuild process inherits. Without these items, the launched process inherits the environment unchanged.

Starting with MTP 2.4, `InvokeTestingPlatform` also derives the architecture-specific `DOTNET_ROOT_<ARCH>` variable from `DOTNET_HOST_PATH` when it launches a compatible apphost. Set `TestingPlatformDisableAppHostDotnetRoot` to `true` to opt out. An applicable `TestingPlatformEnvironmentVariable` item remains authoritative.

## Environment variables

Environment variables can be used to supply some runtime configuration information.

> [!NOTE]
> Environment variables take precedence over configuration settings in the *testconfig.json* file.

### `TESTINGPLATFORM_EXIT_PROCESS_ON_UNHANDLED_EXCEPTION` environment variable

When set to `1`, the test host process exits immediately on unhandled exceptions. When set to `0`, the platform allows graceful shutdown. This setting takes precedence over the `platformOptions:exitProcessOnUnhandledException` configuration.

### `TESTINGPLATFORM_DEFAULT_HANG_TIMEOUT` environment variable

Overrides the default timeout (300 seconds) used for named-pipe connections between the test host controller and test host. The value must be a `TimeSpan`-compatible string.

### `TESTINGPLATFORM_UI_LANGUAGE` environment variable

Starting with MTP 1.5, this environment variable sets the language of the platform for displaying messages and logs using a locale value such as `en-us`. This language takes precedence over the Visual Studio and .NET SDK languages. The supported values are the same as for Visual Studio. For more information, see the section on changing the installer language in the [Visual Studio installation documentation](/visualstudio/install/install-visual-studio).

### `TESTINGPLATFORM_DIAGNOSTIC` environment variable

If set to `1`, enables the diagnostic logging.

### `TESTINGPLATFORM_DIAGNOSTIC_VERBOSITY` environment variable

Defines the verbosity level when diagnostics are enabled. The available values are `Trace`, `Debug`, `Information`, `Warning`, `Error`, or `Critical`.

### `TESTINGPLATFORM_DIAGNOSTIC_OUTPUT_DIRECTORY` environment variable

The output directory of the diagnostic logging. If not specified, the file is generated in the default *TestResults* directory.

### `TESTINGPLATFORM_DIAGNOSTIC_FILE_PREFIX` environment variable

The prefix for the log file name. By default, MTP uses `<asm>_<tfm>_<arch>` and appends a timestamp. The resulting file name is `<asm>_<tfm>_<arch>_<timestamp>.diag`. The variable matches the `--diagnostic-file-prefix` command-line option.

> [!NOTE]
> This environment variable name is available in MTP starting with version 2.3.0. Starting with MTP 3.0, the legacy `TESTINGPLATFORM_DIAGNOSTIC_OUTPUT_FILEPREFIX` environment variable is removed and ignored. In MTP 2.x, the legacy name is still honored, and `TESTINGPLATFORM_DIAGNOSTIC_FILE_PREFIX` takes precedence when both are set.

### `TESTINGPLATFORM_DIAGNOSTIC_SYNCHRONOUS_WRITE` environment variable

Forces the built-in file logger to synchronously write logs. Useful for scenarios where you don't want to lose any log entries (if the process crashes). This does slow down the test execution. Matches the `--diagnostic-synchronous-write` command-line option.

> [!NOTE]
> This environment variable name is available in MTP starting with version 2.3.0. Starting with MTP 3.0, the legacy `TESTINGPLATFORM_DIAGNOSTIC_FILELOGGER_SYNCHRONOUSWRITE` environment variable is removed and ignored. In MTP 2.x, the legacy name is still honored, and `TESTINGPLATFORM_DIAGNOSTIC_SYNCHRONOUS_WRITE` takes precedence when both are set.

### `TESTINGPLATFORM_EXITCODE_IGNORE` environment variable

A semicolon-separated list of exit codes to ignore. When an exit code is ignored, the process returns `0` instead. For example, `TESTINGPLATFORM_EXITCODE_IGNORE=2;8` ignores test failures and no-tests-ran scenarios.

### `TESTINGPLATFORM_NOBANNER` environment variable

When set to `1` or `true`, suppresses the startup banner, the copyright message, and the telemetry banner. Equivalent to the `--no-banner` command-line option. The `DOTNET_NOLOGO` environment variable has the same effect.

### `NO_COLOR` environment variable

When set to any non-empty value, suppresses all ANSI color output. MTP honors the [`NO_COLOR`](https://no-color.org/) convention.

> [!NOTE]
> Available in MTP starting with version 2.3.0.

### `DOTNET_NOLOGO` environment variable

When set to `1` or `true`, suppresses the startup banner, the copyright message, and the telemetry banner. This is the standard .NET CLI environment variable and is honored by MTP. See also `TESTINGPLATFORM_NOBANNER`.

### `TESTINGPLATFORM_PIPE_DIRECTORY` environment variable

Starting with MTP 2.4.0, this variable overrides the directory where MTP creates Unix domain-socket files for named-pipe communication. Use it when a sandbox or container doesn't allow socket creation in the default temporary directory. MTP creates and checks the directory, and fails with an error when the directory isn't writable or the resulting socket path is too long.

The variable has no effect on Windows, where named pipes don't use file-system paths. It also doesn't relocate a pipe that another process, such as the .NET SDK, creates.

### Deadline cancellation prototype

> [!WARNING]
> **EXPERIMENTAL/PROTOTYPE:** Deadline cancellation is a prototype in MTP 2.4. Its variables and behavior can change or be removed.

Set `TESTINGPLATFORM_DEADLINE` to the complete hard-cancel instant supplied by the deadline producer. Use an ISO 8601 UTC value. Don't subtract MTP's margins from the value.

MTP requests a [graceful stop](./microsoft-testing-platform-architecture-capabilities.md#igracefulstoptestexecutioncapability) before the deadline. `TESTINGPLATFORM_DEADLINE_STOP_MARGIN` controls how early and defaults to 60 seconds. A test framework that doesn't support graceful stop ignores this request.

As a fallback, `TESTINGPLATFORM_DEADLINE_DUMP_MARGIN` starts an active HangDump extension before the deadline. The margin defaults to 30 seconds. HangDump captures the process tree and then kills the test host. Without a deadline, MTP doesn't start a deadline timer.

The deadline producer remains responsible for hard cancellation at the supplied instant.

### `TESTINGPLATFORM_WAIT_ATTACH_DEBUGGER` environment variable

When set to `1`, the test process pauses at startup and waits for a debugger to attach before proceeding. Equivalent to the `--debug` command-line option. Not supported on browser platforms.

> [!NOTE]
> This environment variable is available in MTP starting with version 1.6.0.

### `TESTINGPLATFORM_LAUNCH_ATTACH_DEBUGGER` environment variable

When set to `1`, the test process calls `Debugger.Launch()` at startup, which prompts the system to launch a just-in-time debugger and attach it to the process. Use this variable to debug startup-time issues (for example, server-mode handshake) that occur before you can manually attach. On non-Windows platforms, the behavior depends on the configured JIT debugger.

> [!NOTE]
> This environment variable is available in MTP starting with version 1.6.0.

> [!NOTE]
> Diagnostic-related environment variables take precedence over their corresponding `--diagnostic-*` command-line arguments.

## See also

- [MTP CLI options reference](microsoft-testing-platform-cli-options.md)
- [MTP features](microsoft-testing-platform-features.md)
- [Configure MSTest](unit-testing-mstest-configure.md)
- [MTP troubleshooting](microsoft-testing-platform-troubleshooting.md)
