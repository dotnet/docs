---
title: Run tests in parallel shards with Microsoft.Testing.Platform (MTP)
description: Learn how to use the --shard-count option to distribute a test module across local child processes with Microsoft.Testing.Platform 3.0.
author: Evangelink
ms.author: amauryleve
ms.date: 12/26/2026
ai-usage: ai-generated
---

# Run tests in parallel shards

Starting with Microsoft.Testing.Platform (MTP) 3.0, you can use the `--shard-count` option to distribute the tests of a test module across several local child processes. Each child process, or *shard*, runs one disjoint slice of the tests, and MTP combines the shard results into one exit code.

> [!NOTE]
> MTP 3.0 is currently in preview. The information in this article might change before the stable release.

## Prerequisites

- The test application must target .NET 10 or later, because MTP needs to be able to terminate child process trees.
- The test framework must support partitioning. MTP accepts `--shard-count` only when the test framework opts in. MSTest supports it. Other frameworks reject the option as unknown until they opt in. The partitioning capability that frameworks use to opt in is experimental, so the option might not appear in `--help` output in preview builds.

## Run shards

Pass `--shard-count` with the number of shards, which must be a positive integer:

```dotnetcli
dotnet test --project .\MyTests\MyTests.csproj --shard-count 4
```

You can also pass the option when you run the test application directly:

```powershell
.\MyTests.exe --shard-count 4
```

For each test module, `--shard-count N` runs N shards, and each shard runs one partition of the tests exactly once. At most N child processes run concurrently, bounded by the number of logical processors. When `dotnet test` runs several test modules, the SDK's module parallelism separately controls how many modules distribute their work at the same time.

Without `--shard-count`, tests run in a single test host process as usual.

## How shards run

- **Selection**: Each shard uses the test framework's partition selector, so the shards are disjoint and together they run the same tests as an unsharded run. Test filters are forwarded unchanged to every shard.
- **Retry**: If you use the [Retry extension](microsoft-testing-platform-retry.md), it runs independently inside each shard.
- **Discovery**: `--list-tests` lists the unpartitioned selection without starting child processes.
- **Exit code**: An empty shard doesn't fail the run when another shard runs tests successfully. If all shards are empty, the run returns exit code 8. Any other shard failure fails the whole run. Minimum-test policies, such as `--minimum-expected-tests`, apply to each shard, not to the combined count. For more information about exit codes, see [Exit codes](microsoft-testing-platform-troubleshooting.md#exit-codes).
- **Console output**: Shard output isn't ANSI-formatted, and each line is prefixed with the shard identity, for example `[shard 2/4]`.
- **Cancellation**: Cancellation terminates the active shards and stops starting new ones.
- **Isolation**: Shards are separate processes, so they don't share process-local locks or fixtures. Isolate shared external resources, such as databases or files, explicitly.

## Find shard results

Each shard writes its results to its own directory under the results directory:

```text
<results-directory>/Shards/<unique-run-id>/<shard-index>
```

MTP doesn't merge reports across shards. If you use Retry, its attempt directories are inside each shard directory.

> [!IMPORTANT]
> Results directory isolation applies only to relative report file names. MTP doesn't rewrite absolute report file names or external output paths, so shards that use them can overwrite each other's files. To get one report per shard, use relative file names. For more information, see [Test reports](microsoft-testing-platform-test-reports.md).

## Configure sharding in testconfig.json

You can set `--shard-count` in *testconfig.json*. In that case, an explicit `--partition` option on the command line takes precedence for that invocation. For more information, see [CLI options in testconfig.json](microsoft-testing-platform-config.md#cli-options-in-testconfigjson).

## Limitations

The `--shard-count` option requires local process execution. You can't use it in the following cases:

- WebAssembly (browser and WASI), iOS, and tvOS applications.
- JSON-RPC server mode, which IDEs use.
- Hot reload.
- Custom test host launchers.

You also can't combine `--shard-count` and `--partition` on the command line.

## Shards versus partitions

MSTest also provides a `--partition index/count` option that runs one slice of the tests in the current process. The two options target different scenarios:

| Option | Scenario |
|---|---|
| `--shard-count N` | Run every slice of a test module on one machine, in parallel child processes. |
| `--partition index/count` | Run one slice per CI job, for example to split a test module across several agents, without starting extra processes. |

When several partitioned jobs share a file system, give each one its own results directory:

```dotnetcli
dotnet test --project .\MyTests\MyTests.csproj --partition 2/4 --results-directory .\TestResults\partition-2
```

For more information, see [Partition tests](unit-testing-mstest-running-tests.md#partition-tests).

## See also

- [Microsoft.Testing.Platform CLI options reference](microsoft-testing-platform-cli-options.md)
- [Microsoft.Testing.Platform configuration settings](microsoft-testing-platform-config.md)
- [Migrate from MTP v2 to v3](microsoft-testing-platform-migration-from-v2-to-v3.md)
