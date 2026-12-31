---
name: csharp-configuration-management
description: Design, implement, or review C# application settings, configuration loading, validation, persistence, migration, and runtime updates.
---

# C# Configuration Management

Apply only to configuration management in C# applications. Inspect existing formats, storage locations, configuration owners, deployment rules, target framework, and C# version first. Use the sections relevant to the requested change.

## 1. General Configuration Management Principles

- Separate configurable values from business logic. Centralize loading, validation, and persistence while keeping each feature's settings easy to locate.
- Identify who may change each setting, when it takes effect, and how to recover from invalid input or failed persistence.
- Preserve existing behavior, user data, and serialized contracts. Apply `csharp-clean-code` to handwritten C#.

## 2. Preferred Configuration Technology

- Default to JSON and `System.Text.Json` for new compatible C# applications. Preserve established Newtonsoft.Json, XML, INI, and application settings implementations unless migration is requested.
- Prefer `Microsoft.Extensions.Configuration` for combining providers and `Microsoft.Extensions.Options` when typed options simplify access. Use direct serialization for a small application-owned file when sufficient.
- Separate settings by ownership where applicable. Use explicit Save and Apply operations for settings editors. Respect the host configuration lifecycle for deployment-managed settings. Disable automatic reload by default for critical production configuration.

## 3. Feature-Based Configuration Organization

- Place settings near the feature that owns them, such as `Reporting/ReportSettings.cs` and `Notifications/EmailSettings.cs`. Keep reusable storage infrastructure in a shared location only when justified.
- Group related settings by responsibility. Avoid a single unrelated collection of properties or a separate class for every scalar. Keep section names consistent with their consuming features.

## 4. Strongly Typed Configuration Classes

- Bind or deserialize once into focused classes. Use descriptive properties and appropriate numeric, Boolean, enum, and duration types. Pass validated values to consumers.
- Keep string-key lookups, parsing, and generic dictionaries at the loading boundary. Preserve the distinction between missing required values and valid zero or false values.

## 5. Configuration File Structure

- For new application-owned JSON, use PascalCase keys, two-space indentation, native JSON types, shallow sections, and unique keys. Keep related properties together and preserve existing conventions when editing.
- Keep secrets and live execution state out of configuration files. The following example contains illustrative user preferences.

```json
{
  "ConfigurationVersion": 1,
  "UserInterface": {
    "Theme": "System",
    "RememberWindowPosition": true,
    "ShowStatusBar": true
  }
}
```

## 6. Configuration Naming Conventions

- Prefer `Settings` for grouped configuration, `Options` in established options-based code, and `Preferences` for personal choices. Use names such as `ReportSettings`, `EmailOptions`, and `UserPreferences`.
- Use explicit units where the type leaves them ambiguous, such as `ConnectionTimeoutMilliseconds`, `RetryDelaySeconds`, and `MaximumUploadBytes`. Align names with UI labels and preserve existing serialized names.

## 7. Configuration Categories and Ownership

| Category | Example | Ownership |
| --- | --- | --- |
| Application | Feature defaults in `appsettings.json` | Deployment or application administrator |
| User | Theme and window placement in `usersettings.json` | Individual user |
| Environment | Service URLs in `appsettings.Production.json` | Deployment administrator |
| Secrets | Credentials and tokens | Protected credential store |
| Runtime state | Current run and selection | Application session |

- Create only the stores the application needs. Define read-only, editable, and externally managed values. Enforce ownership when loading overrides, saving, importing, and resetting settings.

## 8. Configuration File Locations

- Keep distributed defaults separate from writable files. Use platform-specific application data directories scoped by company and application.
- On Windows, prefer local application data for per-user settings, roaming data only for appropriate preferences, and common application data with suitable permissions for shared application settings.
- Respect cross-platform storage conventions in Avalonia and explicitly requested portable deployments. Avoid assuming that the installation or current working directory is writable or stable.

## 9. Configuration Loading

1. Resolve locations and identify required and optional sources.
2. Read each source, identify its schema version, and migrate supported older data in memory before binding to the current schema.
3. Combine permitted overrides in documented order and validate the effective typed settings.
4. Publish the validated configuration before starting dependent services.

Avoid repeated file reads, I/O in property getters, independent loaders in each screen, and design-time access to live files.

## 10. Default Configuration Values

- Centralize defaults for optional values such as theme and window preferences. Validate defaults using the same rules as loaded data.
- Require explicit values for critical settings, identities, and credentials. Never invent required values or silently replace malformed values with defaults.
- Document non-obvious defaults and distinguish first launch from unexpected loss of a required file.

## 11. Configuration Validation

- Validate required fields, types, ranges, enums, paths, units, finite numbers, unique identifiers, supported schema versions, and supported options as applicable.
- Check relationships such as minimum versus maximum page size and required database settings when database storage is enabled.
- Collect independent errors when practical. Identify the setting and corrective action without exposing sensitive values. Keep authoritative validation independent of UI frameworks. Block activation when validation fails.

## 12. Missing, Invalid, and Corrupted Configuration

