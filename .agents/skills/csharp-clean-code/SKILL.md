---
name: csharp-clean-code
description: Write readable C# when implementing or modifying classes, methods, and services.
---

# Csharp Clean Code

## General Principles

- Inspect existing conventions, target framework, and C# language version first.
- Favor descriptive names, explicit control flow, and focused methods. Avoid nested ternaries.
- Avoid premature abstractions, unnecessary interfaces, and speculative features.

## Naming Conventions

- Use PascalCase for public members, camelCase for locals, and `_camelCase` for private fields unless existing conventions differ.
- Avoid unnecessary abbreviations, single-letter names, and vague names such as `data`, `temp`, `obj`, `result`, and `value` when a more descriptive name is available. Allow conventional loop counters and widely understood domain abbreviations.
- Use verb-based method names that describe the action and its purpose. Give verbs such as `Process`, `Handle`, `Execute`, `Check`, and `Update` enough context to identify what they act on. Follow established framework and event-handler naming conventions.

## Variables and Explicit Types

- Use explicit local variable types when the type is unclear from the right-hand side. Use `var` when the type is obvious or required for anonymous types. Preserve the inferred type and overload resolution.
- Use descriptive intermediate variables for meaningful operations, conversions, and calculations when they improve readability or debugging. Avoid deeply nested calls in assignments, arguments, and return expressions. Keep simple calls inline.

## Methods and Constructors

- Keep each method focused on one responsibility and a consistent level of abstraction. Let high-level methods show the sequence of meaningful operations. Extract implementation details into descriptively named methods when that makes the sequence easier to follow. Avoid unnecessary wrappers.
- Prefer ordinary constructors when they improve clarity.
- Use block bodies with braces for methods, local functions, and constructors, even when the body is a single statement. Use an explicit return for returned values. This rule leaves expression-bodied properties and lambdas unchanged.

## Control Flow and Conditions

- Always use braces for handwritten C# `if`, `else if`, `else`, `for`, `foreach`, `while`, `do/while`, and `using` statement bodies, even for a single statement or early return. Preserve `else if` chains.
- Use guard clauses and early returns for invalid inputs, unmet prerequisites, and exceptional conditions. Keep the main execution path as flat as practical. Avoid unnecessary `else` blocks after unconditional `return`, `throw`, `break`, or `continue`.
- Before an `if`, store the result of a dialog, multiline call, or complex nested call in a descriptive local variable and test that variable. Keep simple predicates inline. Check prerequisites before running an operation.
- Break complex conditions into named Boolean variables that explain what each condition means. Preserve short-circuit evaluation, execution order, and side effects. Evaluate dependent conditions only when needed.

## Method Calls and Arguments

- Avoid passing a multiline `switch` expression directly to a method or constructor. Assign its result to a descriptive local variable, leave one blank line, then pass the variable to the call. Preserve evaluation order and overload resolution.
- When a method or constructor overload declares more than two parameters, name every supplied argument in handwritten C# using the exact parameter name, for example `Math.Clamp(value: progress, min: 0, max: 100)`. Count optional parameters when determining the threshold. Preserve argument evaluation order.
- Always name Boolean literal arguments in handwritten C# method and constructor calls, regardless of parameter count. Use the exact declared parameter name.
- When a method call, constructor call, or parameter list spans multiple lines, place each argument or parameter on its own line with consistent indentation. Keep short, readable calls on one line.

## Formatting and Whitespace

- Use Allman-style braces in handwritten C#. Place opening and closing braces on separate lines. Write one statement per line and declare one local variable per declaration.
- Separate logical groups of statements with one blank line. Keep related statements together and use whitespace to distinguish initialization, validation, input, calculations, processing, and output. Avoid consecutive blank lines.
- In handwritten C#, separate each `if`, `for`, `foreach`, `while`, `do/while`, and `try` statement from neighboring statements with one blank line before and after. Skip blank lines immediately inside braces. Keep comments with the statement they describe.
- Treat a `try` and all its `catch` and `finally` clauses as one statement. Keep these clauses together without blank lines between them. Keep `else if` and `else` attached to their `if`, and the trailing `while` attached to its `do` block.
- In handwritten C# switch statements, leave one blank line after a section ending in `break`, `return`, `throw`, `continue`, or `goto` before the next `case` or `default` label. Keep grouped labels together. Skip the blank line before the closing brace.

## LINQ and Collections

- Format multiline LINQ and fluent method chains with one operation per line and consistent indentation. Use descriptive lambda parameter names. Extract a named method for a complex predicate only when it clarifies intent.
- Prefer a conventional loop when it makes branching, side effects, or debugging easier to understand. Preserve deferred execution and enumeration behavior.

## Constants and Calculations

- Include units in names when the type leaves them ambiguous. Give unexplained numeric and string literals, timing values, conversion factors, and thresholds descriptive names.
- Break complex mathematical expressions into meaningful intermediate calculations. Preserve numeric types, precision, rounding, and evaluation order.

## Error Handling and Resource Management

- Use `async` and `await` for asynchronous I/O. Propagate cancellation, dispose of owned resources, and never silently swallow exceptions.

## Comments and Documentation

- Explain business decisions, platform limitations, timing requirements, non-obvious behavior, and implementation constraints. Avoid comments that repeat the code. Update comments when the associated code changes.

## Generated Code and Exclusions

- Leave `*.Designer.cs` and `*.resx` files out of style-only changes.

## Examples

Calculate the status message separately so the branching logic is easy to read and the call stays short.

```csharp
var message = _sizes.Length switch
{
    0 => "Select at least one icon size.",
    1 => "1 size selected",
    _ => $"{_sizes.Length} sizes selected",
};

SetStatus(message);
```

Use names that explain what the query selects. For a sequence of orders, prefer the following over `var r = orders.Where(x => x.IsOverdue).ToList();`.

```csharp
List<Order> overdueOrders = orders
    .Where(order => order.IsOverdue)
    .ToList();
```

In a WinForms export workflow, check prerequisites before showing a dialog, then test its result separately.

```csharp
if (overdueOrders.Count == 0)
{
    return;
}

DialogResult confirmation = confirmationDialog.ShowDialog();

if (confirmation != DialogResult.OK)
{
    return;
}

ExportOrders(overdueOrders, includeHeaders: true);
```

## Completion checklist

- Confirm the relevant requirements and existing conventions are preserved.
- Review the diff against the guidance above.
- Run applicable build and tests when available.
- Report assumptions, limitations and unverified checks.
