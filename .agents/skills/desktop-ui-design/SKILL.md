---
name: desktop-ui-design
description: Design or review desktop UI layouts, visual hierarchy, accessibility, and user workflows for WinForms and Avalonia.
---

# Desktop UI Design

Apply when designing, modifying, or reviewing the appearance or usability of WinForms and Avalonia screens. Start with the user's task and inspect nearby screens, shared resources, and platform constraints. Keep existing branding and workflows unless a redesign is requested.

## 1. General Design Principles

- Make the screen's purpose, current state, and next available action apparent at a glance.
- Arrange information in workflow order. Keep frequent actions close to the information they affect. Minimize repeated entry, unnecessary navigation, and interruptions.
- Use alignment, whitespace, and consistent labels to show relationships. Give the most important information the strongest visual emphasis.

## 2. Default Visual Design Language

- For new interfaces and requested redesigns without an established style, combine **Modern Fluent** with **Industrial / Engineering** design.
- Use neutral surfaces, system typography, one restrained accent, subtle borders, and modest rounding where supported. Reserve shadows for elements that need separation, such as popovers.
- Keep key values, units, and status easy to compare. Give grids and working content most of the window. Keep headings and toolbars compact.
- On a list screen, emphasize the current selection and next action. On a settings screen, emphasize field grouping, validity, and Save. Adjust density for viewing distance, keyboard use, and touch.

## 3. Consistent Spacing System

Use a four-unit scale as a starting point. Dimensions in this guide are adjustable logical units. Respect platform scaling, font metrics, and existing design resources.

| Spacing | Typical use |
| ---: | --- |
| 4 | Closely related elements |
| 8 | Label to input, adjacent actions |
| 12 | Related controls or rows |
| 16 | Container padding and outer margins |
| 20 | Moderate separation between groups |
| 24 | Distinct sections |
| 32 | Major layout regions |
| 40 | Large content breaks where space permits |

- Keep internal gaps smaller than the gaps between groups. Align outer margins across sections.
- Use layout spacing, padding, and margins. Avoid empty labels, invisible spacer controls, and arbitrary offsets. Keep compact screens readable and touch targets comfortable.

## 4. Typography and Text Hierarchy

| Role | Suggested logical size | Weight |
| --- | ---: | --- |
| Application heading | 24 | Semibold |
| Page title | 20 | Semibold |
| Section heading | 16 | Semibold |
| Body and inputs | 14 | Regular |
| Buttons | 14 | Medium |
| Secondary text | 12–13 | Regular |
| Key value | 24–32 | Semibold |
| Primary outcome | 32–48 | Bold |

- Use only the roles a screen needs. Prefer the system UI font, such as Segoe UI on Windows. Use tabular digits or a suitable monospace font for aligned numbers and logs.
- Adapt the scale to the framework. WinForms font sizes often use points. Respect existing font settings and user scaling instead of copying logical sizes directly into point values.
- Use sentence case for routine labels and reserve capitals for short states such as PASS and FAIL. Let content wrap or reflow before reducing font size.

## 5. Color Palette and Semantic Colors

Use these starting values when the application has no palette. Define reusable resources by purpose. Verify actual foreground and background pairs, including text over accent fills.

| Role | Light | Dark |
| --- | --- | --- |
| Background | `#F5F6F8` | `#111827` |
| Primary surface | `#FFFFFF` | `#1F2937` |
| Secondary surface | `#EEF1F5` | `#293548` |
| Primary text | `#1F2937` | `#F3F4F6` |
| Secondary text | `#475569` | `#CBD5E1` |
| Decorative border | `#D1D5DB` | `#475569` |
| Primary accent | `#2563EB` | `#60A5FA` |
| Success | `#15803D` | `#4ADE80` |
| Warning | `#92400E` | `#FBBF24` |
| Error | `#B91C1C` | `#F87171` |

- Use blue for primary interaction, green for success, amber for attention, red for failure or destructive actions, and neutrals for inactive states. Pair color with a label, icon, or other visible cue.
- Use stronger contrast for required control boundaries and focus indicators than for decorative separators. Respect system high-contrast settings.

## 6. Light and Dark Theme Support

- Follow supported application and operating system preferences. Keep hierarchy and meaning consistent across themes. Avoid mixing hardcoded light surfaces with themed controls.
- Inspect icons, inputs, selections, validation messages, focus rings, and hover, pressed, and disabled states on their actual surfaces.
- Reuse theme resources in Avalonia and preserve native rendering where appropriate in WinForms. Avoid adding a theme engine during unrelated work.

## 7. Layout and Alignment

