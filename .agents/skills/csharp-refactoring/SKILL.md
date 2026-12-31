---
name: csharp-refactoring
description: Refactor existing C# code safely without changing intended behavior.
---

# C# Refactoring

Apply only when refactoring existing C# code. Identify the concrete improvement, preserve observable behavior, and verify the result.

## 1. Refactoring Scope and General Principles

- Understand the existing implementation and identify the readability, maintenance, duplication, or complexity problem. Explain how the proposed change helps a developer.
- Inspect the affected feature, callers, dependencies, interfaces, and relevant tests. Check project conventions, target framework, and C# language version.
- Make the smallest complete change within the requested scope. Preserve unrelated edits. Keep feature work, bug fixes, and migrations separate unless requested.

## 2. Behavior Preservation

- Establish what callers, users, and external systems can observe. Compare outputs, validation, state changes, exceptions, persistence, and external communication for the same inputs.
- Preserve execution order, side effects, short-circuit evaluation, precision, resource lifetimes, cancellation, synchronization, and UI workflows.
- Identify behavior changes before proceeding. When a change falls outside the request, choose an equivalent transformation or explain the conflict. Report any intentional differences explicitly.

## 3. Existing Defects and Unrelated Improvements

- Distinguish baseline defects from regressions introduced by the refactoring. Correct regressions introduced by the change before completing the work.
- Report unrelated defects separately with evidence, impact, and a recommended correction. Keep requested fixes distinguishable from structural edits.
- For example, if extracting a discount rule reveals that expired coupons are accepted, report the defect. Changing eligibility requires a separate, authorized behavior change.

## 4. Human Readability and Clean Code

- Apply `csharp-clean-code` to handwritten C#. Use descriptive domain terms, explicit control flow, and whitespace between logical groups.
- Use meaningful intermediate values to clarify execution order and make debugging easier. Avoid compressing multiple operations into a single expression.
- Leave straightforward implementations alone when an alternative offers no concrete improvement.

## 5. Method Extraction and Decomposition

- Extract a meaningful operation with a descriptive name. Keep workflows readable from top to bottom and methods at a consistent level of abstraction.
- Keep parameters focused on the operation. Pass local values explicitly instead of promoting temporary state to fields to simplify extraction.
- Prefer a private method for behavior used only by the current class. Avoid trivial wrappers, long delegation chains, and arbitrary method length targets.
- For example, extract the discount calculation from a WinForms click handler. Keep database queries and UI updates outside the calculation.

## 6. Simplifying Conditional Logic

- Use guard clauses when they reduce nesting without skipping required work. Preserve meaningful `else if` chains and avoid nested ternaries.
- Remove a redundant condition only after checking for side effects. Give complex predicates descriptive names and evaluate dependent operations only after their prerequisites.
- Trace every new exit through cleanup, persistence, and state restoration.

When simplifying `order.IsEligible && discounts.GetRate(order) > 0`, keep the lookup conditional and preserve any work following the block.

```csharp
if (order.IsEligible)
{
    decimal discountRate = discounts.GetRate(order);

    if (discountRate > 0)
    {
        ApplyDiscount(discountRate);
    }
}
```

## 7. Removing Duplication

- Consolidate code when it represents the same rule and should change together. Similar shipping and billing address checks may have independent requirements.
- Start with a focused method near the owning feature. Avoid premature generalization, unrelated utility collections, and Boolean switches that combine distinct operations.
- Check each affected caller for differences in defaults, validation, side effects, and error handling.

## 8. Renaming and Naming Consistency

- Rename misleading, ambiguous, or unnecessarily abbreviated identifiers within scope. Prefer symbol-aware renaming and verify all references.
- Inspect reflection, serialization, configuration, dependency injection, bindings, and string-based lookups. Preserve database identifiers, public names, and external contracts unless changes are requested.
- Use `Purpose_ControlType` for new and explicitly renamed WinForms controls, such as `SaveOrder_Button`. Update event handlers such as `SaveOrder_Button_Click`, event wiring, resource keys, and Designer metadata together. Preserve unrelated control names.

## 9. Feature-Based File and Class Organization

- Organize by feature or business capability within architectural boundaries. Keep feature-specific classes together, such as an order service and its request and result types under `Orders`.
- Reserve shared locations for genuine reuse. Avoid type-only reorganizations and catch-all folders such as `Helpers`, `Utilities`, or `Managers`.
- Keep moves focused and easy to review. Preserve namespaces where possible and verify project entries, resource associations, and compilation after relocation.

## 10. Class Extraction and Architectural Boundaries

- Extract a class for a cohesive responsibility. Explain why it belongs in its location, what it depends on, and what change the boundary protects against.
- Respect the existing architecture. Preserve dependency direction and distinguish compile-time references from runtime calls. Keep business rules independent of UI, external services, and storage.
- For example, in a layered order system, Domain can own discount rules while Application coordinates order storage through a contract implemented by Infrastructure.
- Introduce an interface only for a meaningful dependency boundary or testing benefit. Prefer composition when it simplifies responsibilities. Avoid speculative factories, wrappers, or project splits.

## 11. WinForms-Specific Refactoring

- Apply `winforms-development`. Keep static controls, layout, properties, and event registration in `.Designer.cs`. Preserve partial classes, companion files, disposal, and resource associations.
- Keep handlers focused on user interactions. Extract business logic while preserving control names, visual layout, fonts, colors, dimensions, tab order, data binding, and user workflows.
- Check initialization, lifecycle events, UI thread access, and missing or duplicate subscriptions. Exclude `*.Designer.cs` and `*.resx` from style-only changes.
- Verify Visual Studio Designer opening and editability separately from compilation. Report unavailable Designer checks.