- Use validated defaults for an absent optional file. For missing mandatory settings, explain what is required and block the affected operation.
- Distinguish inaccessible files, malformed data, invalid values, and unsupported versions. Preserve the original for diagnosis. Never use a catch-all handler that saves defaults over a failed read.
- A previous valid configuration may be used only when still applicable and permitted. Make fallback operation visible. Follow `csharp-error-handling` for recovery.

## 13. Safe Configuration Saving

1. Validate the proposed settings and serialize only the owning source's data.
2. For important files, write a temporary file in the destination directory, finish the write, and verify that the candidate can be loaded and validated.
3. Preserve the previous valid file and use a replacement strategy supported by the target filesystem. Retain required permissions and ownership.
4. Confirm persistence before reporting success. Activate according to the setting's policy. If activation fails, identify which revision is stored and which is active.
5. Clean up owned temporary files when safe. Preserve the valid original and unsaved edits on permission, disk space, serialization, or replacement failures.

Avoid deleting the destination first or assuming every filesystem offers the same replacement guarantees.

## 14. Configuration Backups and Recovery

- Protect important changes with recoverable, version-identifiable backups. Set bounded retention and restrict access according to sensitivity.
- Validate the backup and confirm application, environment, and schema compatibility before restoration. Preserve evidence from failed migrations.
- Obtain appropriate approval before destructive recovery and disclose restored or fallback settings. Avoid silently restoring outdated configuration.

## 15. Configuration Versioning and Migration

- Use `ConfigurationVersion` for evolving application-owned schemas. Keep schema versions independent of release numbering where appropriate.
- Migrate sequentially and predictably. Preserve renamed properties and unknown data needed for round trips. Convert units without changing the represented value. For example, migrate 5 seconds to 5000 milliseconds exactly once.
- Validate before committing a migration. Preserve the original on failure and refuse to overwrite unsupported newer formats.

## 16. Configuration Sources and Override Priority

- Document effective precedence per category. A possible order from lowest to highest is built-in defaults, base file, environment file, user preferences, then authorized environment or command-line overrides.
- Restrict keys by source before merging. User preferences cannot override administrator restrictions. Provider order alone does not enforce authorization.
- Track effective sources for diagnosis. Preserve temporary overrides and write edits back only to their owning store. Never persist the entire merged configuration into a user file.

## 17. Environment-Specific Configuration

- Keep common defaults in the base source and localize differences in sources such as `appsettings.Development.json` or `appsettings.Production.json` when needed.
- Select the environment explicitly. Avoid inferring it from usernames or Debug builds. Show the active environment when operationally important.
- Prevent development from contacting production resources unintentionally. Exclude sensitive development files from distribution and keep simulation visibly distinct from production.

## 18. Dependency Injection and Configuration Access

- Prefer constructor injection of the validated settings a feature needs. Avoid passing a global configuration object through unrelated services.
- Use direct settings for simple stable values, `IOptions<T>` for stable options, `IOptionsSnapshot<T>` for scope-specific evaluation, or `IOptionsMonitor<T>` for supported controlled changes.
- Respect lifetimes. An execution snapshot must remain stable even if a provider reloads. Avoid constructing providers per consumer or adding a container solely for settings.

## 19. Runtime Configuration Changes

- Define activation per setting. A theme may apply immediately, a connection string may require reconnection, and a hosting change may require restart.
- For user-editable settings, default to explicit Save and Apply. Keep automatic reload disabled for critical production settings unless specifically required. Check host and provider defaults when configuring reload.
- For permitted reloads, consolidate duplicate notifications, validate a complete candidate, and coordinate activation. Retain the previous valid state only where appropriate. Report rejected, pending, or restart-required changes.

## 20. Configuration Snapshots for Long-Running Operations

- Capture validated, stable settings before starting a critical operation. Prevent mutable nested objects or collections from changing underneath an active run.
- For example, an import that starts with a comma delimiter should keep it for the entire file. Apply a new delimiter to subsequent imports.

## 21. Sensitive Configuration and Secret Management

- Store credentials, tokens, and keys in an appropriate protected store. Keep secrets out of source control, ordinary JSON or XML, UI displays, logs, backups, and exports.
- Resolve secret references only where needed. Redact sensitive diagnostic values and protect any authorized sensitive backups. Respect deployment permissions and organizational requirements.
- Treat development secret stores and environment variables according to their actual protection guarantees.

## 22. File Paths and Directory Management

- Use platform directory APIs and `Path.Combine`. Define the base for relative paths and resolve them consistently regardless of the process working directory.
- Validate destinations before writing, including containment where a restricted root is required. Create only appropriate application-owned directories.
- Handle read-only directories, invalid paths, missing volumes, and denied access without redirecting writes silently or overwriting unrelated files.

## 23. JSON Serialization and Deserialization

- Centralize serializer options where shared. Preserve numeric precision and use predictable, culture-independent formats for dates, durations, and timestamps.
- Prefer descriptive string enum values in new application-owned JSON when compatible. Define behavior for missing, null, duplicate, unknown, and unsupported values.
- Preserve unknown properties required for safe round trips or prevent lossy writes. Exclude runtime objects, services, and UI controls. Validate after deserialization.

