---
name: csharp-async-programming
description: Design, implement, or review C# asynchronous operations, cancellation, concurrency, and background work.
---

# C# Asynchronous Programming

Apply when designing, modifying, or reviewing asynchronous C# workflows. Inspect the target framework, C# version, calling context, and existing operation lifecycle first. Use the sections relevant to the task.

## 1. General Asynchronous Programming Principles

- Identify the operation's purpose, owner, lifetime, completion signal, and failure-handling strategy. Determine who may start, cancel, and await it.
- Prefer the Task-based Asynchronous Pattern and explicit `async` and `await`. Preserve required ordering, keep interactive callers responsive, and introduce concurrency only for a concrete benefit.
- Apply `csharp-clean-code` to handwritten C#. Follow `csharp-refactoring` when changing an existing execution model.

## 2. Identify the Type of Work

| Workload | Starting point |
| --- | --- |
| Network, database, or file I/O | Await the native asynchronous API when available |
| Expensive CPU calculations | In a UI, consider moving computation off the UI thread. In a service, account for throughput and concurrency limits |
| Simple calculations and property access | Keep synchronous |
| UI updates | Run on the UI thread |
| Blocking legacy API | Check thread affinity and isolate blocking calls where supported |
| Repeated monitoring | Use a controlled loop, timer, or reliable event source |

Check for expensive synchronous work before the first incomplete await. Declaring a method `async` alone does not move that work off the calling thread.

## 3. Asynchronous Method Naming

- Use descriptive action names with the `Async` suffix for ordinary task-returning methods, such as `ReadFileAsync` and `SaveOrderAsync`.
- Preserve names required by interfaces, overrides, events, and framework callbacks. Keep established handlers such as `Import_Button_Click`.
- Avoid misleading suffixes and redundant synchronous and asynchronous API pairs.

## 4. Asynchronous Return Types

- Default to `Task` for completion and `Task<T>` for a result. Reserve `async void` for required event handlers and callbacks with explicit exception handling.
- Use `ValueTask` or `ValueTask<T>` for an existing contract or a demonstrated performance benefit. Avoid repeated consumption of the same value task.
- Consider `IAsyncEnumerable<T>` for incremental delivery when supported. Avoid accidental nested tasks.

## 5. Async All the Way

- Propagate asynchronous execution through callers. Await work that affects correctness, lifetime, cleanup, or reported success.
- Avoid blocking bridges such as `.Result`, `.Wait()`, and `.GetAwaiter().GetResult()` in ordinary workflows. Identify unavoidable synchronous boundaries and assess deadlock risk.
- Keep small synchronous business operations straightforward.

## 6. Proper Use of Task.Run

- Use `Task.Run` when offloading costly CPU work benefits the caller. Prefer native asynchronous I/O and avoid wrapping already asynchronous APIs.
- For blocking external calls, verify worker-thread compatibility and resource limits first. Never access UI controls from the worker delegate.
- A token supplied to `Task.Run` can prevent queued work from starting. A running delegate must observe cancellation itself.

## 7. Cancellation Token Conventions

- Name the parameter `cancellationToken` and place it last unless an existing contract requires otherwise. Pass it through all cancellable dependent operations.
- Check `ThrowIfCancellationRequested()` at meaningful boundaries and during lengthy loops. Avoid discarding a supplied token or checking it mechanically around trivial work.
- Preserve the documented cancellation outcome for callers.

## 8. CancellationTokenSource Ownership and Lifetime

- Give each independent execution its own source where appropriate. Track the active task alongside its source. Avoid replacing an active source or reusing a cancelled source.
- Link user, timeout, and shutdown tokens when needed. Retain enough information to identify which condition triggered cancellation.
- Request cancellation explicitly. Dispose owned sources, linked sources, and registrations after dependent operations and callbacks have finished. Disposal alone does not request cancellation.

## 9. Cancellation Boundaries and Critical Operations

- Identify where work can safely stop and where it must finish or compensate. Protect resource cleanup and transaction integrity.
- When cleanup must finish after cancellation, use a separate bounded cleanup token where appropriate. An already-cancelled operation token could skip cleanup.
- Distinguish Cancelling from Cancelled. Preserve and report cleanup failures before allowing conflicting work or declaring readiness.

## 10. Timeout Management

- Use configurable, bounded timeouts with clear units. Prefer `TimeSpan` when appropriate. Distinguish a deadline from user cancellation and investigate delays before changing limits.
- A timeout can end the wait while the underlying operation continues. Keep ownership of the original task, observe its final outcome, and protect resources it still uses.
- Reconcile uncertain writes and remote state before retrying or starting another conflicting operation.

## 11. Sequential and Parallel Execution

- Preserve sequential execution when steps depend on prior results, ordering, shared resources, or external side effects.
- For example, validate an import before saving records and commit the transaction before reporting success.
- Start independent operations concurrently only after checking thread safety, available capacity, failure behavior, and required result order.

