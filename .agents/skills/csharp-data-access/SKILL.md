---
name: csharp-data-access
description: Design, implement, or review C# relational data access with Dapper, SQL Server, and SQLite, including queries, transactions, and persistence.
---

# C# Data Access

Apply when designing, implementing, or reviewing relational data access in C#. Inspect the existing engine, provider, schema, package versions, target framework, and nearby feature before editing. Review section 35 before executing database operations.

## 1. General Data Access Principles

- Default to Dapper and explicit parameterized SQL for new relational data access. Keep operations readable, strongly typed, and independent of presentation logic.
- Identify expected row counts, failure outcomes, and ownership of connections and transactions. Preserve data integrity and existing contracts. Apply `csharp-clean-code` to handwritten C#.

## 2. Preferred Data Access Technology

| New workload | Preferred engine | Provider |
| --- | --- | --- |
| Shared records, concurrent users, multi-instance services | SQL Server | `Microsoft.Data.SqlClient` |
| Local storage, offline utilities, single-user applications | SQLite | `Microsoft.Data.Sqlite` |

- Select for deployment and concurrency requirements. Preserve existing providers, ADO.NET, Entity Framework, EF Core, and other established implementations unless migration is requested.
- Avoid additional ORMs, Dapper extensions, or multi-database abstractions without a demonstrated need. Respect package and framework compatibility.

## 3. Feature-Based Data Access Organization

- Keep repositories, projections, and queries close to their feature, such as `Products/ProductRepository.cs` and `Orders/OrderRepository.cs`.
- Share connection creation and settings infrastructure where useful. Preserve architectural boundaries and avoid unrelated folder restructuring or excessive file fragmentation.

## 4. Separation of Responsibilities

- Forms and ViewModels collect input and display outcomes. Application services coordinate workflows. Repositories execute SQL and map records. Domain code owns business decisions.
- Keep SQL, database connections, and Dapper types out of UI components. Keep dialogs and control updates out of repositories. Follow `winforms-development` or `avalonia-development` at the UI boundary.

## 5. Database Connection Management

- Open connections as late as practical. Dispose owned connections promptly with `using` or supported asynchronous disposal, including on failure and cancellation. Let providers manage pooling.
- Reuse the transaction's connection for all participants. Avoid global open connections, sharing sessions between unrelated concurrent operations, and opening a connection per loop iteration.
- Consume results before disposal. Make reader and connection lifetimes explicit for streaming operations. Leave caller-owned resources with their owner.

## 6. Database Connection Factory

- Prefer a focused constructor-injected factory when repositories share setup. Document whether connections are returned open or closed and who disposes them.
- Isolate provider-specific construction. Return a fresh instance per independent operation. Avoid caching live connections or introducing unnecessary factory abstractions.

## 7. Connection String Management

- Follow `csharp-configuration-management`. Validate typed settings and resolve credentials through protected storage. Keep development, test, and production targets distinct.
- Avoid hardcoded credentials, developer-specific paths, and logging connection strings. Preserve deployment settings. Never weaken connection security as a troubleshooting shortcut.

## 8. SQL Formatting and Readability

- Use uppercase keywords, four-space indentation, separate lines for major clauses, and one selected column per line for multiline queries.
- Choose descriptive aliases. Indent join predicates and continued conditions, parenthesize compound logic, and follow existing database naming and statement termination conventions.

## 9. SQL String Formatting in C#

- Keep simple parameterized SQL inside its repository method. Extract reusable definitions into feature-specific query classes and substantial reports into dedicated `.sql` files when clearer. Verify external scripts are packaged and loaded correctly.
- Prefer raw string literals where supported and verbatim strings for older C# versions. Choose descriptive variable names when several statements are present.
- Preserve established procedures and use new ones when they offer a concrete benefit.

## 10. Parameterized Queries and SQL Injection Prevention

- Bind external data values through Dapper parameters, including IDs, dates, search text, and filters. Never concatenate or interpolate untrusted values into SQL.
- For structural choices such as table names, columns, and sort directions, map supported inputs to fixed SQL fragments and reject unknown options.
- Keep executable SQL out of ordinary user-editable settings. Use least-privilege database access.

## 11. Dapper Method Selection

| Expected outcome | Dapper method with an asynchronous provider |
| --- | --- |
| Zero or more rows | `QueryAsync<T>` |
| Exactly one row | `QuerySingleAsync<T>` |
| Zero or one row | `QuerySingleOrDefaultAsync<T>` |
| First of one or more rows | `QueryFirstAsync<T>` |
| First row if present | `QueryFirstOrDefaultAsync<T>` |
| Non-query command | `ExecuteAsync` |
| Scalar result | `ExecuteScalarAsync<T>` |
| Multiple result sets | `QueryMultipleAsync` |