- Align headings with content and align related labels, inputs, values, and units along shared edges. Match heights across comparable controls.
- Use layout containers and content-aware sizing. Let primary content expand while keeping short fields and actions proportionate to their purpose.
- Avoid excessive nesting, overlapping controls, and clipped text. Group using whitespace before adding borders.

## 8. Window Sizing and Responsiveness

- Size the initial window to its content and define a usable minimum. Support resizing where appropriate. Avoid automatic maximization unless the workflow calls for it.
- Keep restored windows on available displays. Check laptop and desktop sizes, minimum and maximized layouts, multiple monitors, longer translations, and larger fonts.
- Where supported, inspect 100%, 125%, 150%, and 200% scaling. Reflow or scroll content as needed while keeping critical actions reachable. Avoid uniformly scaling the whole screen.

## 9. Buttons and Action Hierarchy

- Give each task one dominant primary action. Use specific labels such as “Import orders”, “Export report”, and “Save configuration”. Keep secondary and dismissal actions visually quieter.
- Separate destructive actions from frequent commands. Distinguish toggles from one-time actions. Prevent repeated activation while an exclusive operation is pending.
- Start with heights of 32–36 for standard actions and 40–48 for prominent actions, a minimum width of 88, horizontal padding of 16, and gaps of 8–12. Allow growth for fonts, translations, and touch.
- Show distinct hover, pressed, focus, and disabled states. Keep important actions labeled with text.

## 10. Forms and Data Entry

- Group fields in task order. Use persistent labels, indicate required values, distinguish read-only fields, and place units beside numeric values.
- Match controls to inputs. Use constrained numeric inputs for thresholds, a selection list for known options, checkboxes for independent settings, and radio buttons for a small set of exclusive choices.
- Size fields to expected values. Preserve input after errors and avoid asking for information already available. Provide a predictable keyboard path.

## 11. Input Validation and Error Presentation

- Describe the correction beside the affected field. Prefer “Enter a page size between 1 and 100” when those are the actual limits. Avoid generic errors and raw exception text.
- Provide space for messages without overlap. Preserve valid entries, focus the first invalid field on submission when helpful, and clear resolved errors promptly.
- Avoid a sequence of modal validation prompts. Keep technical details in appropriate diagnostics.

## 12. Navigation and Application Structure

- Match navigation to user tasks. Use a single window for a focused utility, tabs for related settings, a sidebar for distinct features, menus and toolbars for document work, or steps for a required sequence.
- Identify the current location, preserve relevant selection and history, and keep frequent destinations close. Avoid deep menus and unnecessary windows.
- Keep administration and configuration discoverable without interrupting the main workflow.

## 13. Data Grids and Tables

- Left-align text and identifiers, right-align quantities, and center compact statuses and checkboxes. Format timestamps consistently. Put units in headers for uniform columns or in a dedicated column for mixed units.
- Keep comparable precision consistent and show enough digits to explain decisions. Preserve the underlying business rules when formatting values.
- Represent missing values distinctly from zero. Pair an em dash with an explicit state such as Pending or Unavailable.
- Size columns to content and prioritize identifiers, key values, and status. Minimize horizontal scrolling. Use subtle separators and optional alternating rows. Preserve selection and scroll position during refreshes.
- Ensure selection highlighting leaves failure and warning indicators visible. Avoid filling every cell with status colors.

## 14. Status Indicators and Semantic States

| Meaning | Suggested label | Visual cue |
| --- | --- | --- |
| Idle | Ready | Neutral |
| Active | Loading or Saving | Blue |
| Intervention required | Waiting for input | Amber |
| Operation outcome | Completed or Failed | Green or red |
| Interrupted | Cancelled | Neutral |
| Connection issue | Offline or Disconnected | Amber or red |
| Persistence issue | Results not saved | Amber or red |

- Keep state indicators in stable locations. Distinguish operation progress from persistence. Completing an import does not guarantee the imported records were saved.
- Label stale data and unavailable information. Avoid contradictory signals, blinking, and color-only feedback.

## 15. Progress and Long-Running Operations

- Show the current operation, step count, and elapsed time when useful. Show a percentage only when it represents meaningful completion. Otherwise use an indeterminate indicator.
- Offer cancellation where supported and show “Cancelling” until cleanup completes. Disable conflicting actions while keeping independent tasks available.
- Keep required saving and finalization visible. Avoid announcing completion while those operations remain pending.

## 16. Dialogs and Confirmation Messages

- Reserve modal dialogs for decisions required before continuing. Use an informative title, explain the consequence, and identify the affected item or count.
- Use specific actions such as “Delete 24 results” and “Cancel”. Choose a safe default for consequential actions. Respect platform button order, keyboard behavior, ownership, and positioning.
- Keep dialogs proportionate to content. Avoid stacked dialogs and repetitive confirmations for routine reversible actions.

