---
name: winforms-development
description: Create, modify or review WinForms forms and UserControls using Visual Studio Designer-compatible code.
---

# WinForms Development

Apply only when creating, modifying, or reviewing WinForms forms and UserControls. Inspect the existing feature, project settings, and related Designer files first. Preserve behavior and keep changes focused on the requested work.

For visual design and usability decisions, apply `desktop-ui-design` when available. Preserve the existing visual style during unrelated changes.

## 1. Visual Studio Designer Compatibility

- Declare and initialize all static controls in the corresponding `.Designer.cs` file. Keep static properties, layout, parent-child relationships, and event registration there so developers can select, move, resize, rename, and edit controls in Visual Studio.
- Preserve the partial class, `InitializeComponent()`, component disposal, and resource management. Use explicit construction, property assignments, `Controls.Add`, and conventional event registration.
- Preserve the order and pairing of `SuspendLayout()` and `ResumeLayout()`, and of `BeginInit()` and `EndInit()` where applicable.
- Never build static UI in the handwritten form or UserControl file, including through helpers such as `BuildUi()`. Keep loops, conditionals, LINQ, lambdas, custom builders, and runtime service calls out of `InitializeComponent()`.
- Never disable Designer support or remove Designer and resource files to work around an implementation problem.

## 2. File Structure and Feature-Based Organization

- Organize folders and namespaces by feature, business capability, or functional area within each architectural layer. Keep each feature's forms, dialogs, UserControls, and presentation helpers together.
- Avoid top-level folders grouped solely by type, such as `Forms`, `UserControls`, `Helpers`, `Validators`, and `Models`. Keep small features shallow. Reserve `Shared` for functionality genuinely reused by multiple features. Avoid catch-all folders such as `Misc` and `Utilities`.
- Keep feature-specific code with its owning feature. Preserve architectural boundaries and existing namespace conventions. Avoid moving unrelated files or introducing new layers to reorganize a feature.
- Create the appropriate `.cs`, `.Designer.cs`, and `.resx` companions together. Preserve matching namespaces and partial class names, Visual Studio nesting, resource associations, localization keys, and project metadata in both SDK-style and legacy projects.

Example presentation project with Visual Studio file nesting shown for each component

```text
Presentation/
├── OrderImport/
│   ├── OrderImportForm.cs
│   │   ├── OrderImportForm.Designer.cs
│   │   └── OrderImportForm.resx
│   ├── OrderSummaryControl.cs
│   │   ├── OrderSummaryControl.Designer.cs
│   │   └── OrderSummaryControl.resx
│   └── FileNameInputValidator.cs
├── Reporting/
│   └── ReportingForm.cs
│       ├── ReportingForm.Designer.cs
│       └── ReportingForm.resx
└── Shared/
    └── ConfirmationDialog.cs
        ├── ConfirmationDialog.Designer.cs
        └── ConfirmationDialog.resx
```

The companion files are siblings on disk. The indentation shows how Visual Studio groups them.

## 3. Separation of Responsibilities

- Keep event handlers, input collection, presentation formatting, runtime data binding, and UI updates in the handwritten form or UserControl file.
- Delegate business rules, workflows, service calls, and database operations to the appropriate classes outside the UI. Keep business rules independent of WinForms types.
- In Clean Architecture projects, group by feature within each layer. For example, `Presentation/OrderImport` calls use cases in `Application/OrderImport`, which depend on domain rules. Infrastructure implements application contracts for external services and storage. Wire concrete dependencies in the composition root.

## 4. Control Naming Conventions

- Name new controls and components `Purpose_ControlType`. Use PascalCase on both sides of a single underscore. Use the full type name without its namespace. Avoid abbreviated type prefixes and default Designer names.
- Lead with the purpose. Give related controls the same purpose when useful, such as `FileName_Label` and `FileName_TextBox`. Keep the Designer field name and the control's `Name` property consistent.
- Apply this convention to Designer-managed fields regardless of accessibility. It takes precedence over the general private field rule. Ordinary handwritten private fields retain the `_camelCase` convention, such as `_importService`.
- Keep form, dialog, and UserControl class names in PascalCase, such as `OrderImportForm`, `ConfirmationDialog`, and `OrderSummaryControl`. Use the actual custom class name as the instance suffix.
- Apply the convention to new controls and explicitly requested renames. Preserve existing names during unrelated changes. When renaming, update references, event handlers, event wiring, resource keys, and Designer metadata together.

