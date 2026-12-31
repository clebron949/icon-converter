---
name: csharp-debugging
description: Diagnose C# defects, exceptions, build failures, freezes, and regressions. Implement and verify focused fixes when requested.
---

# C# Debugging

Apply only when investigating or correcting a C# problem. Identify the requested mode in section 25 first. Use section 27 as the workflow and consult the relevant diagnostic sections for the affected code.

## 1. General Debugging Principles

- Understand the failure before editing. Base conclusions on execution evidence, diagnostics, or a demonstrable code path.
- Match the user's requested scope. For diagnosis or advice alone, leave files unchanged. For requested fixes, address the underlying problem while preserving unrelated behavior and user edits.
- Respect the existing architecture, target framework, language version, and public contracts.

## 2. Expected and Actual Behavior

- Describe the expected outcome and the observed deviation. Check requirements, callers, and prior behavior to distinguish a defect from a misunderstood requirement.
- Identify the trigger, inputs, application state, environment, lifecycle phase, frequency, and last known working version when available.
- Ask for missing information only when it materially affects the diagnosis and cannot be obtained from available evidence.

## 3. Problem Reproduction

- Attempt the smallest safe reproduction. Record the steps, configuration, inputs, expected result, and actual failure so the same scenario can be repeated after a fix.
- Run relevant existing tests before changes when practical. Prefer recorded responses and existing simulations for external dependencies.
- When execution is unavailable, trace the code and available logs. Explain which conclusions static inspection supports and which still require runtime verification.

## 4. Root Cause Analysis

- Work backward from the symptom to the earliest incorrect operation, invalid assumption, or missing prerequisite. Explain the mechanism linking it to the reported outcome.
- For example, if `prices.Average()` throws on an empty sequence, check loading, cancellation, filtering, and premature clearing. Substituting zero could make a failed query look like a valid average.
- Establish the intended handling of invalid state before choosing where to correct it.

## 5. Evidence-Based Debugging

| Confidence | Evidence |
| --- | --- |
| Confirmed | Reproduction, diagnostics, or a conclusive code path establishes the mechanism |
| Probable | Strong evidence supports the explanation but a material check is missing |
| Possible | A plausible explanation remains to be tested |
| Unknown | Available evidence cannot distinguish the causes |

- Rank plausible causes and choose a check that distinguishes them. Record contradictory evidence and discard explanations it rules out.
- Separate confidence in the diagnosis from verification of a correction. If uncertain, identify the missing observation and avoid speculative edits.

## 6. Execution Flow Analysis

- Trace the entry point through callers, dependencies, state transitions, and returned results. Check ordering, repeated calls, early exits, initialization, cleanup, and failure propagation.
- For an incorrect order total, trace inputs through validation, discount calculation, persistence, and display. Compare the value at each boundary to locate the first divergence.

## 7. Exceptions and Stack Traces

- Inspect the exact exception type, message, relevant properties, inner exceptions, and complete available stack trace. Locate the original throw and the application call that supplied the failing input.
- Check wrapping, rethrows, and handlers that hide failures. Preserve useful diagnostic context. Use `throw;` to rethrow the current exception inside a catch block.
- Catch only where recovery, translation, or reporting serves a purpose. Avoid logging the same failure at multiple boundaries.

## 8. Variable Values and Application State

- Compare relevant values immediately before and after the suspect operation. Inspect initialization, ownership, object identity, shared references, unexpected mutations, and setter side effects.
- Compare the first and subsequent runs. Check stale fields, retained results, collection clearing, replaced instances, duplicate subscriptions, and missed state restoration.

## 9. Conditional Logic and Control Flow

- Check negations, `&&` versus `||`, precedence, short-circuiting, equality at limits, and off-by-one errors. Evaluate representative inputs for each branch.
- Trace loop initialization and termination, missing switch cases, unreachable branches, and guard clauses that bypass cleanup or persistence.
- When `minimum <= maximum`, the condition `count >= minimum || count <= maximum` accepts every integer. Confirm the intended range and inclusivity before changing the condition.

## 10. Null References and Invalid Data

