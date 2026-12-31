# Repository-wide Copilot instructions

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

Apply matching files under `.github/instructions/`. When specialized guidance is needed, consult the relevant skill under `.agents/skills/` if accessible. Do not assume automatic skill discovery.