| Element | Example names |
| --- | --- |
| Actions and status | `StartImport_Button`, `ImportStatus_Label`, `ImportProgress_ProgressBar`, `ConnectionStatus_PictureBox` |
| Text input | `FileName_TextBox`, `ExecutionLog_RichTextBox`, `ProductCode_MaskedTextBox` |
| Choices | `FileFormat_ComboBox`, `EnableLogging_CheckBox`, `ManualMode_RadioButton` |
| Numeric and date input | `BatchSize_NumericUpDown`, `StartDate_DateTimePicker` |
| Containers | `ImportConfiguration_GroupBox`, `ImportResults_Panel`, `Main_SplitContainer` |
| Layout | `Main_TableLayoutPanel`, `ActionButtons_FlowLayoutPanel`, `Configuration_TabControl`, `ImportSettings_TabPage` |
| Collections | `AvailableFields_ListBox`, `SelectedFields_CheckedListBox`, `Orders_ListView`, `Categories_TreeView` |
| Grids and columns | `ImportResults_DataGridView`, `OrderTotal_DataGridViewTextBoxColumn`, `Enabled_DataGridViewCheckBoxColumn` |
| Menus and toolbars | `Main_MenuStrip`, `ImportResults_ContextMenuStrip`, `SaveResults_ToolStripMenuItem`, `Main_ToolStrip` |
| Status bar | `Main_StatusStrip`, `Connection_ToolStripStatusLabel` |
| Components | `StatusRefresh_Timer`, `InputValidation_ErrorProvider`, `ImportResults_BindingSource`, `Configuration_ToolTip`, `OrderImport_BackgroundWorker` |
| Dialog components | `Configuration_OpenFileDialog`, `ImportResults_SaveFileDialog`, `Export_FolderBrowserDialog` |
| Custom controls | `SelectedOrder_OrderSummaryControl`, `Billing_AddressControl` |

## 5. Event Handlers and Method Organization

- Name control handlers `Purpose_ControlType_EventName`, such as `StartImport_Button_Click` and `FileFormat_ComboBox_SelectedIndexChanged`.
- Register static events once through the Designer. Keep handlers short and delegate substantial operations to named methods. Share behavior through ordinary methods instead of calling event handlers directly.
- Reserve `async void` for event handlers and required callbacks. Await task-returning methods and handle failures at the appropriate UI boundary.

For example, the Designer wires `Refresh_Button.Click += Refresh_Button_Click;`. The handwritten form contains the handler. Other callers can invoke `RefreshImportResults()` directly.

```csharp
private void Refresh_Button_Click(object sender, EventArgs e)
{
    RefreshImportResults();
}
```

## 6. Form Class Member Organization

- Follow established project ordering. Otherwise group constants, dependencies, private fields, constructors, properties, lifecycle events, control handlers, application operations, validation, UI updates, private helpers, and cleanup methods in that order.
- Keep related handlers adjacent and place high-level operations before their implementation details when practical.
- Omit empty groups and redundant heading comments. Avoid using excessive `#region` directives to hide unrelated responsibilities.

## 7. Layout and Resizing

- Prefer `TableLayoutPanel` for structured layouts and `FlowLayoutPanel` for related actions. Use `Dock`, `Anchor`, `AutoSize`, consistent `Margin` and `Padding`, and sensible minimum dimensions.
- Support resizing unless the interface requires a fixed size. Prevent overlap, clipping, and unreachable controls at supported sizes and DPI settings.
- Avoid unnecessary fixed coordinates, deep container nesting, and manual positioning in resize handlers when standard layout features suffice.

## 8. Visual Consistency and Usability

- Follow the application's fonts, control heights, spacing, alignment, capitalization, and color scheme. Preserve the existing design during unrelated changes.
- Align labels with inputs, group related controls, and make the primary action easy to identify. Use specific button text such as “Start Import” or “Clear Results”.
- Maintain readable contrast. Prefer system or established application colors. Avoid excessive decoration and unrelated visual redesigns.

## 9. Keyboard Navigation and Accessibility

- Set a logical `TabIndex` order and initial focus. Exclude noninteractive controls from tab navigation. Add keyboard shortcuts and accessible names where useful.
- Assign `AcceptButton` and `CancelButton` only when their actions are safe and predictable. Check that Enter and Escape cannot accidentally trigger destructive actions.
- Convey important status through text as well as color. Preserve usability at larger font sizes and supported display scaling levels.

## 10. Input Validation

- Validate input before starting work. Prefer constrained controls such as `NumericUpDown` and use `TryParse` for expected parsing failures. Respect the required culture and numeric formats.
- Explain how to correct invalid input. Use `ErrorProvider` for field-level feedback where appropriate, clear resolved errors, and focus the first invalid field when helpful.
- Avoid repeated modal errors and silent substitutions for invalid values. Keep authoritative business validation outside the form.

## 11. UI State Management

- Centralize related control updates in named methods. Derive availability from application state, including prerequisites and permissions. Never use button text, label text, or color as the source of state.
- Prevent duplicate execution and disable conflicting actions while busy. Restore the appropriate state after success, failure, or cancellation. Clear or identify stale results before a new run.
- Use an explicit state model when a Boolean cannot distinguish states such as initializing, running, and cancelling.

For example, when readiness and cancellation are tracked separately, update the related controls together.

```csharp
private void UpdateImportControls()
{
    StartImport_Button.Enabled = _isReady && !_isRunning;
    CancelImport_Button.Enabled = _isRunning && !_isCancelling;

    FileName_TextBox.Enabled = !_isRunning;
    ImportProgress_ProgressBar.Visible = _isRunning;
}
```

## 12. Asynchronous Operations and UI Responsiveness