- Use synchronous counterparts when appropriate for the provider. Use single-row methods to expose duplicates in unique lookups. Enforce uniqueness in the database where required and authorized.
- Define deterministic ordering when choosing among multiple rows. Avoid fetching an entire collection for a single lookup.

## 12. Dapper Parameter Objects

- Match descriptive parameter names to placeholders. Prefer anonymous objects for simple commands and dedicated types for reusable contracts.
- Use `DynamicParameters` for output values or when explicit type, direction, size, precision, or scale is required. Avoid passing unrelated properties.

## 13. Strongly Typed Query Results

- Map known shapes to concrete C# types. Align column names with properties using aliases such as `product_code AS ProductCode` when needed.
- Match nullability, numeric types, and date representation. Reserve `dynamic` for genuinely unknown shapes. Avoid unnecessary copies of identical models.

## 14. Explicit Column Selection

- List required columns explicitly. Avoid `SELECT *` in application queries, ambiguous joined columns, and fetching unused large text or binary fields.
- Keep projections predictable when tables acquire new columns.

## 15. Null and Missing Record Handling

- Distinguish no row, SQL NULL, empty text, numeric zero, and failed queries. Use nullable types where appropriate. A non-nullable value type's default can hide a missing record.
- Return an empty collection for successful collection queries with no matches. Preserve errors on failure. Never substitute zero for a missing value.

## 16. Query and Repository Method Naming

- Identify the operation, entity, and lookup criteria. Examples include `GetProductByCodeAsync`, `GetActiveProductsAsync`, `ProductExistsAsync`, and `InsertOrderAsync`.
- Use plural names for collections and `Async` for asynchronous methods. Reserve `Save` for meaningful operations that intentionally encapsulate the write strategy.

## 17. Repository Design

- Group related persistence operations in focused feature repositories. Keep SQL discoverable and business calculations in their owning classes.
- Introduce interfaces for meaningful boundaries. Avoid automatic generic repositories, Unit of Work layers, and wrappers that simply rename Dapper calls.

## 18. Insert Operations and Generated Identifiers

- List insert columns and parameterize values. Validate required fields and retrieve generated IDs using the engine's supported mechanism within the correct statement or session.
- Associate child rows with the ID returned by the parent insert. Never infer ownership using `SELECT MAX(Id)` or the latest record across sessions.
- Preserve the logical execution identity during recovery. A returned ID alone does not establish commit success.

## 19. Update and Delete Operations

- Scope targeted changes with explicit filters and verified identifiers. Update only intended fields. Preserve soft-delete conventions and referential integrity.
- Verify affected rows where provider and command semantics are reliable. Investigate missing records, conflicts, and unexpected multi-row effects. Account for triggers, procedures, and suppressed counts.
- Review cascade effects before deletion. Follow section 35 for live operations.

## 20. Transaction Management

- Use a transaction for writes that must succeed together, such as an order and its line items.
- Use one open connection and explicitly pass the same transaction to each participating command. Commit only after all required operations succeed.
- Attempt rollback on failure while the transaction is active. Preserve both original and rollback failures. Reconcile an uncertain commit before replaying any write.
- Keep transactions short. Collect user input and call external services outside them. Respect isolation requirements and avoid unsupported nesting.

## 21. Asynchronous Database Operations

- Apply `csharp-async-programming`. Prefer native asynchronous I/O where supported. Await completion before disposing resources or reporting success.
- Keep blocking work off the UI thread. Avoid synchronous waits, unnecessary `Task.Run` around asynchronous APIs, and unbounded parallel queries. See section 41 for SQLite.

## 22. Dapper CommandDefinition Conventions

- Prefer `CommandDefinition` for cancellation, configured timeouts, and transaction participation. Use named arguments and match the installed Dapper API.
- Keep SQL, values, and execution settings visible. Avoid building a separate command framework around Dapper.

Example SQL Server repository method for modern C# with a factory that returns a closed, caller-owned `DbConnection`

```csharp
public async Task<Product?> GetProductByIdAsync(
    int productId,
    CancellationToken cancellationToken)
{
    const string sql = """
        SELECT
            ProductId,
            ProductCode,
            Description,
            IsActive
        FROM dbo.Products
        WHERE ProductId = @ProductId;
        """;

    var parameters = new { ProductId = productId };

    var command = new CommandDefinition(
        commandText: sql,
        parameters: parameters,
        commandTimeout: _databaseSettings.CommandTimeoutSeconds,
        cancellationToken: cancellationToken);

    using (DbConnection connection = _connectionFactory.CreateConnection())
    {
        await connection.OpenAsync(cancellationToken);

        Product? product =
            await connection.QuerySingleOrDefaultAsync<Product>(command);

        return product;
    }
}
```

