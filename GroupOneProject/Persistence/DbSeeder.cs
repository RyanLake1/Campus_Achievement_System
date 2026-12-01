using Microsoft.Data.Sqlite;

namespace GroupOneProject.Persistence;

/// <summary>
/// Seeds initial development data into the SQLite database when tables are empty.
/// </summary>
public static class DbSeeder
{
    private static readonly Guid AlexOrganizationId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid SarahOrganizationId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    /// <summary>
    /// Seeds organizations, students, organization members, and events if not already present.
    /// </summary>
    public static void Seed()
    {
        using var connection = DbInitializer.OpenConnection();
        using var transaction = connection.BeginTransaction();

        SeedOrganizations(connection, transaction);
        SeedStudents(connection, transaction);
        SeedOrgMembers(connection, transaction);
        SeedEvents(connection, transaction);

        transaction.Commit();
    }

    private static bool TableHasRows(SqliteConnection connection, SqliteTransaction transaction, string tableName)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = $"SELECT EXISTS(SELECT 1 FROM {tableName});";
        return Convert.ToInt64(command.ExecuteScalar()) != 0;
    }

    private static void SeedOrganizations(SqliteConnection connection, SqliteTransaction transaction)
    {
        if (TableHasRows(connection, transaction, "Organizations"))
        {
            return;
        }

        var organizations = new[]
        {
            (Id: AlexOrganizationId, Name: "Volunteer Alliance", Email: "volunteer@charlotte.edu"),
            (Id: SarahOrganizationId, Name: "Career & Leadership Club", Email: "leadership@charlotte.edu")
        };

        foreach (var org in organizations)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO Organizations (OrganizationId, Name, Email)
                VALUES ($id, $name, $email);";
            command.Parameters.AddWithValue("$id", org.Id.ToString());
            command.Parameters.AddWithValue("$name", org.Name);
            command.Parameters.AddWithValue("$email", org.Email);
            command.ExecuteNonQuery();
        }
    }

    private static void SeedStudents(SqliteConnection connection, SqliteTransaction transaction)
    {
        if (TableHasRows(connection, transaction, "Students"))
        {
            return;
        }

        var students = new[]
        {
            (Id: 1, Name: "John Smith", Email: "john@example.com"),
            (Id: 2, Name: "Jane Doe", Email: "jane@example.com")
        };

        foreach (var student in students)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO Students (StudentId, Name, Email, Points)
                VALUES ($id, $name, $email, 0);";
            command.Parameters.AddWithValue("$id", student.Id);
            command.Parameters.AddWithValue("$name", student.Name);
            command.Parameters.AddWithValue("$email", student.Email);
            command.ExecuteNonQuery();
        }
    }

    private static void SeedOrgMembers(SqliteConnection connection, SqliteTransaction transaction)
    {
        if (TableHasRows(connection, transaction, "OrgMembers"))
        {
            return;
        }

        var members = new[]
        {
            (
                Id: Guid.Parse("11111111-1111-1111-1111-111111111111"),
                OrgId: AlexOrganizationId,
                Name: "Alex Johnson",
                Email: "alex@charlotte.edu"
            ),
            (
                Id: Guid.Parse("22222222-2222-2222-2222-222222222222"),
                OrgId: AlexOrganizationId,
                Name: "Sarah Williams",
                Email: "sarah@charlotte.edu"
            )
        };

        foreach (var member in members)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO OrgMembers (OrgMemberId, OrganizationId, Name, Email, Password)
                VALUES ($id, $orgId, $name, $email, $password);";
            command.Parameters.AddWithValue("$id", member.Id.ToString());
            command.Parameters.AddWithValue("$orgId", member.OrgId.ToString());
            command.Parameters.AddWithValue("$name", member.Name);
            command.Parameters.AddWithValue("$email", member.Email);
            command.Parameters.AddWithValue("$password", string.Empty);
            command.ExecuteNonQuery();
        }
    }

    private static void SeedEvents(SqliteConnection connection, SqliteTransaction transaction)
    {
        if (TableHasRows(connection, transaction, "Events"))
        {
            return;
        }

        var events = new[]
        {
            (
                EventId: Guid.Parse("c1111111-1111-1111-1111-111111111111"),
                Name: "Fall Volunteer Fair",
                OrganizationId: AlexOrganizationId,
                AttendActivityId: Guid.Parse("d1111111-1111-1111-1111-111111111111")
            ),
            (
                EventId: Guid.Parse("c2222222-2222-2222-2222-222222222222"),
                Name: "Campus Food Drive",
                OrganizationId: AlexOrganizationId,
                AttendActivityId: Guid.Parse("d2222222-2222-2222-2222-222222222222")
            ),
            (
                EventId: Guid.Parse("c3333333-3333-3333-3333-333333333333"),
                Name: "Student Leadership Workshop",
                OrganizationId: SarahOrganizationId,
                AttendActivityId: Guid.Parse("d3333333-3333-3333-3333-333333333333")
            ),
            (
                EventId: Guid.Parse("c4444444-4444-4444-4444-444444444444"),
                Name: "Career Development Night",
                OrganizationId: SarahOrganizationId,
                AttendActivityId: Guid.Parse("d4444444-4444-4444-4444-444444444444")
            ),
            (
                EventId: Guid.Parse("c5555555-5555-5555-5555-555555555555"),
                Name: "Community Service Day",
                OrganizationId: SarahOrganizationId,
                AttendActivityId: Guid.Parse("d5555555-5555-5555-5555-555555555555")
            )
        };

        foreach (var ev in events)
        {
            using (var eventCmd = connection.CreateCommand())
            {
                eventCmd.Transaction = transaction;
                eventCmd.CommandText = @"
                    INSERT INTO Events (EventId, EventName)
                    VALUES ($eventId, $eventName);";
                eventCmd.Parameters.AddWithValue("$eventId", ev.EventId.ToString());
                eventCmd.Parameters.AddWithValue("$eventName", ev.Name);
                eventCmd.ExecuteNonQuery();
            }

            using (var eventOrgCmd = connection.CreateCommand())
            {
                eventOrgCmd.Transaction = transaction;
                eventOrgCmd.CommandText = @"
                    INSERT INTO EventOrganizations (EventId, OrganizationId)
                    VALUES ($eventId, $organizationId);";
                eventOrgCmd.Parameters.AddWithValue("$eventId", ev.EventId.ToString());
                eventOrgCmd.Parameters.AddWithValue("$organizationId", ev.OrganizationId.ToString());
                eventOrgCmd.ExecuteNonQuery();
            }

            using (var activityCmd = connection.CreateCommand())
            {
                activityCmd.Transaction = transaction;
                activityCmd.CommandText = @"
                    INSERT INTO Activities (ActivityId, EventId, Name, Description, PointValue, StartTime, EndTime, LocationInVenue)
                    VALUES ($activityId, $eventId, 'Attend', 'Attend the event', 10, NULL, NULL, NULL);";
                activityCmd.Parameters.AddWithValue("$activityId", ev.AttendActivityId.ToString());
                activityCmd.Parameters.AddWithValue("$eventId", ev.EventId.ToString());
                activityCmd.ExecuteNonQuery();
            }
        }
    }
}
