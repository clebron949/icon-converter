---
name: csharp-documentation
description: Write, update, or review C# XML documentation, code comments, Markdown project documentation, and user guides.
---

# C# Documentation

Apply when writing, updating, or reviewing C# documentation. Start with the reader's task. Put caller contracts in XML documentation, local reasoning beside the code, and workflows that span multiple components in Markdown. Use only the sections relevant to the change.

## 1. Prioritize Self-Documenting Code

- When implementing code, choose names and control flow that make the operation clear. Avoid comments that merely restate a declaration or statement.
- During documentation-only work, preserve signatures and behavior. Flag misleading names separately when they obscure a contract.

## 2. Write for the Reader

- Default to clear, professional English. Use complete sentences, consistent terminology, and the names readers will encounter in the application or API.
- Expand unfamiliar abbreviations on first use. Match the project's language and the reader's level of technical knowledge.

## 3. Explain Why Decisions Were Made

- Explain the business rule, technical limitation, compatibility requirement, or ordering constraint that a future maintainer might otherwise remove.
- For example, explain why an import preserves empty fields when their positions matter.

```csharp
// Empty fields preserve column positions in the fixed export format.
string[] fields = line.Split('|');
```

## 4. Keep Documentation Synchronized

- Update affected XML comments, examples, feature guides, and user instructions alongside changes to behavior, defaults, or workflows.
- Correct misleading statements and remove obsolete comments in the affected area. Link to the authoritative description when several documents need the same information.

## 5. Verify Claims Before Documenting Them

- Inspect the implementation, callers, configuration, existing tests, and relevant specifications. Check which versions and environments the evidence covers.
- Distinguish observed behavior from intended behavior when they disagree. Identify assumptions and unresolved questions. Never invent rationale, business rules, or timing requirements.

## 6. Choose Which Contracts Need XML Documentation

Use `///` documentation for caller-facing contracts. Honor stricter project requirements, including existing documentation warnings.

| Member | Default |
| --- | --- |
| Public library types and public members | Document every exposed contract. |
| Public interfaces and their members | Document the shared contract. |
| Public application services and methods | Prefer documentation, especially across feature boundaries. |
| Domain models, enums, and enum values | Explain business meaning, special states, and constraints where useful. |
| Constructors and properties | Explain initialization requirements, units, side effects, or unusual behavior. |
| Internal types and private methods | Document only when the contract needs explanation. |
| Event handlers and self-explanatory data transfer properties | Normally omit boilerplate. |
| Generated members | Leave generated output untouched. |

Apply the public API and interface requirements first, including for simple members in those contracts.

## 7. Write Useful Summaries

- Start with a concise `<summary>` describing the member's purpose or observable behavior. Make the first sentence useful on its own in IntelliSense.
- Prefer “Returns the most recent saved revision of the document.” over “Gets the document.” when that ordering is guaranteed.

## 8. Explain Parameters

- Use `<param>` and `<typeparam>` with the exact declared names. Describe valid ranges, units, formats, nullability, special values, and generic constraints where relevant.
- Explain what happens when an optional argument is omitted and what a cancellation token can interrupt. Avoid repeating the parameter type.

## 9. Explain Return Values

- Use `<returns>` to explain how callers interpret the result. For asynchronous operations, describe the result available on successful completion.
- Distinguish missing records from failed queries, `null` from empty collections, zero from an unavailable value, and an accepted request from completed work.

## 10. Document Expected Exceptions

- Use `<exception cref="...">` for exceptions callers can encounter as part of the contract. State the specific condition for each validation, cancellation, timeout, or operational failure.
- Verify which exceptions propagate, are translated, or are handled internally. Omit handled exceptions and speculative lists of dependency failures.

## 11. Put Additional Context in Remarks

- Use `<remarks>` for initialization order, thread safety, concurrency, performance costs, side effects, transaction boundaries, and resource ownership.
- State who closes or disposes a resource when ownership could be unclear. Keep critical prerequisites visible to callers.

## 12. Use Standard XML Tags Consistently

