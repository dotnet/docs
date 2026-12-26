---
title: Microsoft.Testing.Platform (MTP) CLI options reference
description: Find platform and extension command-line options for MTP in one place.
author: Evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-assisted
---

# Microsoft.Testing.Platform (MTP) CLI options reference

This article gives a central entry point for MTP command-line options.

> [!IMPORTANT]
> Platform options are available from MTP itself. Extension options are available only when each targeted test application registers the extension package that provides them. Add the package directly, or use a test SDK configuration or profile that includes it. If a test application doesn't register the extension, the run fails with exit code 5 because the option is unrecognized.

## Platform options

- **`@`**

  Specifies the name of the response file. The response file name must immediately follow the `@` character with no white space between the `@` character and the response file name.

  Options in a response file are interpreted as if they were present at that place in the command line. You can't use the backslash character `\` to concatenate lines. Using a response file helps for very long commands that might exceed the terminal limits. You can combine a response file with inline command-line arguments. For example:

  ```console
  ./TestExecutable.exe @"filter.rsp" --timeout 10s
  ```

  where *filter.rsp* can have the following contents:

  ```rsp
  --filter "A very long filter"
  ```

  Or a single rsp file can be used to specify both timeout and filter as follows:

  ```console
  ./TestExecutable.exe @"arguments.rsp"
  ```

  ```rsp
  --filter "A very long filter" --timeout 10s
  ```

  > [!NOTE]
  > When using `dotnet test`, the SDK command-line parser uses a token-per-line approach where each line in the response file is treated as a single token. In that case, each argument must be on a separate line:
  >
  > ```rsp
  > --filter
  > A very long filter
  > --timeout
  > 10s
  > ```

- **`--config-file`**

  Specifies a [*testconfig.json*](microsoft-testing-platform-config.md) file.

- **`--coverage-threshold-branch`**

  Requires the specified minimum overall branch coverage percentage (0 to 100) for the test application. The option doesn't enable coverage collection. For more information, see [Require minimum coverage](./microsoft-testing-platform-code-coverage.md#require-minimum-coverage).

  > [!NOTE]
  > This option is available in MTP starting with version 3.0.

- **`--coverage-threshold-line`**

  Requires the specified minimum overall line coverage percentage (0 to 100) for the test application. The option doesn't enable coverage collection. For more information, see [Require minimum coverage](./microsoft-testing-platform-code-coverage.md#require-minimum-coverage).

  > [!NOTE]
  > This option is available in MTP starting with version 3.0.