- Determine whether absence is permitted. Trace nulls through construction, dependency injection, asynchronous initialization, lookups, configuration, and deserialization.
- Correct the source of invalid data when possible. Avoid arbitrary fallback values, repeated defensive checks, or null-forgiving operators that conceal an unmet contract.

## 11. Asynchronous Programming and Concurrency

- Follow task creation, awaits, continuations, synchronization contexts, and exception observation. Inspect blocking waits, lock ordering, shared state, and overlapping calls.
- Check whether callbacks outlive their owners or dependent operations run before prerequisites complete. Use completion signals or explicit synchronization to resolve demonstrated races.
- Avoid adding sleeps or arbitrary delays as a timing workaround.

## 12. Cancellation and Background Operations

- Trace each cancellation source from creation through propagation, cancellation, completion, and disposal. Check whether work observes the token and releases resources before the next run.
- If the second run exits immediately, inspect whether it inherits a previously cancelled token. Verify repeated execution after cancellation.
- Distinguish cancellation from failure. Check UI restoration, pending callbacks, and shutdown coordination before disposing dependencies.

## 13. WinForms Debugging

- Apply `winforms-development`. Inspect constructors, `InitializeComponent()`, lifecycle events, Designer wiring, control creation order, and disposal.
- For duplicate execution, compare Designer registration with constructor and lifecycle subscriptions. Preserve the Designer-managed registration when removing a redundant handwritten subscription.
- Trace message-loop blocking, cross-thread access, late updates, and disabled controls. Check `BindingSource`, grid column mappings, layout containers, anchoring, docking, and DPI where relevant.
- Preserve Designer compatibility, existing names, and unrelated appearance. Verify Designer opening separately from compilation.

## 14. Avalonia and MVVM Debugging

- Apply `avalonia-development`. Verify runtime `DataContext`, binding path and mode, template scope, `x:DataType`, and compiled binding diagnostics.
- Check ViewModel construction, injection, generated properties and commands, dependent notifications, `CanExecute` refreshes, and collection and item notifications.
- With CommunityToolkit.Mvvm, assigning `_statusMessage` directly bypasses the generated `StatusMessage` setter. Check whether changes to command inputs trigger reevaluation.
- Inspect UI-thread access, repeated activation, subscription cleanup, navigation, and dialog ownership. Preserve MVVM boundaries when correcting defects.

## 15. Numeric Calculations and Precision

- Inspect raw values before display formatting. Check units, conversion factors, integer division, types, truncation, overflow, culture, precision, rounding, and midpoint behavior.
- Compare results with independent expected values. Inspect inclusive and exclusive limits, missing values, `NaN`, and infinities.
- A score of 89.96 may display as 90.0 while remaining below a threshold of 90. Verify which value the rule uses before changing the comparison.

## 16. Database and Persistence Debugging

- Prefer read-only diagnostics. Verify the target database, identifiers, parameter values, mappings, null handling, conversions, affected row counts, and duplicate writes without exposing credentials or sensitive data.
- Trace connection lifetime, commits, rollbacks, and how persistence errors reach the caller. Check for success reported before a required commit.
- Protect existing records and schemas. Obtain approval before potentially destructive database operations. Never clear production data as a troubleshooting shortcut.

## 17. Configuration and Environment Debugging

- Compare working and failing environments. Check framework and C# versions, Debug versus Release, compilation symbols, process architecture, operating system, and deployment artifacts.
- Trace configuration sources and overrides, working directories, relative paths, permissions, resources, package versions, and native dependencies. Redact secrets.
- Isolate the relevant difference before changing configuration or upgrading dependencies.

## 18. Build and Compilation Errors

- Read complete diagnostics. Identify the earliest meaningful error and separate cascading messages. Inspect project references, namespaces, restoration, target compatibility, conditional symbols, and nullable settings.
- For missing generated members, check package references, generator diagnostics, partial declarations, supported signatures, and generated names. Correct the source or configuration and rebuild.
- Preserve functionality and warning policies. Avoid editing generated output to hide its source problem.

## 19. Performance and Application Freezes

