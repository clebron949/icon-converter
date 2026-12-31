# C# agent instructions

- Inspect the repository and applicable instructions before editing.
- Identify the affected project and its role in the solution. Apply only the guidance relevant to that project and task. A desktop app in the same solution does not make a shared library a UI project.
- Use the project's terminology and dependencies. Treat examples as illustrations. Apply framework-specific rules only to features that use that framework.
- Make the smallest complete change; preserve existing behavior and conventions.
- Prioritize human readability over brevity; avoid unnecessary abstractions.
- Respect target framework and C# language version, including legacy .NET Framework.
- For WinForms, static UI must remain Visual Studio Designer-compatible; never build static forms in MainForm.cs.
- Explain architectural placement and dependency direction when using Clean Architecture.
- Get explicit user approval before writing or modifying tests, creating test projects, or adding testing packages or dependencies. An explicit request counts as approval for the requested scope. Do not ask again for work already authorized.
- When a test would protect meaningful behavior, briefly explain the scenario and its value before asking. Skip routine test suggestions for trivial changes. Without approval, leave tests untouched and continue the requested work. Running existing tests requires no additional approval.
- Default to NUnit for new C# test projects. Preserve existing frameworks unless migration is requested.
- Build and run relevant existing tests when possible. Report assumptions, failures, and unverified checks. Never claim verification that was not performed.

## Available skills

Use relevant skills from `.agents/skills/` when supported by the agent; otherwise read their SKILL.md directly when needed.

- `csharp-clean-code`: Write readable C# when implementing or modifying classes, methods, and services.
- `csharp-code-review`: Review C# changes for correctness, readability, maintainability and regressions.
- `csharp-unit-testing`: Create or improve deterministic C# unit tests for business rules and application use cases.
- `csharp-refactoring`: Refactor existing C# code safely without changing intended behavior.
- `winforms-development`: Create, modify or review WinForms forms and UserControls using Visual Studio Designer-compatible code.
- `avalonia-development`: Create, refactor, or review Avalonia UI features in C# using MVVM, AXAML bindings, view models, and commands.
- `csharp-debugging`: Diagnose C# defects, exceptions, build failures, freezes, and regressions. Implement and verify focused fixes when requested.
- `desktop-ui-design`: Design or review desktop UI layouts, visual hierarchy, accessibility, and user workflows for WinForms and Avalonia.
- `csharp-error-handling`: Design, implement, or review C# exception handling, recovery, cancellation, and structured logging with Serilog.
- `csharp-async-programming`: Design, implement, or review C# asynchronous operations, cancellation, concurrency, and background work.
- `csharp-configuration-management`: Design, implement, or review C# application settings, configuration loading, validation, persistence, migration, and runtime updates.
- `csharp-data-access`: Design, implement, or review C# relational data access with Dapper, SQL Server, and SQLite, including queries, transactions, and persistence.
- `csharp-documentation`: Write, update, or review C# XML documentation, code comments, Markdown project documentation, and user guides.
