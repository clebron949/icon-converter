---
name: avalonia-development
description: Create, refactor, or review Avalonia UI features in C# using MVVM, AXAML bindings, view models, and commands.
---

# Avalonia Development with MVVM

Apply only to Avalonia UI work. Use Model-View-ViewModel (MVVM) for new features. For existing screens, keep changes local and preserve behavior. Inspect the target framework, Avalonia version, binding settings, startup code, and a nearby feature before choosing APIs or patterns.

For visual design and usability decisions, apply `desktop-ui-design` when available. Preserve the existing visual style during unrelated changes.

## 1. ViewModel Implementation

| Responsibility | Owner | Example |
| --- | --- | --- |
| Layout, templates, styles, accessibility, focus | View | Display an order total and focus the invalid field |
| Editable input, selection, progress, error state, commands | ViewModel | Enable Save when the order is valid and no save is pending |
| Business rules and invariants | Model or domain | Decide whether an order qualifies for a discount |
| Workflow and external operations | Application services and adapters | Coordinate order storage and confirmation |

- The View binds to the ViewModel. The ViewModel uses models and application services. Keep business rules independent of Avalonia, controls, and presentation state.
- A ViewModel should be usable without opening a window. Keep references to views, named controls, and window handles out of it. Inject only the capabilities it needs.
- Before adding code, ask whether the behavior would survive a redesign. A change from a button to a keyboard shortcut should reuse the same command and business rules.

- Default to `CommunityToolkit.Mvvm` for new Avalonia projects. Preserve the existing MVVM approach in established projects unless the user requests migration.
- Prefer `ObservableObject` as the base class and `[ObservableProperty]` for editable state. Declare source-generated types and any enclosing classes as `partial`. Choose field or partial-property syntax compatible with the project's C# and Toolkit versions.
- Use the generated public properties in bindings and when updating state. Writing directly to a backing field bypasses notifications. Avoid handwritten notification or command infrastructure when the Toolkit covers the requirement.

## 2. Naming Conventions

| Element | Convention | Example |
| --- | --- | --- |
| Window or dialog | Purpose plus `Window` or `Dialog` | `MainWindow`, `ConfirmationDialog` |
| View and ViewModel | Matching purpose and suffix | `OrderEntryView`, `OrderEntryViewModel` |
| Model | Domain term | `OrderLine` |
| Service and interface | Purpose plus `Service`, interface prefixed with `I` | `ReportingService`, `IReportingService` |
| Async method and generated command | Action plus `Async` or `Command` | `SaveOrderAsync`, `SaveOrderCommand` |
| Converter or behavior | Descriptive purpose and type | `OrderStatusToBrushConverter`, `AutoScrollBehavior` |
| Backing field and property | `_camelCase` and PascalCase | `_customerName`, `CustomerName` |
| Named AXAML element | `Purpose_ControlType` | `CustomerName_TextBox`, `SaveOrder_Button` |

- Add `x:Name` only when an element needs to be referenced. Ordinary ViewModel bindings need no control name. Preserve existing names during unrelated work.

## 3. Command Generation

- Prefer `[RelayCommand]` on descriptive methods. Use `Task` for asynchronous commands. For example, `SaveOrderAsync` generates `SaveOrderCommand`.
- Bind buttons, menus, and shortcuts for the same operation to the same generated command. Avoid redundant wrapper properties and custom `ICommand` implementations.
- Coordinate user intent in the command and delegate business decisions and external operations to the appropriate services.

## 4. Command Availability

- Use `CanExecute` for availability. Keep checks inexpensive and free of side effects. Preserve authoritative prerequisites in the application use case.
- Apply `[NotifyCanExecuteChangedFor]` to each generated property that affects a command. For external changes, update the observed state or call the command's `NotifyCanExecuteChanged()` on the UI thread.
- Avoid duplicating availability in a separate `IsEnabled` binding. Reassess Start when input, connection state, or an active operation changes.

## 5. Dependent Property Notifications

- Prefer `[NotifyPropertyChangedFor]` for calculated properties. Declare dependencies on every input. Keep getters inexpensive and free of I/O or side effects.
- Derive related UI choices from one authoritative state. Use explicit states when independent flags could imply impossible combinations. Keep business calculations in the domain.

Example of a single input updating both a display property and command availability

```csharp
public partial class CustomerNameViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerNameLength))]
    [NotifyCanExecuteChangedFor(nameof(ClearCommand))]
    private string _customerName = string.Empty;

    public int CustomerNameLength => CustomerName.Length;

    private bool CanClear()
    {
        return CustomerNameLength > 0;
    }

    [RelayCommand(CanExecute = nameof(CanClear))]
    private void Clear()
    {
        CustomerName = string.Empty;
    }
}
```