## 24. Configuration Editing and Settings Screens

Edit an independent working copy. Preserve input after save failures and identify unsaved changes. Explain when activation requires a restart or reconnection.

| Action | Expected behavior |
| --- | --- |
| Save | Validate, persist, apply as appropriate, and close after success |
| Apply | Validate, persist, apply as appropriate, and keep the editor open |
| Cancel | Discard edits since the last successful Save or Apply |
| Restore Defaults | Stage defaults for the selected category pending confirmation |
| Test Connection | Check proposed settings without implicitly saving or replacing the active connection |

Use field-level feedback and restrict protected edits. Avoid per-keystroke persistence. For WinForms and Avalonia screens, follow `desktop-ui-design` for feedback and action hierarchy.

## 25. WinForms Configuration

- Apply `winforms-development`. Preserve `Properties.Settings`, application versus user scope, existing upgrade behavior, and Designer compatibility.
- Keep configuration access out of Designer-generated initialization. Delegate persistence from event handlers and use appropriate input controls and `ErrorProvider` where useful.

## 26. Avalonia and MVVM Configuration

- Apply `avalonia-development`. Default to CommunityToolkit.Mvvm in new projects. Bind editable values through a settings ViewModel, using `ObservableValidator` when appropriate.
- Use generated commands for settings actions. Refresh availability as validation and execution state change. Keep persistence outside code-behind and preview data separate from live configuration.

## 27. Configuration Concurrency and Thread Safety

- Coordinate access through a defined owner. Serialize conflicting writes, account for multiple application instances, and detect stale edits before replacing newer changes.
- Coordinate manual saves, permitted reloads, and background operations. Publish a complete validated snapshot together. Avoid holding unnecessary locks across I/O.
- Apply `csharp-async-programming` where asynchronous I/O is warranted. Keep simple in-memory access synchronous.

## 28. Configuration Logging and Diagnostics

- Follow `csharp-error-handling`. Default to Serilog through `Microsoft.Extensions.Logging` in new applications. Record meaningful failures, migrations, fallback activation, and required change history.
- Include the affected source, section, property, schema version, and actionable reason when safe. Avoid duplicate logs, whole configuration dumps, and credentials.
- Use `csharp-debugging` to trace unexpected effective values through file locations, deployment, provider order, and overrides.

## 29. Configuration Import, Export, and Reset

- Validate imported data, schema, environment, and applicability before activation. Preserve valid settings until the replacement succeeds. Protect environment-specific values.
- Exclude secrets from exports. Scope resets to the selected category, confirm destructive changes, preserve appropriate backups, and report outcomes.
- Stage imported settings separately from active settings. Apply the same ownership, validation, and activation rules as manual editing.

## 30. Legacy .NET Framework Compatibility

- Inspect framework, language level, installed packages, and deployment conventions. Preserve working `App.config`, `ConfigurationManager`, `Properties.Settings`, XML, and Newtonsoft.Json implementations.
- Preserve binding redirects, unrelated sections, serializer contracts, and output file behavior. Edit the source settings definition and leave generated classes untouched.
- Avoid framework upgrades or format migrations solely to simplify configuration access.

## 31. Avoiding Configuration Overengineering

- For a small utility, a typed settings class and focused load/save methods may suffice. Reuse existing infrastructure.
- Introduce providers, interfaces, mapping layers, monitoring, and shared services only when they solve a specific ownership, compatibility, or maintenance problem.

## 32. Prohibited Configuration Patterns

- Never hardcode production credentials, rely on developer-specific paths, dump sensitive settings, or use UI controls as authoritative configuration.
- Never overwrite a failed read with defaults, invent critical values, silently discard unsupported data, or activate unvalidated settings.
- Avoid unrestricted mutable global settings, unintended per-keystroke saves, inconsistent changes during an operation, and unrelated resets or migrations.

## 33. Testing and Regression Verification

- Follow `csharp-unit-testing`. Run relevant existing tests when available. Obtain explicit approval before writing or modifying tests, creating test projects, or adding testing dependencies. A direct request covers its stated scope. Default to NUnit for approved new C# test projects.
- Use isolated temporary storage for authorized filesystem checks. Keep real production configuration untouched.
- Verify applicable normal and failure cases, including missing files, malformed input, failed writes, validation boundaries, round trips, migrations, override precedence, and stable execution snapshots. Report unverified scenarios.

## 34. Configuration Management Completion Checklist

- Confirm feature ownership, typed access, defaults, paths, permissions, provider priority, and compatibility with existing files and deployment targets.
- Check that invalid input cannot become active, failed saves preserve valid data, recovery is appropriate, and migrations retain values and units.
- Verify Save, Apply, Cancel, activation timing, concurrency, secret protection, and configuration history where applicable.
- Build affected projects and run relevant existing tests when possible. Report actual results, assumptions, failures, and any remaining verification gaps.
