---
name: csharp-error-handling
description: Design, implement, or review C# exception handling, recovery, cancellation, and structured logging with Serilog.
---

# C# Error Handling

Apply when designing, changing, or reviewing how a C# application responds to failure. For root cause investigation, use `csharp-debugging`. Inspect the existing contracts, logging setup, target framework, and C# version before choosing APIs. Use the sections relevant to the operation.

## 1. General Error-Handling Principles

- Define success, failure, cancellation, and the state in which the next operation may begin. Identify who can recover, who records diagnostics, and who informs the user.
- Preserve the cause, protect data, and prevent false success. When safe continuation is uncertain, restrict the affected operations and explain the required recovery.
- Apply `csharp-clean-code` for readability. Respect established behavior and legacy .NET Framework constraints.

## 2. Error Classification

| Condition | Response |
| --- | --- |
| Invalid input | Identify the field and correction |
| Expected business outcome | Return the appropriate domain result |
| Missing or invalid configuration | Explain the prerequisite and block dependent work |
| Communication failure | Identify the affected connection and recovery options |
| Timeout | Determine whether the operation is still active |
| Persistence or resource failure | Preserve unsaved information and prevent data loss |
| Requested cancellation | Stop cooperatively and finish cleanup |
| Unexpected defect | Capture diagnostics and assess whether continuation is safe |
| Critical failure | Restrict affected operations and require intervention |

Preserve these distinctions across layers. A declined order, invalid input, and an unavailable payment service require different responses.

## 3. When to Use Exceptions

- Use exceptions for violated programming contracts and failures that prevent an operation from fulfilling its contract.
- Represent ordinary business decisions through values or results. An item being out of stock can be a valid business outcome.
- Use validation feedback and existing `Try` patterns for expected input failures. Preserve the API's established failure contract unless a change is requested.

## 4. Specific Exception Types

- Select the most precise applicable framework type. Use `ArgumentNullException`, `ArgumentException`, or `ArgumentOutOfRangeException` with `nameof` for invalid arguments.
- Distinguish invalid state, disposed objects, unsupported operations, timeouts, cancellation, missing files, access failures, and other I/O failures.
- Avoid throwing `Exception`, `SystemException`, or `ApplicationException` directly. Preserve types callers rely on.

## 5. Where to Catch Exceptions

- Catch where the code can recover, translate a failure, make a meaningful decision, or report it at a boundary. Let other exceptions propagate to the appropriate owner.
- Keep the protected block narrow. Use disposal or `finally` when cleanup is the only requirement. Omit handlers that simply rethrow.
- Reserve broad catches for boundaries with an explicit policy for unexpected failures.

## 6. Exception Handling by Application Layer

| Owner | Responsibility |
| --- | --- |
| Domain | Protect invariants and express business outcomes |
| Application service | Coordinate recovery, cleanup, and the operation result |
| Infrastructure | Preserve technical context and translate external failures when helpful |
| Presentation | Communicate actionable feedback and restore appropriate UI state |
| Application boundary | Record unexpected failures and coordinate last-resort recovery or shutdown |

Keep dialogs and UI controls out of domain, application, and infrastructure code. Pass meaningful outcomes to the presentation layer.

## 7. Stack Traces and Original Exceptions

- Use `throw;` inside a catch block to rethrow the current exception. Avoid `throw exception;`, which obscures the original throw site.
- When translating a failure, supply the original exception as the inner exception. Preserve diagnostic context across execution boundaries.
- Wrap only when the new type or context helps the caller act. For example, a document importer may translate an I/O failure as follows.

```csharp
catch (IOException exception)
{
    throw new DocumentImportException(
        "Unable to read the document.",
        exception);
}
```

## 8. Custom Exception Classes

- Introduce a custom exception when callers need to distinguish an application-specific failure that framework types cannot represent adequately.
- Use a descriptive `Exception` suffix and an appropriate base type. Support an inner exception and expose stable, useful properties when callers need them.
- Keep the type near its owning feature or contract. Respect framework compatibility and avoid deep hierarchies or one exception per message.

## 9. Preventing Silently Swallowed Exceptions

- Never silently discard unexpected failures. Avoid empty catches and fallback values such as zero, `false`, or an empty collection that conceal an unsuccessful operation.
- An expected failure may be handled locally when the recovery behavior is defined. Document unusual intentional suppression and preserve any information required by the caller.

## 10. Exception Filters and Specific Catch Blocks

- Catch specific recoverable exceptions before broader ones. Keep filters simple and free of side effects.
- Filter on conditions that identify the correct handling path, such as the relevant cancellation request. Let unrelated failures propagate.
- Avoid branching on localized exception message text. Prefer types, documented error codes, and structured properties.

## 11. Input Validation and Guard Clauses

- Guard required dependencies, arguments, configuration, and prerequisites before performing dependent work.
- Validate incoming data and use culture-appropriate parsing. Check range, units, and non-finite values when required, even after parsing succeeds.
- Keep business validation authoritative outside the UI. Provide local feedback for invalid user input without duplicating the business rules.

