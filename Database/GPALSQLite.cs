// =============================================================================
// GPAL - Generally Positive Automation Library
// Copyright © 2026 Software Decisions, Inc. All rights reserved.
//
// This file is part of GPAL.
// Licensed under the Apache License, Version 2.0
//
// Primary development, architecture, and vision by Michael B. Vederman,
// CEO of Software Decisions, Inc., Texas.
//
// Internal development maintained privately.
// Public releases appear on GitHub: https://github.com/SoftwareDecisionsInc/GPAL.
//
// See LICENSE for full terms.
// =============================================================================

using System;
using System.Data.Common;
using Microsoft.Data.Sqlite;
using static GenerallyPositive.Enums;

namespace GenerallyPositive.SQLite
{
    /// <summary>
    /// SQLite for GPAL.Database, with Microsoft.Data.Sqlite. The database is one file, and nothing needs installing,
    /// so a workflow that keeps its own data adds this package and registers it once at startup.
    /// </summary>
    /// <example>
    /// <code>
    /// GPALSQLite.Register();
    ///
    /// IGPALGrid&lt;string&gt; trades = null;
    /// GPAL.Database
    ///     .WithDatabaseType(DatabaseType.SQLite)
    ///     .WithDatabaseName(@"C:\data\trades.db")
    ///     .WithSQLCommand("SELECT * FROM trades")
    ///     .ToGPALObject()
    ///     .SaveTo(out trades);
    /// </code>
    /// </example>
    public static class GPALSQLite
    {
        /// <summary>
        /// Hands GPAL the SQLite provider, so WithDatabaseType(DatabaseType.SQLite) can connect. Call it once, before
        /// the first GPAL.Database that uses SQLite.
        /// </summary>
        public static void Register()
        {
            GPAL.RegisterDatabaseProvider(new SQLiteProvider());
        }
    }

    /// <summary>
    /// Connects to a SQLite database file. WithDatabaseName names the file; SQLite has no server, user or password,
    /// and no stored procedures. A column's values may differ in type from row to row, so a DataTable read from
    /// SQLite holds each value as it came.
    /// </summary>
    internal sealed class SQLiteProvider : DatabaseProvider
    {
        public override DatabaseType DatabaseType => DatabaseType.SQLite;

        public override bool HasStoredProcedures => false;

        public override bool HasLooseColumnTypes => true;

        // SQLite has no stored procedures, so nothing comes back through a parameter, and its parameters only go in
        public override void MarkOutput(DbParameter parameter, bool hasValue)
        {
            GPAL.PublishSimpleEvent(GPALEventType.WARNING,
                $"[SQLite] hands no values back through parameters, so [{parameter.ParameterName}] only goes in and its output stays empty",
                null, GPALObjectType.Database);
        }

        // A pooled SQLite connection keeps its temp tables and settings for the next call, and keeps the file open
        // after Close, so a connection is not pooled: each call starts clean and the file is let go when it ends.
        // Open() holds one connection for a workflow that wants them shared. A connection string that sets Pooling
        // gets what it sets.
        public override DbConnection NewConnection(string connectionString)
        {
            SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder(connectionString);

            if (false == new DbConnectionStringBuilder { ConnectionString = connectionString }.ContainsKey("Pooling"))
                builder.Pooling = false;

            return new SqliteConnection(builder.ConnectionString);
        }

        public override string ConnectionStringFor(string serverName, string databaseName, string userName, string password)
        {
            return new SqliteConnectionStringBuilder { DataSource = databaseName }.ConnectionString;
        }

        public override int ErrorNumber(Exception ex)
        {
            return ex is SqliteException sqliteException ? sqliteException.SqliteErrorCode : 0;
        }
    }
}