## 6. Minimal Code-Behind

- Define layout and visuals in AXAML. Keep code-behind focused on `InitializeComponent()`, focus, scrolling, animation, drag-and-drop visuals, and view lifecycle events.
- When a control event has no direct command binding, adapt it to a command or behavior. Keep validation rules, configuration, persistence, external calls, and workflow orchestration out of handlers.
- Preserve inherited data contexts in reusable controls. Expose bindable control properties for configuration instead of assigning the control itself as its data context.

## 7. AXAML Formatting and Bindings

- Use consistent indentation. Keep short elements on one line. For multiline elements, align one attribute per line. Self-close empty elements and separate logical groups with one blank line.
- Where practical, order attributes by identity and type, grid position, content and bindings, commands, dimensions and alignment, spacing, styles, and accessibility. Preserve any required initialization order.
- Keep related controls together. Avoid deep nesting, repeated inline styles, and comments that restate the markup. Explain non-obvious layout constraints.
- Prefer compiled bindings where supported. Check project settings and specify `x:DataType` for each binding scope. The host must still supply a runtime `DataContext`.
- Use two-way bindings for edits and one-way bindings for display. Diagnose binding issues by tracing the source, type, path, mode, and notifications. Localize any necessary reflection binding to the dynamic path.

Example fragment for the ViewModel above, with `vm` mapped to its namespace

```xml
<StackPanel x:DataType="vm:CustomerNameViewModel"
            Spacing="8">
    <TextBox Text="{Binding CustomerName, Mode=TwoWay}"
             AutomationProperties.Name="Customer name" />

    <Button Content="Clear"
            Command="{Binding ClearCommand}" />

    <TextBlock Text="{Binding CustomerNameLength, Mode=OneWay}"
               AutomationProperties.Name="Customer name length" />
</StackPanel>
```

## 8. Layout Containers and Accessibility

- Prefer `Grid` with `Auto` and proportional sizing for structured layouts. Use `StackPanel` for simple groups, `DockPanel` for edge regions, `WrapPanel` for wrapping, and `UniformGrid` for equal cells.
- Use `Border` for visual grouping, `ScrollViewer` for overflow, `ItemsControl` for repeated items, and `ContentControl` for changing content. Reserve `Canvas` for coordinate-based graphics.
- Support resizing, scaling, longer translations, and supported platforms. Avoid fixed coordinates, positioning with large margins, and scaling the whole screen with a `Viewbox` as a substitute for responsive layout.
- Provide accessible names, keyboard navigation, visible focus, and textual status alongside color.

## 9. Styles, Colors, and Themes

- Reuse existing theme resources and Avalonia style classes such as `Classes="PrimaryAction"`. Centralize repeated colors, typography, spacing, dimensions, and control styles under semantic resource keys.
- Keep feature-specific resources with the feature. Use dynamic resources for values that must respond to runtime theme changes. Check contrast in supported light and dark themes.
- Keep visual resources out of ViewModels. Use converters for visual transformations only. Preserve the existing design during unrelated changes.

## 10. Feature-Based Application Organization

- Group presentation files by feature. Avoid application-wide folders arranged exclusively by technical type. Keep domain and application logic in their owning layers.
- Reserve `Shared` for genuine reuse. Keep application-wide styles and assets accessible to all features. Give a child component its own ViewModel only when it owns meaningful state or actions.

Example structure for a presentation project

```text
Main/
    MainWindow.axaml
    MainWindow.axaml.cs
    MainWindowViewModel.cs
OrderEntry/
    OrderEntryView.axaml
    OrderEntryView.axaml.cs
    OrderEntryViewModel.cs
    OrderLineViewModel.cs
    OrderEntryStyles.axaml
Reporting/
    ReportingView.axaml
    ReportingView.axaml.cs
    ReportingViewModel.cs
Shared/
    ConfirmationDialog/
Styles/
    Colors.axaml
    Typography.axaml
Assets/
```

## 11. Dependency Injection and Data Contexts

- Prefer constructor injection. Compose runtime services and ViewModels at application startup or through existing navigation and view factories. Supply the runtime `DataContext` at the appropriate parent or composition point.
- Prefer `Microsoft.Extensions.DependencyInjection` for new applications that benefit from a container. Use direct construction at the composition root for simple cases. Respect the existing container.
- Choose lifetimes deliberately. Create fresh screen state when needed and share only dependencies intended to span screens. Establish disposal ownership and introduce interfaces for actual boundaries.

## 12. Validation and Error Presentation