- **`--debug`**

  Pauses test execution at startup so you can attach a debugger to the test process. Equivalent to setting the `TESTINGPLATFORM_WAIT_ATTACH_DEBUGGER` [environment variable](./microsoft-testing-platform-config.md#testingplatform_wait_attach_debugger-environment-variable) to `1`. Not supported on browser platforms.

  > [!NOTE]
  > This option is available in MTP starting with version 1.9.0. It replaces the previous `--debug-wait-attach` option (introduced in MTP 1.6.0); the old name was removed and must no longer be used.

- **`--diagnostic`**

  Enables diagnostic logging. The default log level is `Trace`. For each test source, MTP writes `<asm>_<tfm>_<arch>_<timestamp>.diag`. If a timestamp collides, MTP adds a process and counter suffix instead of overwriting the existing file.

- **`--diagnostic-synchronous-write`**

  Forces the built-in file logger to synchronously write logs. Useful for scenarios where you don't want to lose any log entries (if the process crashes). This slows down the test execution.

  > [!NOTE]
  > Available in MTP starting with version 2.0.0. It replaces the previous `--diagnostic-filelogger-synchronouswrite` option, which was removed in MTP 2.0.0.

- **`--diagnostic-output-directory`**

  The output directory of the diagnostic logging, if not specified the file is generated in the default _TestResults_ directory.

- **`--diagnostic-file-prefix`**

  The prefix for the log file name. The default is `<asm>_<tfm>_<arch>`.

  > [!NOTE]
  > Available in MTP starting with version 2.0.0. It replaces the previous `--diagnostic-output-fileprefix` option, which was removed in MTP 2.0.0.

- **`--diagnostic-verbosity`**

  Defines the verbosity level when the `--diagnostic` switch is used. The available values are `Trace`, `Debug`, `Information`, `Warning`, `Error`, or `Critical`.

- **`--enable-dynamic-extensions`**

  Enables loading extensions declared by `*.testingplatformextensions.json` manifest files next to the test application. Dynamic extensions are disabled by default. For security requirements and the manifest schema, see [Load extensions dynamically](./microsoft-testing-platform-architecture-extensions.md#load-extensions-dynamically).

  > [!NOTE]
  > This option is available in MTP starting with version 2.4.0.

- **`--exit-on-process-exit`**

  Exit the test process if dependent process exits. PID must be provided.

- **`--filter-uid`**

  Filters the tests to run by their test node UIDs. Accepts one or more UIDs.

  Framework authors must honor `TestNodeUidListFilter` for discovery and execution. For implementation guidance, see [Honor request filters](./microsoft-testing-platform-architecture-test-framework.md#honor-request-filters).

  > [!NOTE]
  > This option is available in MTP starting with version 1.8.0. Starting with MTP 2.3.0, you can't combine `--filter-uid` with `--treenode-filter`; specifying both fails command-line validation with the `InvalidCommandLine` exit code.

- **`--help`**

  Prints out a description of how to use the command.

- **`--ignore-exit-code`**

  Allows some non-zero exit codes to be ignored, and instead returned as `0`. For more information, see [Ignore specific exit codes](./microsoft-testing-platform-troubleshooting.md#ignore-specific-exit-codes).

- **`--info`**

  Displays advanced information about the .NET Test Application such as:

  - The platform.
  - The environment.
  - Each registered command line provider, such as its `name`, `version`, `description`, and `options`.
  - Each registered tool, such as its `command`, `name`, `version`, `description`, and all command-line providers.

  This feature is used to understand extensions that would be registering the same command line option or the changes in available options between multiple versions of an extension (or the platform).

- **`--list-tests`**

  Lists the available tests without executing them. Optionally takes an argument that controls the output format: `text` (default, human-readable) or `json`.

  For structured metadata and an example, see [Discover tests as JSON](#discover-tests-as-json).

  > [!NOTE]
  > The `json` output format is available in MTP starting with version 2.3.0.

- **`--maximum-failed-tests`**

  Specifies a positive maximum number of test failures. When the failure count reaches the maximum, MTP requests a graceful stop and returns exit code `13`. Tests that are already in progress can finish, so the final failure count can exceed the maximum. For more information, see [MTP exit codes](microsoft-testing-platform-troubleshooting.md#exit-codes).

  Framework authors must implement and register [`IGracefulStopTestExecutionCapability`](./microsoft-testing-platform-architecture-capabilities.md#igracefulstoptestexecutioncapability) and register the option provider with `AddMaximumFailedTestsService`. The capability documentation includes implementation and registration examples. Test authors don't need to implement the capability if their framework already supports the option.

  > [!NOTE]
  > This feature is available in MTP starting with version 1.5.

- **`--minimum-expected-tests`**

  Specifies a positive minimum number of tests that must run. When the run executes fewer tests, including zero, it exits with code `9`. An explicit minimum supersedes `--zero-tests-policy`.

  With `dotnet test`, this option applies to the whole run when it's specified before `--`, and to each test module when it's specified after `--`. For more information, see [Whole-run and per-module minimums](../tools/dotnet-test-mtp.md#whole-run-and-per-module-minimums).

  > [!NOTE]
  > `--minimum-expected-tests 0` is invalid. To suppress the zero-tests exit code, use `--ignore-exit-code 8`.

- **`--no-banner`**

  Disables the startup banner, the copyright message, and the telemetry banner. The same effect can be achieved through the `TESTINGPLATFORM_NOBANNER` or `DOTNET_NOLOGO` [environment variables](./microsoft-testing-platform-config.md#environment-variables).

- **`--results-directory`**

  Specifies the directory where MTP places test results. If the directory doesn't exist, it's created. The default is `TestResults` beneath MTP's working directory. When you launch a test application directly, the working directory defaults to the directory that contains the test application.

  With `dotnet test`, the default depends on the SDK and MTP versions. For the shared invocation-relative root, version requirements, and artifacts-layout overrides, see [Results and artifacts](../tools/dotnet-test-mtp.md#results-and-artifacts).

  To isolate multiple test applications, pass the SDK's `--results-directory-layout per-module` option before `--`. This option belongs to the SDK, not MTP core, and isn't available when you launch a test application directly.

- **`--server`**

  Starts the test application in JSON-RPC server mode for editor, IDE, or tool integration. Omit the value or use `jsonrpc`. For a supported source-only client, see [MTP server mode](./microsoft-testing-platform-server-mode.md).

  > [!IMPORTANT]
  > The `dotnettestcli` value and its transport arguments are internal to the .NET SDK integration. Don't pass them manually.

- **`--shard-count`**

  Splits the test application's tests across the specified number of local child processes. This option appears only when the test framework supports test partitioning. For requirements and limitations, see [Run tests in parallel shards](./microsoft-testing-platform-sharding.md).

  > [!NOTE]
  > This option is available in MTP starting with version 3.0.

- **`--show-slowest-tests`**

  Shows the requested number of slowest tests in the terminal summary. When a run contains multiple test modules, MTP reports the slowest tests for each module.

  > [!NOTE]
  > This option is available in MTP starting with version 2.4.0.

- **`--timeout`**

  A global test execution timeout. Takes one argument as string in the format `<value>[h|m|s]` where `<value>` is float.

- **`--treenode-filter`**

  Filters the tests to run by using a tree filter expression. Tree filters offer richer matching than `--filter` for advanced scenarios.

  > [!NOTE]
  > Starting with MTP 2.3.0, you can't combine `--treenode-filter` with `--filter-uid`; specifying both fails command-line validation with the `InvalidCommandLine` exit code.

- **`--zero-tests-policy`**

  Controls whether a run that executes no tests because every test was skipped is treated as a failure. Valid values are `allow-skipped` (default) and `strict`. With `allow-skipped`, an all-skipped run succeeds. With `strict`, it fails with exit code `8`. An explicit `--minimum-expected-tests` value supersedes this policy and uses exit code `9` when the minimum isn't met.

  > [!NOTE]
  > This option is available in MTP starting with version 2.3.0. With `dotnet test`, pass the option after `--` to forward it to each test module. When you don't set a global minimum, the .NET 11 SDK determines the whole-run zero-tests verdict separately. For more information, see [Whole-run and per-module minimums](../tools/dotnet-test-mtp.md#whole-run-and-per-module-minimums).

## Discover tests as JSON

Starting with MTP 2.3.0, use `--list-tests json` to discover tests as a machine-readable JSON document instead of parsing the human-readable list:

```dotnetcli
dotnet Contoso.MyTests.dll --list-tests json --no-banner
```

Run the built test application rather than a command that also writes build output. Capture standard output separately from standard error, and check the process exit code before you consume the document. Keep application and extension startup messages off standard output in machine-readable modes.

Don't combine discovery with execution-only options such as `--report-trx`. If `testconfig.json` enables those options, use `--config-file` with a separate discovery configuration that omits them.

The document contains a `schemaVersion` and a `tests` array. Each test includes `uid` and `displayName`. Optional fields include `type`, `location`, `traits`, and `properties`, when the test framework supplies the corresponding metadata. For example, a test with an `Environment` trait can produce:

```json
{
  "schemaVersion": 1,
  "tests": [
    {
      "uid": "<test-uid>",
      "displayName": "ConnectToService",
      "traits": [
        { "key": "Environment", "value": "Staging" }
      ]
    }
  ]
}
```

Both `traits` and `properties` use arrays of key-value entries, not JSON objects. Don't assume keys are unique. Traits represent public `TestMetadataProperty` values, including MSTest categories and custom `TestProperty` values. The `properties` array contains serializable string properties supplied by the platform or compatibility layer. It doesn't export every in-memory property, and its internal `SerializableKeyValuePairStringProperty` type isn't an API for external frameworks or extensions.

Use the discovered UIDs with [`--filter-uid`](#platform-options) to run selected tests. For a typed .NET client with discovery, execution, cancellation, and live updates, use [MTP server mode](./microsoft-testing-platform-server-mode.md).

## Extension options by scenario

Use the following table to find each extension's package and options. A test SDK profile can supply a package instead of a direct package reference.

| Scenario | Required component | Feature documentation |
|---|---|---|
| Collect code coverage | `Microsoft.Testing.Extensions.CodeCoverage` or `coverlet.MTP` | [Code coverage](./microsoft-testing-platform-code-coverage.md) |
| Collect crash or hang dumps | `Microsoft.Testing.Extensions.CrashDump` or `Microsoft.Testing.Extensions.HangDump` | [Crash and hang dumps](./microsoft-testing-platform-crash-hang-dumps.md) |
| Generate test reports | The extension package for the selected format, such as `Microsoft.Testing.Extensions.TrxReport` | [Test reports](./microsoft-testing-platform-test-reports.md) |
| Customize terminal output | MTP core (no additional package) | [Terminal output](./microsoft-testing-platform-terminal-output.md) |
| Retry failed tests | `Microsoft.Testing.Extensions.Retry` | [Retry](./microsoft-testing-platform-retry.md#retry) |

> [!NOTE]
> Starting with MTP 3.0, the terminal output options `--no-ansi` and `--no-progress` are removed. Use `--ansi off` and `--progress off` instead. For more information, see [Terminal output](./microsoft-testing-platform-terminal-output.md).

## Discover options in your test app

Run your test executable with `--help`, or run `dotnet test --help` in MTP mode, to list the options available for your current extension set.

Starting with MTP 2.4, an unknown option error suggests a uniquely matching option name when one is available. If the option belongs to a known Microsoft-provided extension that the test application hasn't registered, the error also identifies the NuGet package that provides the option.

For advanced diagnostics of registered providers and options, run with `--info`.

## Run a registered tool

Some extensions register commands that process artifacts instead of executing tests. Pass the command name as the test application's first positional argument. For example, the TRX extension provides [`merge-trx` and `ms-trxcompare`](./microsoft-testing-platform-test-reports.md#merge-trx-files-manually).

Run the application with `--info` to list registered tools and their command-line options. These commands belong to the test application; they aren't `dotnet tool` commands.

## See also

- [MTP overview](./microsoft-testing-platform-intro.md)
- [MTP features](./microsoft-testing-platform-features.md)
- [Testing with `dotnet test`](./unit-testing-with-dotnet-test.md)