- Distinguish crashes, slow work, UI starvation, and deadlocks. Inspect thread stacks, waits, message processing, and synchronous I/O during the symptom when possible.
- Measure the suspected operation. Check event frequency, repeated network or database calls, large collections, refresh rates, memory growth, and resource leaks.
- Compare equivalent workloads before and after a change. Confirm correctness alongside responsiveness. Avoid introducing concurrency without identifying the bottleneck.

## 20. Diagnostic Logging and Temporary Instrumentation

- Use existing diagnostics first. When edits are authorized, add targeted observations around the suspected boundary. Record operation names, safe identifiers, transitions, values, and units as relevant.
- Avoid sensitive data, debug message boxes, excessive output, new logging frameworks, and probes that change timing or repeat external calls.
- Remove temporary instrumentation after diagnosis unless requested as a deliverable. Keep permanent diagnostics only when justified by the correction.

## 21. Minimal and Focused Corrections

- Apply `csharp-clean-code` to handwritten changes. Use `csharp-refactoring` when a focused structural change is necessary.
- Fix the demonstrated cause at the appropriate boundary. Preserve user modifications, contracts, working features, and unrelated names, formatting, and layout.
- Avoid class rewrites and architecture changes for localized defects. Explain any necessary behavior change beyond the reported scenario.

## 22. Failed Fixes and Repeated Debugging Attempts

- Verify each meaningful correction against the original scenario. If it fails, record the outcome and determine which assumption it challenges.
- Remove only your own ineffective changes that serve no remaining purpose. Preserve user work and independent successful corrections.
- Revisit the evidence and choose a different discriminating check. Avoid accumulating speculative changes or repeating a rejected approach. Confirm the expected outcome even when the original exception disappears.

## 23. Prohibited Debugging Patterns

- Never bypass validation, cancellation, or thread checks to make a symptom disappear. Avoid empty catches, fabricated defaults, `Application.DoEvents()`, unexplained timeout increases, and arbitrary delays.
- Avoid globally disabling warnings or compiled bindings, deleting configuration, changing frameworks, or removing working behavior to get a clean run.
- Never remove or weaken failing tests to claim success. Do not report a hypothesis as established or an unverified correction as resolved.

## 24. Testing and Regression Verification

- Build affected projects and run relevant existing tests when possible. Repeat the original failure scenario and check normal behavior, boundaries, callers, repeated runs, cancellation, cleanup, startup, and shutdown as applicable.
- Verify Visual Studio Designer compatibility, Avalonia preview, and runtime behavior separately where relevant. Identify simulated results and unverified checks.
- Follow `csharp-unit-testing`. Get explicit approval before writing or modifying tests, creating test projects, or adding testing dependencies. A direct request covers its stated scope. Running existing tests requires no additional test approval.
- Suggest a focused regression scenario when valuable. Continue independent debugging if new tests are declined. Default to NUnit for approved new C# test projects and preserve existing frameworks unless migration is requested.

## 25. Debugging Modes

| User intent | Response |
| --- | --- |
| Explain why, find a bug, or inspect an exception | Investigate and report evidence. Leave files unchanged. |
| Recommend a fix | Explain the proposed correction and verification plan without editing. |
| Debug and fix, or fix an issue | Diagnose, implement the focused correction, and verify. |
| Add diagnostic logging | Add scoped instrumentation and explain how to interpret it. |
| A previous fix failed | Reevaluate the failed hypothesis and continue within the authorized scope. |

## 26. Debugging Completion Report

- Keep simple reports concise. For significant problems, describe the expected and observed behavior, triggering conditions, cause or leading hypothesis, confidence, and supporting evidence.
- Identify corrections and affected files when applicable. Report actual verification results, existing failures, missing checks, remaining risks, and any unresolved questions.

## 27. Recommended Debugging Workflow

1. Establish the requested mode, reported symptom, and expected behavior.
2. Inspect relevant code and dependencies. Reproduce safely when practical and gather baseline evidence.
3. Trace the execution flow, compare plausible causes, and identify the earliest demonstrated divergence.
4. If a fix is requested, make the smallest supported correction. Otherwise report the diagnosis or recommendation.
5. Repeat the original scenario, check for regressions, and review the final diff using `csharp-code-review` where relevant.
6. Report the evidence, outcome, and remaining uncertainty.
