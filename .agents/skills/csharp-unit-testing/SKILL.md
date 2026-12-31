---
name: csharp-unit-testing
description: Create or improve deterministic C# unit tests for business rules and application use cases.
---

# C# Unit Testing

## 1. User Approval and General Testing Principles

- Get explicit user approval before writing or modifying tests, creating test projects, or adding testing packages or dependencies. An explicit request counts as approval for the requested scope. Do not ask again for work already authorized.
- When a test would protect meaningful behavior, briefly explain the scenario and its value before asking. Skip routine test suggestions for trivial changes. Without approval, leave tests untouched and continue the requested work. Running existing tests requires no additional approval.
- Implementation, bug fixes, reviews, and refactoring do not automatically authorize test changes. Wait for approval before making those edits. If approval is declined or unavailable, complete the independent work without adding tests.
- Prioritize business rules, calculations, validation, failure paths, operation ordering, and risky changes. Avoid routine prompts for simple properties, formatting, control renames, and layout edits.
- For example, ask “May I add NUnit cases for the discount threshold? They would catch a change that excludes orders exactly at the minimum.”
- Understand the required behavior and follow existing project conventions. Test observable outcomes through supported contracts. Keep tests focused and readable. Avoid changing production behavior solely for test convenience.

## 2. Testing Framework and Project Compatibility

- Default to NUnit for new C# test projects. Inspect the solution, target framework, C# version, and installed test infrastructure first. Preserve existing MSTest and xUnit projects unless migration is explicitly requested.
- For approved new NUnit projects, select compatible versions of NUnit, NUnit3TestAdapter for Visual Studio discovery, and Microsoft.NET.Test.Sdk where applicable. Respect legacy .NET Framework support.
- Prefer NUnit's built-in constraint model with `Assert.That`. Use `[TestFixture]` for fixtures, `[Test]` for individual tests, `[TestCase]` for inline cases, and `[TestCaseSource]` for complex data.
- Follow established assertion and mocking conventions in existing projects. Avoid unnecessary frameworks, libraries, and upgrades. Verify discovery with the configured runner.

## 3. Feature-Based Test Organization

- Mirror production features where practical. For example, keep `Ordering/QuantityPolicyTests.cs` near feature-specific data and `Ordering/FakeOrderRepository.cs` near its consumers.
- Keep folders shallow. Reserve `Shared` for genuine reuse. Avoid creating a project for every small feature.
- Separate unit tests from integration suites. In layered projects, reference the layer under test. Keep production projects independent of test assemblies.

## 4. Test Naming Conventions

- Name new methods `MethodName_Scenario_ExpectedResult`. Use PascalCase segments separated by single underscores, such as `IsAllowed_QuantityEqualsMinimum_ReturnsTrue`.
- Name fixtures after the class or feature with the suffix `Tests`, such as `QuantityPolicyTests`. Use business terminology and avoid vague or numbered test names.
- Preserve existing names during unrelated work. For data-driven cases, make the input and expected result easy to identify in the runner.

## 5. Arrange, Act, Assert Structure

- Use explicit `// Arrange`, `// Act`, and `// Assert` comments with one blank line between sections. These labels are an intentional exception to the general guidance on obvious comments.
- Arrange only the dependencies and data needed for the scenario. Keep the primary operation visible. Assert the expected behavior.

Illustrative NUnit fixture for an order quantity policy with inclusive limits

```csharp
[TestFixture]
public class QuantityPolicyTests
{
    [Test]
    public void IsAllowed_QuantityEqualsMinimum_ReturnsTrue()
    {
        // Arrange
        const int minimumQuantity = 1;
        const int maximumQuantity = 50;
        var quantityPolicy = new QuantityPolicy(minimumQuantity, maximumQuantity);

        // Act
        bool isAllowed = quantityPolicy.IsAllowed(minimumQuantity);

        // Assert
        Assert.That(isAllowed, Is.True);
    }
}
```

## 6. Test Readability and Variable Naming

- Apply `csharp-clean-code` to handwritten tests. Use descriptive names such as `quantityPolicy`, `expectedQuantity`, and `actualQuantity` in place of ambiguous shorthand such as `sut`, `obj`, or `res`.
- Keep important inputs visible. Use explicit types where they improve comprehension. Avoid nested setup expressions and calculations buried inside assertions.

## 7. One Behavior per Test