- Prefer `ObservableValidator` for attribute-based validation. Use `[NotifyDataErrorInfo]` with validation attributes on generated properties. Respect existing `INotifyDataErrorInfo` implementations.
- Validate initially untouched fields on submission, for example with `ValidateAllProperties()`. Check `HasErrors` before proceeding. Show actionable errors beside inputs and avoid duplicate validation messages.
- Keep authoritative business rules in the application or domain. Evaluate original values before presentation rounding. Distinguish empty, loading, cancelled, successful, and failed states. Log diagnostic details and report success only after required persistence completes.

## 13. Navigation and Dialog Services

- Follow existing navigation. For small apps, a current ViewModel and typed data templates may suffice. Preserve history and screen state when required.
- Express navigation, confirmation, and file selection requests through the project's interaction mechanism. Introduce a service when it provides meaningful separation.
- Let the UI choose the owner, position the dialog, and return a typed result or cancellation. Keep platform handles and desktop lifetime assumptions outside ViewModels.

## 14. Asynchronous Commands and Cancellation

- Prefer `[RelayCommand]` on task-returning methods. Accept and propagate a `CancellationToken` when supported. Use `[RelayCommand(IncludeCancelCommand = true)]` when the UI needs a generated cancel action.
- Prevent conflicting starts through completion and cleanup. Enable concurrent execution only when independent operations are safe. Observe exceptions, distinguish cancellation from failures, and restore UI state on every exit.
- Keep control access and bound collection changes on the UI thread. Use the project's UI scheduler or Avalonia dispatcher at the presentation boundary for worker callbacks.
- Identify which work belongs to the screen and which must continue at application scope. Ignore stale results from obsolete requests. Coordinate cancellation, task completion, and disposal before releasing owned resources.

## 15. ViewModel Communication and Messaging

- Prefer direct dependencies, commands, and ordinary parent-child bindings for local communication. Use typed messages for genuinely decoupled consumers. Follow the existing messaging pattern and consider `WeakReferenceMessenger` when appropriate.
- Pair registration with activation and cleanup with deactivation. Avoid duplicate subscriptions after reopening a view. Apply the same ownership discipline to timers and event handlers.
- Avoid global mutable state and message chains that obscure which operation a user action triggers.

## 16. Design-Time Data and Preview Support

- Keep AXAML compatible with available preview tooling. Provide realistic sample data for useful states, independent of live services and runtime dependency resolution.
- Keep constructors and preview initialization free of database queries, network requests, and background work.
- Verify preview rendering separately from compilation and runtime bindings.

## 17. Collections and Data Presentation

- Use `ObservableCollection<T>` when additions and removals must update the view. Mutable items must notify changes to their own displayed properties.
- Use typed data templates with the item type as `x:DataType`. Bind explicitly to the parent when a row needs a screen-level command.
- Preserve selection and scroll position where practical. Avoid replacing entire collections unnecessarily. Batch high-frequency display updates without dropping required data. Preserve virtualization for large datasets where supported.
- Keep sorting, filtering, and display formatting separate from the authoritative data.

## 18. Prohibited MVVM Patterns

- Keep Views, named controls, window construction, service location, and application-wide service providers out of ViewModels. Avoid oversized ViewModels that combine unrelated responsibilities.
- Avoid business logic in code-behind, direct database or network calls in UI handlers, redundant command implementations, and duplication of `CanExecute` rules.
- Never disable compiled bindings globally to fix a local binding issue. Avoid arbitrary initialization delays, blocking waits, `async void` in ViewModels, and unmanaged fire-and-forget operations.
- Avoid introducing a second MVVM toolkit, a messaging system, a container, or a dedicated ViewModel for every visual element without a concrete reason.

## 19. Testing and Verification

- Keep ViewModels usable without opening a window. Obtain explicit approval before writing or modifying tests, creating test projects, or adding testing dependencies. A direct request covers its stated scope. Default to NUnit for new C# test projects and preserve existing frameworks unless migration is requested.
- Build the affected target and run relevant existing tests when available. Trace the complete interaction from AXAML to command, use case, observable state, and back to the View.
- Check startup, navigation, initial and changed inputs, command availability, dependent notifications, validation, repeated actions, cancellation, failures, and reopening where relevant.
- Report build, binding diagnostics, preview, and runtime checks separately. Identify unverified platforms and scenarios.

## Avalonia and Toolkit references

Consult the documentation matching the installed version when needed. See [MVVM](https://docs.avaloniaui.net/docs/fundamentals/the-mvvm-pattern/), [compiled bindings](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings), and [UI threading](https://docs.avaloniaui.net/docs/app-development/threading).
See the Toolkit guides for [observable properties](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty) and [relay commands](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/relaycommand).
