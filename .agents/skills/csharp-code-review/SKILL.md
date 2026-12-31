---
name: csharp-code-review
description: Review C# changes for correctness, readability, maintainability and regressions.
---

# C# Code Review

Apply only when reviewing C# changes. Leave files unchanged unless the user explicitly requests edits. Lead with actionable findings ordered by severity.

## Review Scope and General Principles

- Establish the requested scope, intended behavior, target framework, C# language version, and project conventions.
- Inspect the diff, surrounding implementation, callers, dependencies, and relevant tests. Trace what the code actually does, even when names or comments suggest otherwise.
- Distinguish regressions from pre-existing issues. In a change review, focus on problems introduced or exposed by the change. Label relevant pre-existing issues separately.
- Prioritize correctness, safety, data integrity, and reliability over cosmetic issues. Recommend the smallest correction that addresses the cause.

## Correctness and Logical Errors

- Trace success, failure, and early exits. Check inverted conditions, missing branches, unreachable code, and unintended side effects.
- Exercise nulls, empty collections, invalid inputs, index bounds, and values at and just beyond inclusive or exclusive limits.
- Check execution order, short-circuit evaluation, stale or reused values, and unintended state changes. Verify that early returns preserve required cleanup, persistence, and state restoration.

## Human Readability and Clean Code

- Apply `csharp-clean-code` to handwritten C#. Look for misleading names, unexplained abbreviations, deep nesting, duplication, and methods with unrelated responsibilities.
- Identify expressions that obscure execution order. Suggest intermediate variables when they make behavior easier to follow or debug.
- Flag abstractions, indirection, or premature optimizations that add concrete maintenance costs. Group repeated style violations under one finding with representative locations.
- Skip style-only findings in `*.Designer.cs` and `*.resx`. Review functional changes in those files.

## Exception Handling and Error Recovery

- Check for swallowed failures, misleading success messages, and incorrect return values. Verify that handling occurs where the application can recover or report the problem.
- Distinguish cancellation from failure. Preserve diagnostic context and stack traces. Check whether cleanup exceptions can hide the original failure.
- Verify that partial failures leave the application in a consistent, recoverable state.

## Asynchronous Programming and Concurrency

- Trace blocking calls such as `.Wait()` and `.Result` for deadlocks and UI freezes. Check unawaited operations, unobserved exceptions, and `async void` outside event handlers or required callbacks.
- Follow cancellation tokens through dependent operations. Check for races, unsafe shared state, and overlapping executions of operations that must run exclusively.
- Check whether background work can outlive its owner or update disposed controls.

## Resource Management and Ownership

- Establish who owns each resource before recommending disposal, especially for injected or shared instances.
- Check files, database connections, streams, and other disposable resources for leaks, use after disposal, and incorrect cleanup order on success, failure, and cancellation.
- Check whether event subscriptions, timers, or long-lived references keep objects alive beyond their intended lifetime.

## Numeric Calculations and Precision

- Verify units, conversion factors, constants, and inclusive or exclusive limits against the specification. Identify assumptions when the specification is unavailable.
- Check integer division, truncation, overflow, precision loss, and rounding. Verify whether evaluation requires full precision before display rounding.
- Trace missing values, `NaN`, and infinities through validation and business decisions.

## WinForms Review

- Apply `winforms-development` to forms and UserControls. Verify that static controls, layout, properties, and event wiring remain Designer-compatible in `*.Designer.cs`.
- Check constructor safety at design time, duplicate event subscriptions, and business rules embedded in handlers.
- Check UI thread blocking, cross-thread control access, and form closure during background work. Verify control state after success, failure, and cancellation.
- Report build results and Visual Studio Designer verification separately.

## Architecture and Maintainability

- When the project uses Clean Architecture, explain misplaced responsibilities and incorrect compile-time dependencies separately from runtime calls.
- Check for business rules coupled to UI controls, external services, or storage, duplicated rules that may diverge, circular references, and dependencies that prevent isolated tests.
- Respect project scale and existing boundaries. Recommend a pattern only when it solves a specific problem.