## 23. Database Timeouts and Cancellation

- Configure connection and command timeouts separately, with explicit units and bounded defaults. Investigate slow operations before increasing limits.
- Distinguish cancellation, timeout, and database failure. Check transaction state and provider support. A cancelled wait does not establish that the server stopped or rolled back.
- Coordinate cleanup and resolve uncertain outcomes before retrying writes.

## 24. Optimistic Concurrency and Data Integrity

- Identify records subject to concurrent edits. Preserve existing version checks or use an appropriate concurrency token in the write predicate where warranted.
- Distinguish stale data from missing records and ordinary failures. Offer explicit conflict resolution to prevent accidental overwrites.
- Use authorized constraints for uniqueness. Preserve isolation requirements and avoid unnecessary locks.

## 25. Bulk Operations and Batch Processing

- Consider set-based statements or bulk APIs for large collections. Dapper multi-execution repeats commands for a parameter collection and does not guarantee native bulk-copy behavior.
- Respect provider parameter limits and memory constraints. Define batch sizes, ID mapping, ordering, transaction boundaries, and partial-failure behavior. Measure before adding infrastructure.

## 26. Query Performance and Efficiency

- Filter and project on the server where appropriate. Check repeated queries, N+1 access, unnecessary joins, sorting, grouping, and network round trips.
- Inspect representative execution plans and existing indexes for identified bottlenecks. Consider write costs and measure results before claiming gains.

## 27. Pagination and Large Result Sets

- Bound history queries with meaningful filters and page sizes. Use deterministic ordering with a unique tie-breaker. Consider keyset pagination for large sequences.
- Distinguish server-side filtering from filtering a loaded page. Preserve selection and scroll position where useful. Release connections before waiting for user interaction.

## 28. Joins, Multi-Mapping, and Complex Queries

- Use explicit joins and unambiguous projections. Prefer a focused reporting model when a flat row meets the requirement.
- For multi-mapping, verify column order and `splitOn`. Account for absent outer-join children and repeated parent rows in one-to-many relationships.
- Use multiple result sets where supported and clearer. Consume them in contract order and dispose the reader.

## 29. Stored Procedures

- Preserve established procedure contracts and permissions. Use `CommandType.StoredProcedure` and the appropriate qualified name, parameter types, sizes, and directions.
- Consume or close readers before relying on output values. Distinguish return codes, output parameters, row counts, and result sets.
- Keep project-managed definitions under version control. Avoid blanket conversions between inline SQL and procedures.

## 30. Numeric Precision and Storage

- Match database types, precision, and scale to the domain. Preserve the precision required for calculations and round for display at the presentation boundary.
- Verify provider-specific conversions and handling of missing and non-finite values. Avoid substituting zeros or formatted strings for numeric values.

## 31. Date and Time Management

- Prefer UTC for absolute events in new applications. Use `DateTimeOffset` when the original offset matters. Respect existing timestamp contracts, provider storage formats, and required precision.
- Distinguish dates from instants. Establish whether the database or application generates timestamps. Use typed parameters and account for daylight-saving transitions when converting local date boundaries.
- Prefer half-open ranges such as `ExecutionDate >= @StartDate AND ExecutionDate < @EndDateExclusive`.

## 32. Duplicate Prevention and Idempotency

- Assign a stable operation ID before a retryable submission. Reuse it for the same logical operation and assign a new ID to a separate request.
- If communication fails during commit, reconcile the recorded outcome using the stable ID before replay. Verify that any existing record matches the submitted operation.
- Use a database uniqueness guarantee where authorized. A preliminary existence query alone cannot prevent concurrent duplicates.

## 33. Database Error Handling and Recovery

- Follow `csharp-error-handling`. Preserve original exceptions and context. Distinguish connectivity, timeout, constraint, concurrency, invalid data, and uncertain completion failures.
- Preserve unsaved information. Retry only justified transient failures when replay is safe. Give users actionable feedback without exposing raw database errors.

## 34. Database Logging and Diagnostics

- Default to Serilog through `Microsoft.Extensions.Logging` in new applications. Record the operation, safe correlation ID, duration, timeout, retry, and transaction outcome as relevant.
- Avoid credentials, connection strings, sensitive parameters, entire result sets, duplicate exceptions, and excessive SQL logging. Apply `csharp-debugging` for troubleshooting.