## 12. Asynchronous Exception Handling

- Await operations whose completion matters. Return `Task` or `Task<T>` so callers can observe failures. Reserve `async void` for required callbacks and event handlers with an explicit failure boundary.
- Give background work an owner that observes failures, coordinates cancellation, and waits for cleanup before disposing dependencies.
- Avoid blocking with `.Wait()` or `.Result`. Respect UI synchronization requirements and report success only after required asynchronous work completes.

## 13. Cancellation Handling

- Propagate the relevant tokens. Distinguish user cancellation, shutdown, and timeout according to the operation's contract. Check the originating source when linked tokens are involved.
- Treat expected cancellation as a separate outcome. Preserve cancellation semantics for callers. Avoid logging it as a critical failure.
- Finish required cleanup before enabling another operation. Report cleanup failures even when the original operation was cancelled.

## 14. Timeout Handling

- Bound operations that may otherwise wait indefinitely. Specify units and record the operation and elapsed or configured duration.
- A wait timeout does not establish that the underlying work stopped. Check whether a service call, write, or background task may still complete.
- Resolve uncertain state before retrying, releasing resources, or starting conflicting work. Investigate delays before changing timeouts.

## 15. Retry Policies and Transient Failures

- Retry only known transient failures when repeating the operation is safe. For a write or remote request with an unknown outcome, reconcile the previous attempt first.
- Assign one retry owner. Bound attempts and total duration, use appropriate backoff, and honor cancellation during waits.
- Avoid automatic retries for invalid input, configuration errors, programming defects, or unresolved authentication failures. Preserve the final exception and relevant attempt history.

## 16. Resource Management and Cleanup

- Release owned resources on success, failure, and cancellation. Use `using`, supported `await using`, or `finally` as appropriate. Respect ownership of injected and shared resources.
- Account for partial initialization. Stop dependent work and callbacks before releasing resources in the required order.
- If both the operation and cleanup fail, preserve both causes. Surface any resulting unsafe state and retain the original diagnostics. Avoid cleanup exceptions silently replacing the initial failure.

## 17. Application State Recovery

- Restore control availability from actual prerequisites. Preserve user input, identify stale results, and keep incomplete work visibly incomplete.
- After a disconnect, disable dependent operations and offer reconnection. After a failed save, preserve the unsaved outcome and provide a safe recovery path.
- Never restore Ready solely because execution left a `finally` block. Verify required cleanup and connection state first.

## 18. Logging Standards

- For new C# applications, default to **Serilog** as the structured logging provider behind `Microsoft.Extensions.Logging`. Prefer constructor-injected `ILogger<T>` in application code. Preserve established logging implementations unless migration is requested.
- Configure logging once at application startup. Choose integration and sink packages compatible with the host and target framework. Avoid duplicate providers and unrelated package changes.
- For local desktop diagnostics, prefer rolling files in an appropriate writable location. Define rotation, size limits, bounded retention, and access according to deployment requirements. Keep diagnostic logs separate from authoritative production records.
- Use stable message templates with named properties. Pass the exception object when safe, preserving its stack and inner exceptions. Avoid interpolation that discards structured fields.
- Assign ownership of shutdown flushing and disposal. Handle logging failures without recursive logging or masking the original operation failure.

Example at the boundary responsible for reporting a failed save, using an injected Microsoft logger and a non-sensitive execution identifier

```csharp
_logger.LogError(
    exception: exception,
    message: "Failed to save results for execution {ExecutionId}",
    args: new object[] { executionId });
```

## 19. Logging Severity Levels

Choose severity by operational impact. The following levels use `Microsoft.Extensions.Logging` terminology.

| Level | Intended use |
| --- | --- |
| Trace | Detailed execution sequence when enabled |
| Debug | Diagnostic state and parsing details |
| Information | Significant normal operations and expected outcomes |
| Warning | Recoverable disruption, such as a transient retry |
| Error | An operation failed, such as an unconfirmed save |
| Critical | Severe failure requiring immediate attention, such as unsuccessful required shutdown |

Avoid high-frequency informational noise. Routine validation, expected cancellation, and a valid failed product evaluation do not by themselves indicate application errors.

## 20. Duplicate Exception Logging

- Record an exception once at the boundary that owns its handling. Avoid logging and rethrowing at every layer.
- Add distinct operational events only when they provide new information. Correlate retry summaries, final failure, and separate cleanup failures without repeating the same stack trace.
- Ensure an unexpected propagated failure still reaches a reporting boundary.

## 21. Diagnostic Context and Traceability

- Include the relevant operation, feature, and execution or correlation ID. Add units, timeout duration, or retry count when useful.
- Keep property names consistent across related events. Preserve permitted raw diagnostics when needed for investigation. Avoid dumping unrelated objects or entire payloads.

## 22. Sensitive Information and Secure Error Handling

