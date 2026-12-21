# GPAL.SQLite

SQLite for [GPAL](https://gpal.sditx.com/), the Generally Positive Automation Library.

GPAL.SQLite connects GPAL.Database to a SQLite database file, with Microsoft.Data.Sqlite. Reads, writes, the
Create, Read, Update and Delete verbs, parameters, Using and transactions work the same as on SQL Server,
which is built into GPAL. The connection itself lives in this package, so GPAL carries none of its weight
unless a workflow needs it.

## Use

Add the package, then register it once at startup, before the first GPAL.Database that uses SQLite:

```csharp
using GenerallyPositive;
using GenerallyPositive.SQLite;
using static GenerallyPositive.Enums;

GPALSQLite.Register();

IGPALGrid<string> rows = null;
GPAL.Database
    .WithDatabaseType(DatabaseType.SQLite)
    .WithDatabaseName(@"C:\data\trades.db")
    .WithSQLCommand("SELECT * FROM trades")
    .ToGPALObject()
    .SaveTo(out rows);
```

Without it, a chain with WithDatabaseType(DatabaseType.SQLite) connects to nothing and GPAL publishes an error
saying the package is needed. WithConnectionString works too, with WithDatabaseType(DatabaseType.SQLite) beside it.

## SQLite

- WithDatabaseName names the database file; SQLite has no server, user or password, and nothing needs installing
- SQLite has no stored procedures, so WithStoredProcedure publishes an error and runs nothing
- A column may hold values of different types from row to row, so a DataTable read from SQLite holds each value as it came
- Connections are not pooled, so each call starts clean and the file is let go when it ends; Open() keeps one connection for a workflow that wants a temp table or setting to carry from call to call

## Requirements

- Windows, on .NET 10 (target net10.0-windows) or .NET Framework 4.8
- GPAL, installed with this package

Documentation: https://gpal.sditx.com/docs/concepts