## 35. Database Schema Changes and Migration Approval

- Distinguish drafting SQL and migration scripts from executing them. An implementation request covers the requested code. It does not independently authorize live changes.
- Inspect schema definitions first. Keep diagnostics read-only within authorized access. Confirm the intended target and scope before live operations.
- Obtain explicit authorization before live writes, schema changes, migrations, index changes, permission changes, resets, drops, or truncation. An explicit request authorizing the specific action and target is sufficient. Do not request approval twice.
- Explain destructive consequences and preserve appropriate backup and recovery procedures. Keep scripts scoped, reviewable, and version-controlled. Avoid automatic startup migrations unless established by project requirements.

## 36. Database Testing and Verification

- Follow `csharp-unit-testing`. Run relevant existing tests when available. Get explicit approval before writing or modifying tests, creating test projects, or adding testing dependencies. Default to NUnit for approved new test projects.
- Separate unit tests from database integration tests. Use isolated test databases and never run tests against production databases.
- Check mappings, NULL handling, cardinality, writes, rollback, duplicate prevention, numeric precision, cancellation, and timeouts where relevant. Verify engine-specific SQL against the intended provider. Report unavailable checks.

## 37. Legacy .NET Framework Compatibility

- Inspect target framework, language level, installed Dapper version, provider packages, and deployment architecture. Use compatible SQL string syntax and database APIs.
- Preserve existing `System.Data.SqlClient`, configuration files, binding redirects, and native dependencies where appropriate. Avoid unrelated framework upgrades and provider migrations.

## 38. Prohibited Data Access Patterns

- Avoid interpolated input, unrestricted identifiers, credentials in source, broad projections, global connections, uncontrolled concurrency, and database calls in UI handlers.
- Never conceal failed writes, fabricate missing values, infer inserted IDs from global maxima, or blindly retry writes with unknown outcomes.
- Avoid unauthorized live operations, tests against production databases, speculative ORM migrations, and redundant persistence layers.

## 39. Data Access Completion Checklist

- Check feature placement, provider compatibility, readable SQL, parameterization, explicit columns, mappings, expected cardinality, nullability, and precision.
- Trace connection and reader lifetime, transaction participation, cancellation, timeouts, concurrency, traceability, idempotency, recovery, and safe logging.
- Apply `csharp-code-review` during reviews and `csharp-refactoring` when preserving contracts through restructuring. Verify authorization for database execution.
- Build affected projects and run relevant existing tests when possible. Report actual outcomes, assumptions, and unverified provider behavior separately.

## 40. SQL Server-Specific Practices

- Prefer `Microsoft.Data.SqlClient` for new compatible projects. Qualify objects with their actual schema, such as `dbo.Products`. Match parameter types, lengths, and precision to the schema.
- Prefer `OUTPUT INSERTED.ProductId` for generated IDs where supported. Check enabled trigger restrictions before using direct `OUTPUT`. Treat returned IDs as provisional until commit is confirmed.
- Consider `rowversion` for optimistic concurrency and `SqlBulkCopy` or table-valued parameters for large writes. Preserve existing procedures and avoid unjustified locking hints, including `NOLOCK`.

## 41. SQLite-Specific Practices

- Prefer `Microsoft.Data.Sqlite` for new compatible projects. Resolve a predictable writable file path, verify the database opened, and preserve existing data during application updates.
- Enable and verify foreign key enforcement on each connection before starting a transaction. Where supported, configure `Foreign Keys=True` and check `PRAGMA foreign_keys`.
- Keep write transactions short. SQLite permits one writer at a time even in WAL mode. Consider WAL for suitable local deployments and account for related files during backup.
- Bound busy and locked waits using supported provider settings. Account for built-in retries before adding another retry policy.
- `Microsoft.Data.Sqlite` executes asynchronous ADO.NET methods synchronously. For potentially blocking desktop operations, consider a worker that owns its connection. Avoid assuming cancellation can interrupt an active synchronous call.
- Verify SQL dialect, ID retrieval, type conversions, and concurrency against the deployed SQLite version. Keep SQL Server-specific syntax out of SQLite queries.

### Provider references

Consult the installed versions alongside the [Dapper documentation](https://github.com/DapperLib/Dapper), [SQL Server OUTPUT restrictions](https://learn.microsoft.com/en-us/sql/t-sql/queries/output-clause-transact-sql), [SQLite connection options](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/connection-strings), [busy and locked errors](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/database-errors), [SQLite asynchronous limitations](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/async), and [SQLite WAL behavior](https://sqlite.org/wal.html).