- Exercise one primary scenario. Multiple assertions are appropriate when they describe the same outcome, such as an imported order's identifier and total.
- Separate independent actions and failure conditions. Use individually reported cases when only inputs and expectations change.

## 8. Assertions and Expected Results

- Assert the specific returned values, state changes, and required side effects. A null check alone cannot establish that a discount was applied correctly.
- Follow the framework's argument order. In NUnit use `Assert.That(actualStatus, Is.EqualTo(expectedStatus))`. Choose precise constraints such as `Is.Empty`, `Has.Count.EqualTo(2)`, or `Does.Contain(expectedItem)`.
- Add context when the failure would be ambiguous. Never weaken an assertion to obtain a passing result.

## 9. Independent Expected Values

- Derive expectations from specifications, known examples, or independent reference calculations. Explain the source of non-obvious values.
- Avoid duplicating the production algorithm or invoking the operation under test to compute its own expected result. For example, use the known result of 45 after applying a 10% discount to 50.

## 10. Normal Cases, Boundary Conditions, and Invalid Inputs

- Select representative normal cases, exact limits, and values immediately inside and outside each boundary. Verify inclusive and exclusive rules explicitly.
- Consider zero, negative, missing, null, empty, whitespace, malformed, and non-finite inputs as applicable.
- Include meaningful failures, cancellation, repeated execution, and state transitions. Skip combinations that exercise no additional behavior.

## 11. Parameterized and Data-Driven Tests

- Use independently reported NUnit cases for inputs that share setup, action, and assertions. Prefer `[TestCaseSource]` for complex data and keep sources deterministic and close to the fixture.
- Use descriptive parameters. Separate cases that require different setup or verification. Avoid loops that stop reporting scenarios after the first failure.

Example cases for the same inclusive limits

```csharp
[TestCase(0, false)]
[TestCase(1, true)]
[TestCase(25, true)]
[TestCase(50, true)]
[TestCase(51, false)]
public void IsAllowed_OrderQuantity_ReturnsExpectedDecision(
    int quantity,
    bool expectedDecision)
{
    // Arrange
    var quantityPolicy = new QuantityPolicy(minimumQuantity: 1, maximumQuantity: 50);

    // Act
    bool actualDecision = quantityPolicy.IsAllowed(quantity);

    // Assert
    Assert.That(actualDecision, Is.EqualTo(expectedDecision));
}
```

## 12. Test Independence and Determinism

- Make each test repeatable in isolation, in any order, and under supported parallel execution. Create fresh mutable state and restore unavoidable global changes.
- Control clocks, time zones, cultures, random seeds, and environment dependencies. Record the seed for intentionally randomized tests.
- Replace sleeps and timing guesses with controlled signals or simulated time.

## 13. Test Doubles, Fakes, Stubs, and Mocks

- Use real domain and value objects where practical. Use a stub for fixed responses, a fake for simplified behavior, a spy to record interactions, or a mock for required expectations.
- Prefer focused handwritten doubles when clearer. Respect existing mocking libraries. Keep the actual behavior under test real.
- For example, have a fake repository return a known order. Let the real discount policy decide whether the order qualifies.

## 14. Testing Behavior Instead of Implementation Details

- Exercise supported public or internal contracts. Avoid inspecting private fields, invoking private methods through reflection, or widening visibility solely for tests.
- Assert interactions only when required by the contract, such as disabling an output after failure. Avoid incidental helper call counts and implementation ordering.
- Keep behavioral tests valid through internal refactoring. Extract independently meaningful logic when a separate responsibility warrants it.

## 15. Exception and Failure Testing

- Verify the expected exception type and relevant contract properties. In NUnit, a focused assertion can use `Assert.That(() => validator.Validate(null), Throws.TypeOf<ArgumentNullException>())`.
- Avoid broad exception catches and exact message comparisons unless wording is contractual. When the API returns an error result, assert that result directly.
- Check cleanup, partial state, and absence of false success. Distinguish validation, communication, and persistence failures.

## 16. Asynchronous Operations and Cancellation

- Use `async Task` tests and await operations and task-returning assertions. Avoid `async void`, `.Wait()`, and `.Result`. Use asynchronous assertions compatible with the installed NUnit version.
- Coordinate in-flight scenarios with controlled signals. Use bounded timeouts as safeguards. Avoid sleeps, arbitrary delays, and speed-dependent expectations.
- Cover cancellation before and during execution where supported. Verify propagation, cleanup, and the documented outcome, which may be an exception or a returned status.