- Follow the [C# XML documentation tag reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags). Choose the tags that help the reader.
- Use `<value>` for property semantics, `<see cref="..."/>` for inline references, `<seealso cref="..."/>` for related APIs, and `<paramref name="..."/>` for parameters.
- Use `<c>` for inline code and `<example>` with `<code>` for longer examples. Escape XML-sensitive characters in text and code snippets.

## 13. Keep Shared Contracts on Interfaces

- Describe common behavior on the interface. Use `<inheritdoc/>` on implementations when the project's documentation tools support it.
- Add implementation-specific details where they matter. Check the rendered result when combining inherited and local documentation. Flag implementations that conflict with the shared contract.

## 14. Provide Examples for Complex APIs

- Show the shortest correct usage when the signature alone leaves initialization, call order, cancellation, transactions, validation, or cleanup unclear.
- Include required setup and disposal, or identify the context assumed by a fragment. Label illustrative values. Match the target framework and available APIs.

This illustrative interface member documents one-based pagination, cancellation, and the result for a page beyond the end of the list.

```csharp
/// <summary>
/// Retrieves a page of orders, newest first.
/// </summary>
/// <param name="pageNumber">The page number, starting at 1.</param>
/// <param name="cancellationToken">A token used to cancel the query.</param>
/// <returns>The orders on the requested page, or an empty list if none remain.</returns>
/// <exception cref="ArgumentOutOfRangeException">
/// <paramref name="pageNumber"/> is less than 1.
/// </exception>
/// <exception cref="OperationCanceledException">
/// The query was canceled.
/// </exception>
/// <remarks>Each page contains at most 25 orders.</remarks>
Task<IReadOnlyList<Order>> GetOrdersAsync(
    int pageNumber,
    CancellationToken cancellationToken);
```

## 15. Use Inline Comments Sparingly

- Reserve `//` comments for local reasoning behind non-obvious calculations, business decisions, workarounds, or execution order.
- Explain what would go wrong if a surprising step were changed. Skip line-by-line narration and repeated summaries.

## 16. Keep Comments with Their Statements

- Place comments immediately above the relevant code at the same indentation. Avoid long trailing comments.
- Apply `csharp-clean-code` spacing around the comment and statement as a unit. Preserve explicit `// Arrange`, `// Act`, and `// Assert` labels in tests.

## 17. Avoid Decorative Comments and Excessive Regions

- Omit separator banners and headings that repeat method names. Avoid using `#region` to hide long methods or mixed responsibilities.
- Preserve established regions that aid navigation and leave generated regions intact.

## 18. Remove Obsolete Commented-Out Code

- Remove obsolete commented-out implementations in the area being changed. Rely on source control for history.
- Preserve intentional examples that teach correct usage. Distinguish examples from code awaiting a decision before deleting anything ambiguous.

## 19. Make Follow-Up Comments Actionable

- Use `TODO` for planned improvements, `FIXME` for confirmed defects, `HACK` for temporary workarounds, `NOTE` for important context, and `WARNING` for significant risks.
- State the action or risk and any known condition for resolution. Reference a real issue when available. Never invent issue numbers.

```csharp
// TODO: Remove the legacy date parser after all clients switch to ISO 8601.
```

## 20. Specify Units, Precision, and Numeric Boundaries

- State units for inputs, stored values, and displayed results. Distinguish seconds from milliseconds and bytes from kilobytes.
- Explain conversion factors, precision, rounding, and tolerances. State whether limits are inclusive and whether comparisons use raw or rounded values.

## 21. Describe Asynchronous and Concurrent Behavior

- Document UI thread requirements, thread safety, concurrent call restrictions, background operation lifetime, and cleanup. Follow `csharp-async-programming`.
- Explain when cancellation takes effect, how it differs from a timeout, and which changes may remain afterward. Identify work that can continue after the caller stops waiting.

## 22. Explain Data Access Behavior

- For Dapper, SQL Server, and SQLite, describe expected row counts, missing records, duplicate handling, insert and update semantics, transaction ownership, commit points, and concurrency requirements.
- Explain stored procedure dependencies, significant performance costs, and provider-specific behavior where relevant. Follow `csharp-data-access` and avoid line-by-line translations of SQL.

## 23. Document Configuration Settings

- Follow `csharp-configuration-management`. Use a table with the setting name, type, default, allowed values, units, and purpose when documenting several settings.
- Identify storage location, scope, precedence, and fallback behavior. Explain who can edit the value and whether Save, Apply, reload, or restart is required.
- Verify defaults against the actual configuration sources. Mark example values clearly and distinguish required settings from settings with defaults.

## 24. Explain Error Handling and Recovery

- Describe expected failures, automatic recovery, retry limits, visible messages, diagnostic events, required user intervention, and conditions that prevent safe continuation.
- Follow `csharp-error-handling` and the project's Serilog conventions. Explain how to locate relevant events using safe identifiers and how to verify recovery.

## 25. Maintain a Useful README

- Help a new developer understand the project and run it. Cover applicable prerequisites, supported .NET versions, dependencies, installation, build, configuration, startup, and existing test commands.
- Include setup steps only for dependencies the project requires. Identify the working directory for commands and link to detailed setup, feature guides, and troubleshooting procedures.

## 26. Organize Documentation by Feature

- Keep related workflows together. For example, place import formats and validation rules under `docs/Imports/` and report generation under `docs/Reporting/`.
- Keep shared topics such as setup and architecture easy to find. Link from the README and reuse existing locations. Create separate pages only when they help navigation or maintenance.

## 27. Record Architecture and Significant Decisions

- Describe major components, responsibilities, placement, external dependencies, and data flow. Distinguish compile-time dependencies from runtime communication.
- Use lightweight Architecture Decision Records (ADRs) for decisions whose context will matter later. Capture the problem, options considered, decision, trade-offs, and consequences supported by available evidence.

## 28. Use Diagrams Where They Clarify Behavior

- Prefer Mermaid in Markdown when the repository's renderer supports it. Choose sequence diagrams for interactions, state diagrams for transitions, and relationship diagrams for database structures.
- Use actual component names. Label arrows and important failure paths. Keep each diagram focused, provide a short text explanation, and update it when the workflow changes.

## 29. Separate Developer and User Guidance

- Give developers the implementation context for architecture, dependencies, protocols, persistence, diagnostics, and maintenance.
- Give users task-oriented steps with exact labels or command names, prerequisites, expected results, permitted settings, and recovery actions. Keep implementation details in developer guides.

## 30. Maintain Troubleshooting Procedures

- Organize recurring or significant problems by observable symptom. Include likely causes, diagnostic steps, log locations, corrective actions, verification, and escalation conditions.
- Start with low-impact checks. Explain the consequences and prerequisites of destructive recovery steps. Writing a procedure does not authorize changing live data.

## 31. Protect Sensitive Information

- Use obvious placeholders and synthetic data in examples, logs, screenshots, connection strings, and configuration snippets.
- Exclude real credentials, keys, tokens, customer details, confidential production records, and sensitive network information. Review copied diagnostic output for embedded secrets.

## 32. Match Examples to Project Standards

- Follow `csharp-clean-code` for handwritten C# examples, including block bodies, explicit returns, braces, spacing, and named arguments. Respect the project's language version and target framework, including legacy .NET Framework.
- Match existing dependencies. For new examples where applicable, prefer Dapper, Serilog, CommunityToolkit.Mvvm for Avalonia, and NUnit for approved new testing work.
- Preserve existing application and testing frameworks. Avoid examples that require unexplained dependencies or changes to project settings.

## 33. Verify Documentation Accuracy

- Check referenced symbols, signatures, parameter names, return values, exception paths, configuration keys, and defaults against the implementation. Verify file paths, Markdown links, and anchors.
- Check XML syntax and references. Build the relevant project when possible, inspect documentation warnings, and use existing documentation tooling to check rendering where available.
- Report what was verified, failures, and unverified assumptions. Preserve compiler warning policies and avoid adding validation dependencies without authorization.

## 34. Keep Changes Proportional to the Task

- Update documentation affected by the change. Preserve local conventions, avoid unrelated rewrites, and skip new files for trivial changes. Default to XML documentation and Markdown without introducing a documentation generator such as DocFX.
- Leave generated files, including `*.Designer.cs` and `*.resx`, untouched during documentation-only changes.
- Get explicit approval before writing or modifying tests, creating test projects, or adding testing dependencies. An explicit request authorizes that scope. Run relevant existing tests when possible without requesting further approval.