- Exclude passwords, tokens, keys, and credential-bearing connection strings from logs, dialogs, and exported diagnostics. Inspect exception details and nested data for sensitive content before recording them.
- Redact sensitive values and limit collection to necessary context. Keep raw queries, internal paths, and stack traces out of routine user messages.
- Respect access, privacy, and retention requirements for stored and exported diagnostics.

## 23. User-Facing Error Messages

- Explain what happened, what was affected, and the next safe action. Use plain, consistent language without blame or unsupported recovery claims.
- State whether a write succeeded, failed, or remains unconfirmed. For example, “The save could not be confirmed. Check your order history before submitting again.”
- Keep detailed diagnostics separate. Include a safe reference ID when it helps support locate the failure.

## 24. Error Presentation by Severity

- Match the caller's error contract. For example, preserve an API's response format, a command-line tool's exit codes, or a library's documented exceptions.
- For WinForms and Avalonia screens, apply `desktop-ui-design`. Use field-level messages for input problems, persistent banners for lost connections, and result indicators for operation outcomes.
- In a UI, keep consequential connection or persistence failures visible with recovery actions. Reserve blocking notifications for decisions or conditions that prevent safe continuation.
- Avoid repeated or stacked dialogs. Combine text with visual indicators and preserve keyboard access.

## 25. WinForms Error Handling

- Apply `winforms-development`. Handle asynchronous event failures at the UI boundary. Restore appropriate control state on the UI thread and prevent duplicate execution during recovery.
- Use `ErrorProvider` for field-level errors where appropriate. Supply a valid owner for modal dialogs and avoid updating or displaying dialogs on disposed forms.
- Coordinate closure with active work and preserve Designer compatibility. Keep runtime recovery code outside Designer-generated initialization.

## 26. Avalonia and MVVM Error Handling

- Apply `avalonia-development`. Expose error and busy state through observable properties. Use `ObservableValidator` where appropriate and clear resolved errors.
- Observe asynchronous command failures. Refresh dependent command availability after recovery and coordinate dialogs through the existing interaction service.
- Keep concrete windows out of ViewModels and business recovery logic out of AXAML code-behind.

## 27. Database and File Operation Failures

- Confirm commits before announcing success. Roll back incomplete transactions when appropriate. If a commit outcome is unknown, reconcile it before repeating the write.
- Distinguish missing, inaccessible, malformed, and unwritable files. Preserve unsaved input and valid existing configuration.
- When supported, write and validate a temporary file before replacing existing data. Avoid deleting or overwriting records as a recovery shortcut.

## 28. Global and Unhandled Exception Handling

- Use framework-appropriate application handlers as a last opportunity for diagnostics. Register once and coordinate reporting to avoid duplicate notifications.
- Assess whether state remains trustworthy. Coordinate controlled shutdown when safe continuation cannot be established. Some fatal failures preclude recovery or reliable logging.
- Keep local recovery at the operation boundary. Avoid treating a global handler as permission to resume after any exception.

## 29. Application Startup and Shutdown

- Validate mandatory configuration early. Distinguish required dependencies from optional features. Prevent dependent execution after incomplete initialization and release partially acquired resources.
- Keep startup failures actionable even when normal logging initialization fails. Avoid automatic restart loops.
- During shutdown, coordinate background work, resource cleanup, unsaved data, and final diagnostics. Preserve secondary failures without losing the first cause.

## 30. Avoiding Overengineering

- Prefer straightforward handlers and established conventions. Extract common recovery logic only when repeated behavior genuinely belongs together.
- Avoid universal result wrappers, exception factories, middleware pipelines, and blanket method wrappers without a demonstrated need. Keep the recovery decision visible at its owner.

## 31. Prohibited Error-Handling Patterns

- Never suppress unexpected failures, fabricate data, disable protections, or weaken assertions to obtain a successful outcome.
- Avoid indiscriminate catches, generic exception replacement, `throw exception;`, duplicate logging, raw exception dialogs, and sensitive diagnostic output.
- Avoid infinite retries, arbitrary sleeps, unexplained timeout increases, and replaying consequential operations with unknown outcomes.

## 32. Testing and Regression Verification

- Build and run relevant existing tests when available. Check the failure, subsequent successful operation, cancellation, timeouts, partial initialization, cleanup, diagnostic preservation, and absence of false success as applicable.
- Follow `csharp-unit-testing`. Get explicit approval before creating or modifying tests, creating test projects, or adding testing dependencies. A direct request covers its stated scope. Running existing tests requires no additional test approval.
- Recommend focused regression scenarios only when valuable. Default to NUnit for approved new C# test projects. Continue independent work if tests are declined.

## 33. Error-Handling Completion Checklist

- Check failure classification, handling boundaries, exception types, original diagnostic context, and distinct cancellation semantics.
- Verify logging ownership, severity, traceability, redaction, and actionable user feedback. Review provider configuration and retention when logging changes.
- Check state restoration, resource ownership, bounded retries and timeouts, and data integrity.
- Review for regressions and unintended behavior changes. Report checks performed, actual results, assumptions, and recovery paths that remain unverified.