- Use asynchronous I/O and keep long-running operations off the UI thread. Use `Task.Run` for CPU-bound work or compatible blocking calls only when threading and apartment requirements permit.
- Never use `.Wait()`, `.Result`, or `Thread.Sleep()` to block the UI thread. Avoid `Application.DoEvents()` as a responsiveness workaround.
- Marshal background UI updates to the UI thread with APIs supported by the target framework. Never disable illegal cross-thread operation checks. Limit frequent progress updates and observe asynchronous failures.

## 13. Cancellation and Form Closing

- Offer cancellation where supported, propagate tokens, and distinguish cancellation from failure. Keep exclusive operations blocked until cancellation and cleanup finish.
- Coordinate closing with active work without blocking the UI thread. Protect unsaved information, prevent callbacks into disposed forms, and release owned resources.
- Dispose cancellation token sources only after dependent work has finished.

## 14. DataGridView and Data Binding

- Define known static columns in the Designer. Use descriptive names, readable headers, and units where useful. Set `AutoGenerateColumns` deliberately and use `DataPropertyName` for explicitly bound columns to prevent duplicates.
- Prefer strongly typed data sources. Use `BindingSource` when it simplifies binding or navigation. Configure read-only behavior explicitly.
- Format numbers for display without losing numeric precision. Identify records through bound objects or stable keys when sorting changes row order.
- Preserve selection and scroll position when appropriate. Avoid unnecessary full refreshes and keep formatting and painting lightweight.

## 15. Dialogs and Message Boxes

- Supply the owner when appropriate and dispose owned modal dialogs after use. Store the dialog result in a descriptive local before testing it.
- Use consistent captions, icons, and button combinations. Confirm consequential actions with a safe default. Prefer inline feedback for routine operations.
- Give users actionable messages and preserve technical diagnostics in appropriate logs. Never hide failures or expose raw exception details to users.

```csharp
DialogResult confirmation = MessageBox.Show(
    owner: this,
    text: "Clear all import results?",
    caption: "Clear Import Results",
    buttons: MessageBoxButtons.YesNo,
    icon: MessageBoxIcon.Warning,
    defaultButton: MessageBoxDefaultButton.Button2);

if (confirmation != DialogResult.Yes)
{
    return;
}

ClearImportResults();
```

## 16. Constructors and Form Lifecycle

- Keep constructors lightweight and Designer-safe. Call `InitializeComponent()` exactly once per instance, including through constructor chaining. Provide a parameterless constructor when required by the Designer.
- Wire runtime dependencies at the composition root. Keep database queries, network requests, and long-running work out of constructors and design-time execution. Avoid relying solely on constructor-time `DesignMode` checks.
- Choose `Load`, `Shown`, `FormClosing`, and `FormClosed` according to the required lifecycle. Guard against repeated initialization when a control loads more than once.

## 17. Resource Management and Disposal

- Preserve the Designer-generated disposal pattern. Establish ownership before disposing resources. Leave shared and injected resources with their owners.
- Release owned dialogs, images, fonts, timers, and other disposable resources. Release replaced images when no longer in use. Avoid repeated allocation of drawing resources during UI updates.
- Stop timers and background work during shutdown. Unsubscribe from long-lived publishers and prevent late callbacks.

## 18. Reusable UserControls

- Extract a UserControl for a reusable or independently meaningful UI component. Avoid splitting trivial groups into separate controls.
- Preserve Designer support, including appropriate defaults and design-time property serialization. Keep internal controls private unless a specific requirement calls for exposure.
- Expose meaningful properties, methods, and events. Communicate through events or application contracts. Avoid direct dependencies on parent forms or concrete service implementations.

## 19. Dynamic Controls

- Create controls dynamically only when their quantity, structure, or existence depends on runtime information, such as user-defined fields or configurable filters.
- Keep permanent controls and the static hosting container in the Designer. Isolate runtime creation in focused methods and manage subscriptions and ownership.
- Dispose removed controls when no longer needed. Update data without rebuilding the interface when the structure is unchanged.

## 20. Framework Compatibility

- Check the target framework, C# version, DPI configuration, third-party controls, and Designer dependencies. Use supported APIs and syntax, including on legacy .NET Framework.
- Preserve existing control versions and scaling settings. Avoid unrelated framework migrations. Do not introduce third-party UI frameworks solely for visual changes without approval.
- Apply `csharp-clean-code` to handwritten C#. Preserve generated conventions and exclude `*.Designer.cs` and `*.resx` from style-only edits.

## 21. Verification and Completion Checklist

- Review the diff against the requested behavior, feature placement, naming, and project conventions. Run the relevant build and tests when available.
- Verify Visual Studio Designer opening and visual editability separately from compilation. A successful build alone does not establish Designer compatibility.
- Check resource loading, localization, layout, resizing, supported DPI settings, keyboard navigation, and focus.
- Check event wiring for missing or duplicate handlers. Exercise validation, responsiveness, repeated actions, success, failure, cancellation, and closing during active work as applicable.
- Check existing behavior for regressions. Report actual results, assumptions, failures, and unavailable checks, including any unverified Designer or runtime behavior.