## 12. Asynchronous Programming and Concurrency

- Preserve scheduling, synchronization context, cancellation propagation, exception observation, and UI responsiveness. Maintain locking semantics, thread safety, and exclusive operation guarantees.
- Avoid introducing blocking waits, unnecessary `Task.Run`, or unobserved background work. Establish ownership, lifetime, and failure handling for any intentionally detached operation.
- Verify independence before parallelizing calls. Saving an order must succeed before sending its confirmation.

## 13. Exception Handling and Resource Management

- Preserve exception boundaries, types, diagnostic information, and stack traces. Avoid empty catches and arbitrary fallback values that hide failures.
- Preserve `finally` guarantees and cleanup order on early exits, initialization failures, partial completion, and cancellation. Establish ownership before disposing shared or injected dependencies.
- Check disposal timing when changing syntax. Replacing a scoped `using` block with a declaration in the enclosing method can keep a connection open during the next operation.

## 14. LINQ, Collections, and Data Processing

- Preserve deferred execution, observable enumeration count and order, duplicates, comparisons, and null or empty sequence behavior.
- Avoid unnecessary materialization or repeated enumeration of expensive or stateful sources. Adding `ToList()` captures values immediately and can change which later updates are visible.
- Preserve object identity and in-place mutation when callers retain references. Keep loops when they make branching, side effects, or debugging clearer.

## 15. Numeric Calculations and Precision

- Preserve numeric types, units, conversion factors, calculation order, precision, overflow behavior, and rounding rules, including midpoint handling.
- Preserve inclusive and exclusive boundaries and existing handling of missing or non-finite values. Flag validation defects separately. Keep presentation rounding separate from full-precision decisions.
- Exercise representative values and boundaries. For example, rounding a score of 89.96 to 90 before checking a minimum of 90 can change eligibility.

## 16. Public APIs and Backward Compatibility

- Preserve public and protected signatures, parameter names, optional defaults, return types, overload resolution, interface contracts, and inheritance behavior. Inspect known external consumers of shared libraries.
- For example, renaming the parameter of `SetLogging(bool enabled)` breaks callers using `SetLogging(enabled: true)` even when the parameter type stays the same.
- Preserve serialization formats, configuration, schemas, external protocols, package versions, and platform requirements. Keep changes compatible with the target framework and language version, including legacy .NET Framework.

## 17. Removing Dead Code and Unused Dependencies

- Remove verified unused code, obsolete comments, and unreachable branches within scope. Preserve relevant domain knowledge from comments.
- Check framework callbacks, public consumers, reflection, dependency registration, serialization, event wiring, Designer references, configuration, conditional compilation, and platform-specific builds.
- Check project-wide usage before removing dependencies. If usage remains uncertain, retain the item and report the uncertainty.

## 18. Incremental Refactoring Strategy

1. Inspect the implementation and identify the specific problem.
2. Trace callers and dependencies, establish observable behavior, and run relevant baseline tests when practical.
3. Make one coherent structural improvement at a time. Keep meaningful stages buildable where practical.
4. Verify higher-risk changes independently. Reconsider transformations that add more complexity than they remove.
5. Repeat until the requested scope is complete. Review the full diff, build, run relevant tests, and report results.

## 19. Testing and Regression Prevention

- Get explicit user approval before writing or modifying tests, creating test projects, or adding testing packages or dependencies. An explicit request counts as approval for the requested scope. Do not ask again for work already authorized.
- When a test would protect meaningful behavior, briefly explain the scenario and its value before asking. Skip routine test suggestions for trivial changes. Without approval, leave tests untouched and continue the requested work. Running existing tests requires no additional approval.
- Apply `csharp-unit-testing`. Record baseline failures when practical. For risky changes with poorly documented behavior, propose focused characterization tests that capture current observable outcomes. A refactoring request alone does not authorize test edits.
- Compare the same scenarios before and after the change. Cover normal cases, boundaries, invalid inputs, failures, and cancellation as applicable. Use deterministic test doubles for external dependencies.
- Preserve test intent. Never weaken assertions or remove failing tests to obtain a passing result. Report unavailable checks and limits on the comparison.

## 20. Prohibited Refactoring Patterns

- Avoid wholesale rewrites, arbitrary method splitting, speculative features, an interface per class, and abstraction layers without a concrete benefit.
- Keep unrelated file moves, mass renames, repository-wide formatting, framework upgrades, dependency replacements, and unnecessary packages out of the change.
- Avoid blanket conversions of loops to LINQ or synchronous operations to asynchronous ones. Never replace Designer-managed static UI with runtime builders.
- Never silently alter business rules, timing requirements, or execution order. Never claim behavior was verified without supporting evidence.

## 21. Final Review and Completion Report

- Review the complete diff against the request and baseline. For substantial changes, apply `csharp-code-review` to check correctness, readability, compatibility, and regressions.
- Summarize what changed, why it helps, and which files were modified, created, moved, or removed. Keep the report proportionate to the change.
- State any intentional behavior or compatibility changes. Distinguish the intent to preserve behavior from what the checks established.
- Report actual build and test outcomes, baseline failures, relevant unrelated defects, assumptions, remaining risks, and skipped checks with reasons. Identify unverified Designer or runtime behavior when applicable.
