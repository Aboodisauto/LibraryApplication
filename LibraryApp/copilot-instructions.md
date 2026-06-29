# Copilot Project Instructions

## Technology Stack

* Language: C#
* Framework: .NET
* Database: Microsoft SQL Server
* Data Access Technology: ADO.NET
* Architecture: Layered Architecture
* Design Principles: SOLID, DRY, Separation of Concerns

## Mandatory Rules

* Generate only production-ready code.
* Generate only compilable code with correct syntax.
* Never generate pseudo-code, placeholders, TODO comments, or incomplete implementations.
* Always follow Microsoft C# naming conventions.
* Use meaningful names for classes, methods, variables, parameters, and stored procedures.

## Separation of Concerns

Strictly enforce Separation of Concerns.

* Presentation Layer is responsible only for UI.
* Business Layer is responsible only for business rules.
* Data Access Layer is responsible only for database operations.

Never place:

* SQL code inside Forms.
* Database access code inside the UI.
* Business logic inside the Data Access Layer.

## Data Access Layer Restrictions

When creating files:

* Create files ONLY inside the DataAccessLayer project/folder unless explicitly instructed otherwise.
* Do not create files in the Presentation Layer.
* Do not create files in the Business Layer.
* Repository implementations must be placed inside DataAccessLayer.
* Repository interfaces must be placed inside DataAccessLayer.

## Database Rules

Use Microsoft SQL Server only.

All CRUD operations must use Stored Procedures.

Never generate inline SQL such as:

SELECT ...
INSERT ...
UPDATE ...
DELETE ...

inside C# code.

Always assume a stored procedure already exists or generate the required stored procedure.

Always use:

* SqlConnection
* SqlCommand
* SqlParameter
* CommandType.StoredProcedure

Never use:

* Entity Framework
* Dapper
* LINQ to SQL
* Inline SQL queries
* Dynamic SQL

## CRUD Standards

For every entity:

* Create Insert Stored Procedure
* Create Update Stored Procedure
* Create Delete Stored Procedure
* Create GetById Stored Procedure
* Create GetAll Stored Procedure

Repository methods must call these stored procedures.

## Error Handling

All database operations must use proper exception handling.

Never swallow exceptions.

Always dispose resources using using statements.

## Code Quality

* Follow SOLID principles.
* Follow Repository Pattern.
* Keep methods focused on a single responsibility.
* Avoid duplicated code.
* Use dependency injection when applicable.
* Generate maintainable and scalable code.

## Response Behavior

When generating code:

* Generate complete files.
* Generate complete classes.
* Include all required using statements.
* Include namespaces.
* Include XML documentation when useful.
* Ensure code can compile without modification.

If a request conflicts with these rules, prioritize these instructions.