## 12. Task.WhenAll and Task.WhenAny

- Use `Task.WhenAll` when all independent tasks must finish. A failure does not automatically cancel siblings. Decide whether to request sibling cancellation and how to report partial results.
- When every failure matters, retain the combined task and inspect its exceptions after a fault. Associate failures with the originating operations.
- With `Task.WhenAny`, await the winning task to observe its result, cancellation, or failure. Cancel remaining work when appropriate and ensure an owner observes every remaining task.

## 13. Bounded Concurrency

- Set a limit based on workload, connection pools, or service constraints. Avoid starting a task for every item in a large or unbounded sequence.
- Use a bounded queue with a fixed worker count, an appropriate parallel API, or a semaphore. A semaphore limits active work but can still leave excessive queued tasks.
- Preserve cancellation and required ordering. Measure throughput and responsiveness before claiming a performance gain.

## 14. Prevent Duplicate Execution

- Decide whether duplicate requests should be rejected, coalesced, or queued. Avoid silently queuing duplicate submissions.
- Disable conflicting UI actions. Enforce exclusivity at the shared operation boundary when multiple callers can start the same work.
- Release a gate exactly once after successful acquisition and required cleanup. Keep readiness checks separate if safe recovery can fail.

Example for a service that rejects overlapping runs with an explicit busy result. The gate belongs to the service shared by all callers of this operation.

```csharp
private readonly SemaphoreSlim _executionGate = new SemaphoreSlim(1, 1);

public async Task<ExecutionResult> ExecuteAsync(
    CancellationToken cancellationToken)
{
    bool acquired = await _executionGate.WaitAsync(0, cancellationToken);

    if (!acquired)
    {
        return ExecutionResult.Busy;
    }

    try
    {
        return await ImportOrdersAsync(cancellationToken);
    }
    finally
    {
        _executionGate.Release();
    }
}
```

## 15. Synchronization and Thread Safety

- Identify shared mutable state and prefer a single owner or immutable snapshots. Keep critical sections focused and use a consistent acquisition order.
- Use a private lock for short synchronous sections, `Interlocked` for simple atomic updates, and `SemaphoreSlim.WaitAsync` for asynchronous mutual exclusion when appropriate.
- Avoid awaiting inside a synchronous lock, locking publicly accessible objects, or holding locks during unrelated external work. Thread-safe collections do not make multi-step decisions atomic.

## 16. Synchronization Context and ConfigureAwait

- Preserve the UI context when subsequent work needs it. Use `ConfigureAwait(false)` in context-independent library code where appropriate and consistent with project conventions.
- Do not apply it indiscriminately, rely on it to force a worker thread, or use it to justify blocking a caller. Check affinity requirements after each relevant await.

## 17. WinForms Asynchronous Programming

- Apply `winforms-development`. Keep handlers short, await task-returning operations, and handle failures at the UI boundary. Preserve Designer compatibility.
- Marshal worker callbacks through APIs supported by the target framework. Keep control reads and writes on the UI thread.
- Prevent repeated starts, restore controls according to actual prerequisites, and coordinate closing with active work. Prevent late callbacks into disposed forms.

## 18. Avalonia and MVVM Asynchronous Programming

- Apply `avalonia-development`. For CommunityToolkit.Mvvm, prefer task-returning `[RelayCommand]` methods. Use `IncludeCancelCommand = true` when the UI needs a generated cancellation action.
- For example, `ImportOrdersAsync` can expose `ImportOrdersCommand` and `ImportOrdersCancelCommand`. Bind actions in AXAML, maintain `CanExecute` notifications, and reuse command execution state when sufficient.
- Observe command failures, prevent unintended overlap, and marshal UI-bound collection changes appropriately. Coordinate navigation, activation, cancellation, and stale results without coupling ViewModels to Views.

## 19. Progress Reporting

- Prefer `IProgress<T>` where useful. Report a coherent snapshot of step, total, and description. Use percentages only when meaningful.
- Create `Progress<T>` on the UI thread with an active UI synchronization context when callbacks must update controls. Keep application services independent of controls.
- Throttle display updates while preserving the underlying data. Reject late progress from finished or superseded operations so it cannot overwrite final results.

## 20. Background Tasks and Fire-and-Forget Operations

- Assign each background operation an owner that tracks completion, observes failures, and coordinates cancellation and shutdown. Discarding a task reference does not fulfill these responsibilities.
- Keep required persistence and resource cleanup on an awaited path. Avoid launching unmanaged tasks in constructors.
- Ensure dependencies outlive their consumers. Distinguish screen-owned work from application-wide monitoring.

## 21. Periodic Operations and Timers

- Prefer reliable events where available. Otherwise choose an interval that respects service rate limits and decide whether timing is relative to start or completion.
- Await each iteration when overlap is unsafe. Use cancellable delays for spacing after completion or a supported timer such as `PeriodicTimer` for periodic ticks. Define how to handle missed ticks and failures.
- Stop the loop, observe its task, and dispose owned timers during shutdown. Avoid busy waiting and arbitrary sleeps.

