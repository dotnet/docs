---
title: "Cancel non-cancelable async operations"
description: Learn practical patterns for cancellation when an async operation doesn't accept a cancellation token, including canceling the wait, canceling the operation, or both.
ms.date: 11/12/2026
ai-usage: ai-assisted
dev_langs:
  - "csharp"
  - "vb"
helpviewer_keywords:
  - "cancellation, async"
  - "Task.WaitAsync"
  - "Task.WhenAny"
  - "WithCancellation"
  - "CancellationToken"
  - "NetworkStream, cancellation"
---
# Cancel non-cancelable async operations

Sometimes you need cancellation, but the operation you're waiting on doesn't accept a <xref:System.Threading.CancellationToken>. In that case, choose the behavior you need:

- Cancel the operation itself.
- Cancel only your wait.
- Cancel both the operation and your wait.

The right choice depends on who owns the operation and what cleanup guarantees you need.

## Understand the three cancellation meanings

When people say, "cancel this async call," they usually mean one of three different things:

- **Cancel the operation.** Signal the operation to stop work.
- **Cancel the wait.** Stop awaiting and continue your workflow, even if the operation still runs.
- **Cancel both.** Request operation cancellation and also stop waiting promptly.

Treat these meanings as separate design decisions. If you mix them, cancellation behavior becomes hard to reason about.

## Prefer token-aware APIs when available

Before you add a wrapper, check whether the API already supports cancellation tokens. Modern .NET APIs have much broader token support than older .NET Framework code. For example, many stream APIs in .NET now support cancellation, and `NetworkStream` async operations honor cancellation tokens.

Use token overloads whenever they exist:

:::code language="csharp" source="./snippets/cancel-non-cancelable-async-operations/csharp/Program.cs" id="PreferTokenAwareApis":::
:::code language="vb" source="./snippets/cancel-non-cancelable-async-operations/vb/Program.vb" id="PreferTokenAwareApis":::

## Cancel only the wait by using `Task.WaitAsync`

In .NET 6 and later, call `await operation.WaitAsync(cancellationToken)` to stop waiting when the token is canceled. The <xref:System.Threading.Tasks.Task.WaitAsync*> methods return a task that represents the wait; cancellation of that task doesn't request cancellation of the original operation.

To impose a timeout, call `await operation.WaitAsync(timeout)` or combine a timeout and token with `await operation.WaitAsync(timeout, cancellationToken)`. A timeout throws <xref:System.TimeoutException>; cancellation of the wait throws <xref:System.OperationCanceledException>. Neither result means the operation has stopped.

Use a cancelable wait only when it's safe for the original operation to continue, and retain responsibility for its eventual result, exceptions, and resources.

## Cancel both operation and wait when you own the operation

If you own the operation and it accepts a token, pass the token. Usually, awaiting that operation directly provides the cancellation behavior you need. If the caller must stop waiting before cooperative shutdown finishes, also use a cancelable wait:

:::code language="csharp" source="./snippets/cancel-non-cancelable-async-operations/csharp/Program.cs" id="CancelBoth":::
:::code language="vb" source="./snippets/cancel-non-cancelable-async-operations/vb/Program.vb" id="CancelBoth":::

This combination gives responsive cancellation for callers and cooperative shutdown for the underlying work. The wait can finish before the operation does, so the cleanup responsibilities in the next sections still apply.

## Handle abandoned operations safely

If you cancel only the wait, the original task might later fault. Keep a reference so you can observe completion and log exceptions. Otherwise, you can miss failures and make troubleshooting harder.

:::code language="csharp" source="./snippets/cancel-non-cancelable-async-operations/csharp/Program.cs" id="ObserveLateFault":::
:::code language="vb" source="./snippets/cancel-non-cancelable-async-operations/vb/Program.vb" id="ObserveLateFault":::

The demonstration waits for its completion observer before it exits. In an application that must return immediately, transfer responsibility for the operation to a longer-lived component that observes its completion and releases its resources.

## Keep buffers alive until abandoned operations finish

An abandoned operation keeps using the memory you passed to it. If you rent a buffer from <xref:System.Buffers.ArrayPool`1> and stop waiting with <xref:System.Threading.Tasks.Task.WaitAsync*>, don't return the buffer to the pool until the operation completes. Otherwise, the pool can hand the same array to other code while the operation still writes to it. A reference, span, or memory view can keep the array reachable by the garbage collector, but doesn't preserve your pool lease after `Return`.

:::code language="csharp" source="./snippets/cancel-non-cancelable-async-operations/csharp/Program.cs" id="PooledBuffer":::
:::code language="vb" source="./snippets/cancel-non-cancelable-async-operations/vb/Program.vb" id="PooledBuffer":::

The example returns the buffer exactly once. If the operation couldn't start, the `finally` block returns it. Otherwise, a completion continuation returns it only after the operation finishes and observes any fault, even if cancellation wins just before the operation faults. The continuation also handles operations that have already completed; `ExecuteSynchronously` permits inline cleanup but doesn't require it.

`Rent` can return an array longer than requested, so the example passes only the requested length to the operation. Keep other resources used by an abandoned operation valid until it finishes, too. For more rules about pooled memory ownership, see [Memory\<T> and Span\<T> usage guidelines](../memory-and-spans/memory-t-usage-guidelines.md).

<a id="cancel-only-the-wait-by-using-taskwhenany"></a>

## Use `Task.WhenAny` on older targets

On targets before .NET 6 that don't provide `Task.WaitAsync`, race the operation against a token-backed task. The following `WithCancellation` helper uses <xref:System.Threading.Tasks.Task.WhenAny*> to return as soon as either task completes:

On .NET Framework, the helper requires .NET Framework 4.6 or later because it uses `RunContinuationsAsynchronously`.

:::code language="csharp" source="./snippets/cancel-non-cancelable-async-operations/csharp/Program.cs" id="WithCancellation":::
:::code language="vb" source="./snippets/cancel-non-cancelable-async-operations/vb/Program.vb" id="WithCancellation":::

Like `WaitAsync`, this helper cancels only the wait. The original operation still needs completion observation and cleanup.

## See also

- [Consume the task-based asynchronous pattern](consuming-the-task-based-asynchronous-pattern.md)
- [Task cancellation](../parallel-programming/task-cancellation.md)
- [Cancellation in managed threads](../threading/cancellation-in-managed-threads.md)
- <xref:System.Threading.CancellationToken>
- <xref:System.Threading.Tasks.Task.WaitAsync*>
- <xref:System.Threading.Tasks.Task.WhenAny*>
