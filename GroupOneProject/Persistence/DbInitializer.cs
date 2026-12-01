using Microsoft.Data.Sqlite;

namespace GroupOneProject.Persistence;

/// <summary>
/// Initializes the SQLite database schema and creates database connections.
/// </summary>
public static class DbInitializer
{
    public const string ConnectionString = "Data Source=app.db";

    /// <summary>
    /// Creates and returns a SQLite connection with foreign keys enabled.
    /// </summary>
    public static SqliteConnection OpenConnection()
    {
        SqliteConnection connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using SqliteCommand pragmaCommand = connection.CreateCommand();
        pragmaCommand.CommandText = "PRAGMA foreign_keys = ON;";
        pragmaCommand.ExecuteNonQuery();

        return connection;
    }

    /// <summary>
    /// Creates all required SQLite tables if they do not already exist.
    /// </summary>
    public static void InitializeDatabase()
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Students (
                StudentId INTEGER PRIMARY KEY NOT NULL,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE COLLATE NOCASE,
                Points INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS Organizations (
                OrganizationId TEXT PRIMARY KEY NOT NULL,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS OrgMembers (
                OrgMemberId TEXT PRIMARY KEY NOT NULL,
                OrganizationId TEXT NOT NULL,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE COLLATE NOCASE,
                Password TEXT NOT NULL DEFAULT '',
                FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Events (
                EventId TEXT PRIMARY KEY NOT NULL,
                EventName TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS EventOrganizations (
                EventId TEXT NOT NULL,
                OrganizationId TEXT NOT NULL,
                PRIMARY KEY (EventId, OrganizationId),
                FOREIGN KEY (EventId) REFERENCES Events(EventId) ON DELETE CASCADE,
                FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Activities (
                ActivityId TEXT PRIMARY KEY NOT NULL,
                EventId TEXT NOT NULL,
                Name TEXT NOT NULL,
                Description TEXT NOT NULL,
                PointValue INTEGER NOT NULL,
                StartTime TEXT,
                EndTime TEXT,
                LocationInVenue TEXT,
                FOREIGN KEY (EventId) REFERENCES Events(EventId) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS ActivityRules (
                ActivityId TEXT NOT NULL,
                RuleName TEXT NOT NULL,
                PRIMARY KEY (ActivityId, RuleName),
                FOREIGN KEY (ActivityId) REFERENCES Activities(ActivityId) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS ParticipationRecords (
                Id TEXT PRIMARY KEY NOT NULL,
                StudentId INTEGER NOT NULL,
                ActivityId TEXT NOT NULL,
                EventId TEXT,
                OccurredAt TEXT NOT NULL,
                FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
                FOREIGN KEY (ActivityId) REFERENCES Activities(ActivityId) ON DELETE CASCADE,
                FOREIGN KEY (EventId) REFERENCES Events(EventId) ON DELETE SET NULL
            );

            CREATE TABLE IF NOT EXISTS Rewards (
                RewardID TEXT PRIMARY KEY NOT NULL,
                RewardName TEXT NOT NULL,
                Cost INTEGER NOT NULL,
                Quantity INTEGER NOT NULL
            );";
        command.ExecuteNonQuery();
        Console.WriteLine("Database Created Successfully");
    }
}