## 17. Notifications and User Feedback

- Acknowledge actions promptly. Use inline or temporary confirmation for routine saves, field-level feedback for invalid entries, and persistent summaries for completed runs.
- Keep connection loss, unsaved results, and other consequential failures visible until resolved or acknowledged. Offer an appropriate recovery action.
- Consolidate repeated notifications. Do not let transient messages obscure controls or carry the only copy of critical information.

## 18. Icons and Visual Assets

- Use one recognizable, appropriately licensed icon family with consistent stroke weight, sizing, and alignment. Prefer scalable assets where supported.
- Start with 16 units for inline indicators, 20 for toolbar actions, 20–24 for navigation, 24 for prominent actions, and 32–48 for useful empty-state illustrations. Size the interaction target independently.
- Provide accessible names and tooltips for icon-only actions. Verify visibility in supported themes. Avoid decorative clutter and emoji as permanent application icons.

## 19. Keyboard Navigation and Accessibility

- Support keyboard-only workflows with logical tab order, visible focus, associated labels, meaningful accessible names, and no unintended focus traps. Restore focus after dismissal.
- Honor existing shortcuts and platform conventions for Save, Open, Find, Copy, Paste, Refresh, and dismissal. Check Tab and Shift+Tab in both directions.
- Verify that Enter and Escape cannot accidentally start consequential actions. Provide alternatives to cues based solely on color, shape, or position.
- Check contrast, high-contrast settings, font scaling, and longer text across supported states.

## 20. Empty, Loading, and Error States

- Distinguish first use, no records, no filter matches, loading, failed retrieval, and disconnection. Give a relevant next action, such as “Create a record”, “Clear filters”, or “Reconnect”.
- Explain disabled and read-only states when the prerequisite is unclear. Make completed outcomes clear.
- Preserve useful content during refresh where appropriate. Mark old data as stale and never present missing values as valid data.

## 21. Motion and Animation

- Use brief motion only when it clarifies feedback or a transition. Respect reduced-motion preferences and keep interaction available.
- Avoid pulsing, flashing, continuous decorative movement, or animations that impede frequent operations, live updates, or responsiveness on slower systems.

## 22. Consistency Across Features

- Reuse spacing, typography, terminology, semantic resources, and action placement across feature folders. Give equivalent actions equivalent visual treatment.
- Share components and resources when multiple features need them. Keep distinct feature-specific styling local. Preserve familiar navigation and shortcuts.

## 23. Framework-Specific Implementation

- For WinForms, follow `winforms-development`. Preserve Visual Studio Designer editability and keep static UI in `.Designer.cs`. Use `TableLayoutPanel`, `FlowLayoutPanel`, `DataGridView`, and `ErrorProvider` where appropriate.
- For Avalonia, follow `avalonia-development`. Preserve MVVM boundaries. Define visual structure in AXAML using layouts such as `Grid` and `StackPanel`, shared styles, theme resources, and binding validation.
- Follow native platform conventions and the existing framework version. Obtain approval before adding third-party UI dependencies solely for appearance.

## 24. Existing UI Preservation and Redesign Scope

- For a new control, match adjacent controls. For a bug fix, change only the affected layout or behavior. Preserve unrelated branding, controls, dimensions, navigation, and shortcuts.
- For a screen redesign, confine changes to that screen and necessary shared resources. Check other consumers before changing shared styles. Expand to an application-wide redesign only when requested.
- Avoid replacing native controls with custom-drawn equivalents without a concrete benefit and a plan to preserve usability and accessibility.

## 25. Prohibited UI Design Patterns

- Avoid promotional website sections, oversized headings, excessive rounded cards, layered borders, gradients, shadows, decorative motion, and unrelated accent colors.
- Avoid arbitrary offsets, inconsistent heights, tiny text, clipped controls, fixed-resolution assumptions, avoidable horizontal scrolling, and wasted workspace.
- Avoid unexplained disabled controls, color-only results, ambiguous actions, interruptions for routine success, and inconsistent navigation.
- Never sacrifice Designer compatibility, MVVM boundaries, or established user workflows for appearance alone.

## 26. Visual Review and Completion Checklist

- Inspect the rendered UI when available. Use representative data, long labels, missing values, and error cases. Capture screenshots when appropriate, protecting sensitive information.
- Check alignment, spacing, typography, contrast, action hierarchy, navigation, validation, grid precision, units, and distinction between selection and status.
- Exercise keyboard focus, resizing, supported DPI levels, themes, and relevant loading, empty, error, and success states. Confirm existing workflows still work.
- Run applicable builds and existing tests when available. Report source inspection, compilation, Designer or preview checks, and runtime visual verification separately. State any unverified platforms or scenarios. A successful build alone cannot establish visual correctness.