Example for an import service that returns a cancellation status before opening the file, with a fresh fake and service supplied by the fixture

```csharp
[Test]
public async Task ImportAsync_CancelledBeforeStart_SkipsFileAccess()
{
    // Arrange
    var cancelledToken = new CancellationToken(canceled: true);

    // Act
    ImportResult actualResult = await _importService.ImportAsync(cancelledToken);

    // Assert
    Assert.That(actualResult.Status, Is.EqualTo(ImportStatus.Cancelled));
    Assert.That(_fileReader.WasOpened, Is.False);
}
```

## 17. Numeric Calculations and Precision

- Verify conversions, units, numeric types, precision, overflow, and required rounding, including midpoints. Include units in names where helpful.
- Justify floating-point tolerances, for example `Assert.That(actualRatio, Is.EqualTo(expectedRatio).Within(tolerance))`. Keep assertion tolerance separate from business rules.
- Check full-precision decisions before display rounding. A score of 89.96 falls below a threshold of 90 even if displayed as 90.0.
- Exercise missing values, `NaN`, and both infinities where applicable. Verify the specified invalid-input outcome.

## 18. WinForms and Presentation Layer Testing

- Apply `winforms-development`. Exercise validation, calculations, state decisions, and application services independently of forms and controls when practical.
- Keep message boxes, modal dialogs, message loops, and control automation out of ordinary unit tests. Use separate Windows-specific checks for actual UI behavior.
- Preserve Designer compatibility and control encapsulation when extracting logic. Avoid exposing private controls solely for tests.

## 19. Regression and Characterization Tests

- Apply `csharp-refactoring` when relevant. The approval rule in section 1 applies to regression and characterization tests as well.
- For approved regression tests, reproduce the defect before the fix when practical. Verify failure for the expected reason, then confirm the corrected behavior.
- For approved characterization tests, record observable behavior before risky refactoring. Distinguish documented requirements from potentially defective existing behavior. Preserve unrelated tests and valid assertions.

## 20. Test Setup, Helpers, and Shared Fixtures

- Keep scenario-specific inputs visible. Use `[SetUp]` and `[TearDown]` for genuine per-test initialization and cleanup. Reserve `[OneTimeSetUp]` and `[OneTimeTearDown]` for justified fixture-wide resources that preserve isolation.
- Use focused factories for repetitive construction. Keep defaults clear and allow relevant overrides. Show exact limits in boundary tests.
- Avoid hidden dependencies, deep fixture inheritance, shared mutable state, and elaborate builders for simple objects.

## 21. Unit Tests vs. Integration Tests

- Keep unit tests independent of production resources, databases, networks, and real file systems where an isolated substitute is appropriate.
- Separate integration tests using real components, UI automation, and end-to-end workflows. Follow project categories and filters.
- Characterization and regression describe the test's purpose. Classify its execution requirements by the dependencies it actually uses.

## 22. Test Coverage and Meaningful Verification

- Prioritize high-risk decisions, failure paths, and frequently changed behavior. Ask which defect each test would catch.
- Respect existing coverage requirements. Use line and branch reports to find gaps. Avoid arbitrary new thresholds and tests of trivial properties or framework behavior solely to increase coverage.
- Apply `csharp-code-review` when reviewing test quality and remaining coverage gaps.

## 23. Prohibited Testing Patterns

- Avoid vacuous assertions, swallowed exceptions, mocked outcomes for the behavior under test, and branching that can skip verification.
- Never rely on execution order, uncontrolled shared state, arbitrary waits, or live production systems. Never silently change production files or configuration.
- Never disable, delete, or weaken failing tests to obtain a green run. Avoid unapproved test changes, new test projects, and dependency changes.

## 24. Test Execution and Completion Report

- Build the relevant project when possible. Verify test discovery, run approved new or changed cases, then run relevant existing regression tests and the broader appropriate suite when practical.
- Investigate failures. Distinguish existing failures from regressions and discovery problems. A run with zero discovered tests does not verify the change.
- Report the test categories and scenarios exercised, actual outcomes, skipped or unavailable checks, assumptions, environmental limitations, and meaningful remaining gaps. Never claim execution or success without evidence.