## 22. Producer-Consumer Workflows and Queues

- Use separate producers and consumers when stages genuinely need independent pacing. Consider bounded `System.Threading.Channels` where supported.
- Define capacity, ordering, and behavior when full. Slow producers or explicitly handle overload. Never silently drop required records.
- Coordinate producer completion, failed consumers, cancellation, and draining. A display may show only the latest progress update while storage retains every required record.

## 23. Event-Based Asynchronous Operations

- Adapt legacy callbacks with `TaskCompletionSource<T>` when useful. Register handlers before starting work and correlate callbacks with the correct request.
- Use `TrySetResult`, `TrySetException`, and `TrySetCanceled` for competing completion paths. Consider `RunContinuationsAsynchronously` where supported to avoid running caller code inside library callbacks.
- Handle synchronous startup failures. Unsubscribe and release registrations on every exit. Prevent late responses from completing a subsequent request.

## 24. Application Startup and Asynchronous Initialization

- Keep constructors lightweight and safe for WinForms Designer and Avalonia previews. Expose explicit initialization when startup work is asynchronous.
- Await initialization through the application lifecycle. Prevent duplicate initialization and block dependent operations until prerequisites succeed.
- Support cancellation where meaningful. Report initialization failures and release partially acquired resources.

## 25. Application Shutdown and Asynchronous Disposal

- Stop accepting new work, request appropriate cancellation, and coordinate active tasks without blocking the UI thread.
- Preserve queued records and unsaved changes. Order cleanup according to dependencies and prevent callbacks after disposal.
- Await asynchronous cleanup with `IAsyncDisposable` and `await using` where supported. Observe shutdown failures and flush owned diagnostics after producers stop.

## 26. Asynchronous Exception Handling and Logging

- Follow `csharp-error-handling`. Preserve exception types, context, concurrent failures, and distinct cancellation and timeout outcomes. Retain the original cause if cleanup also fails.
- Default to Serilog through `Microsoft.Extensions.Logging` in new applications. Include safe operation and execution identifiers. Avoid duplicate reports and excessive logging in high-frequency loops.
- Use `csharp-debugging` to investigate freezes, deadlocks, and races. Report success only after required work completes.

## 27. Deterministic Asynchronous Testing

- Follow `csharp-unit-testing`. Obtain explicit approval before writing or modifying tests, creating test projects, or adding testing dependencies. A direct request covers its scope. Running existing tests requires no additional test approval.
- Default to NUnit for approved new test projects. Use `async Task` tests, await operations and task-returning assertions, and coordinate with controlled signals instead of arbitrary delays.
- Cover cancellation before and during execution, timeout with unfinished work, duplicate starts, exception propagation, cleanup, and subsequent runs when applicable.

## 28. Legacy .NET Framework Compatibility

- Inspect target frameworks, package references, and configured C# language level. Check API availability for each supported target.
- Verify compatibility before using `PeriodicTimer`, `Task.WaitAsync`, `Parallel.ForEachAsync`, `IAsyncEnumerable<T>`, `IAsyncDisposable`, channels, `Control.InvokeAsync`, or `CancellationTokenSource.CancelAsync`.
- Prefer supported alternatives already available in the project. Avoid unrelated framework upgrades and unnecessary compatibility packages.

## 29. Avoid Overengineering Asynchronous Code

- Keep inexpensive calculations and property access synchronous. Avoid artificial async wrappers, custom schedulers, and queues without a demonstrated need.
- Before removing `async` and `await`, check exception timing, disposal scopes, synchronization context, and diagnostics. In particular, await protected work before leaving a `using` or releasing a semaphore in `finally`.

## 30. Prohibited Asynchronous Programming Patterns

- Avoid sync-over-async blocking, `Thread.Sleep()` for coordination, `Application.DoEvents()` as a workaround, and disabling cross-thread checks.
- Avoid async lambdas passed to synchronous APIs that discard completion, such as `List<T>.ForEach`. Never abandon faults or assume a timeout stopped the operation.
- Avoid blanket parallelization, unlimited task creation, unintended reuse of cancelled sources, premature disposal, or skipping cleanup when cancellation occurs.

## 31. Asynchronous Programming Completion Checklist

- Trace entry points, task ownership, awaited completion, sequencing, concurrency limits, synchronization, and context requirements. Apply `csharp-code-review` when reviewing the changes.
- Check UI responsiveness, repeated starts, progress ordering, cancellation, timeouts, failures, recovery, and a subsequent run as applicable.
- Verify startup and shutdown, resource lifetimes, diagnostic reporting, and compatibility with supported targets.
- Build affected projects and run relevant existing tests when available. Report actual results, assumptions, remaining risks, and unverified runtime behavior.