## Framework and Backward Compatibility

- Check changed code and proposed fixes against the target framework, C# version, available APIs, and package versions, including legacy .NET Framework.
- Trace effects on callers, public contracts, existing configuration, serialized data, and database schemas.
- Check dependency versions and platform architecture when relevant. Avoid unrelated framework migrations.

## Unit Testing and Regression Coverage

- Apply `csharp-unit-testing` when reviewing tests. Check changed behavior across normal cases, boundaries, invalid inputs, failures, and cancellation.
- Ask whether the assertions would fail if the implementation were broken. Identify nondeterminism, arbitrary delays, and unnecessary external dependencies.
- Suggest a focused regression scenario for significant defects when practical. State the triggering input and expected outcome. A review request alone does not authorize test edits.
- Get explicit user approval before writing or modifying tests, creating test projects, or adding testing packages or dependencies. An explicit request counts as approval for the requested scope. Do not ask again for work already authorized.
- When a test would protect meaningful behavior, briefly explain the scenario and its value before asking. Skip routine test suggestions for trivial changes. Without approval, leave tests untouched and continue the requested work. Running existing tests requires no additional approval.

## Security and Sensitive Information

- Check for hardcoded credentials, API keys, and secrets in connection strings. Identify sensitive data exposed through logs or errors. Redact secret values in findings.
- Check external input validation, database query construction, file-path handling, and authorization for sensitive operations.

## Finding Severity and Prioritization

Use impact and likelihood to assign severity. State uncertainty separately.

| Severity | Criteria | Example |
| --- | --- | --- |
| Critical | Immediate risk of severe harm or major data loss | A cleanup query deletes records for every account |
| High | Significant functional failure or incorrect business outcome | A failed payment marks an invoice as paid |
| Medium | Meaningful reliability or maintenance problem | Cancellation prevents the next request from starting |
| Low | Minor defect or localized maintenance cost | Two copies of a limit rule must be kept in sync |
| Suggestion | Optional improvement | A clearer local variable name |

## Review Output Format

- Start each finding with its severity, a descriptive title, and the relevant file and line number or range. Use the nearest identifiable symbol if line numbers are unavailable.
- Explain the triggering conditions, evidence, and impact. Give a concrete correction and a verification step when applicable.
- List confirmed defects first in severity order. Separate plausible risks, open questions, and optional suggestions. Omit empty categories.
- If no actionable findings remain, say so. Finish with checks performed, results, assumptions, and any gaps in verification.

## Review Discipline

- Support each finding with a reachable scenario or concrete maintenance cost. Identify any missing evidence needed to confirm a risk.
- Report each root cause once. Avoid speculative findings, personal preferences presented as defects, unrelated refactoring, and rewrites that add complexity without a clear benefit.

## Examples

The following findings use illustrative file names and line numbers.

### High — Invalid scores bypass validation

`ScoreValidator.cs:42–49` rejects scores only when `score < minimumScore || score > maximumScore`. Both comparisons are false for `double.NaN`, so an invalid score enters the ranking.

Reject non-finite scores before comparing limits. Verify the behavior for `NaN`, both infinities, and values exactly at each boundary.

### High — A failed save appears successful

`OrderService.cs:80–88` catches a failed save with `catch (Exception) { }` and then returns success. A customer could receive confirmation for an order that was never stored.

Propagate the error to the caller and confirm the order only after persistence succeeds. Simulate a write failure and verify that no confirmation is issued.

## Completion Checklist

- Confirm that the review covers the requested scope, relevant requirements, and project conventions.
- Recheck findings against the implementation and consolidate duplicates.
- Run the relevant build and tests when available. Report actual outcomes, failures, and skipped checks with reasons. Never claim verification that was not performed.
