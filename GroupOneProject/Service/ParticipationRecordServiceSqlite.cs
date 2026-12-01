using System.Globalization;
using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Persistence;
using GroupOneProject.Service.ParticipationRules;
using Microsoft.Data.Sqlite;

namespace GroupOneProject.Service;

/// <summary>
/// Stores participation records in SQLite and calculates totals from persisted records.
/// </summary>
public class ParticipationRecordServiceSqlite : IParticipationService, IStudentDashboardService
{
    /// <inheritdoc />
    public void Add(ParticipationRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        using var connection = DbInitializer.OpenConnection();

        using (var checkCmd = connection.CreateCommand())
        {
            checkCmd.CommandText = "SELECT EXISTS(SELECT 1 FROM ParticipationRecords WHERE Id = $id);";
            checkCmd.Parameters.AddWithValue("$id", record.Id.ToString());
            if (Convert.ToInt64(checkCmd.ExecuteScalar()) != 0)
            {
                throw new InvalidOperationException($"Participation record {record.Id} is already managed.");
            }
        }

        using var insertCmd = connection.CreateCommand();
        insertCmd.CommandText = @"
            INSERT INTO ParticipationRecords (Id, StudentId, ActivityId, EventId, OccurredAt)
            VALUES ($id, $studentId, $activityId, $eventId, $occurredAt);";
        insertCmd.Parameters.AddWithValue("$id", record.Id.ToString());
        insertCmd.Parameters.AddWithValue("$studentId", record.Student.StudentId);
        insertCmd.Parameters.AddWithValue("$activityId", record.Activity.ActivityId.ToString());
        insertCmd.Parameters.AddWithValue(
            "$eventId",
            record.EventId.HasValue ? record.EventId.Value.ToString() : DBNull.Value);
        insertCmd.Parameters.AddWithValue(
            "$occurredAt",
            record.OccurredAt.ToString("O", CultureInfo.InvariantCulture));
        insertCmd.ExecuteNonQuery();
    }

    /// <inheritdoc />
    public ParticipationRecord GetById(Guid id)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT pr.Id, pr.OccurredAt, pr.EventId,
                   s.StudentId, s.Name, s.Email, s.Points,
                   a.ActivityId, a.Name, a.Description, a.PointValue,
                   a.StartTime, a.EndTime, a.LocationInVenue
            FROM ParticipationRecords pr
            JOIN Students s ON pr.StudentId = s.StudentId
            JOIN Activities a ON pr.ActivityId = a.ActivityId
            WHERE pr.Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        RecordRow? row = null;
        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                row = ReadRecordRow(reader);
            }
        }

        if (!row.HasValue)
        {
            throw new KeyNotFoundException($"Participation record {id} was not found.");
        }

        return BuildRecord(connection, row.Value);
    }

    /// <inheritdoc />
    public IReadOnlyList<ParticipationRecord> GetAll()
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT pr.Id, pr.OccurredAt, pr.EventId,
                   s.StudentId, s.Name, s.Email, s.Points,
                   a.ActivityId, a.Name, a.Description, a.PointValue,
                   a.StartTime, a.EndTime, a.LocationInVenue
            FROM ParticipationRecords pr
            JOIN Students s ON pr.StudentId = s.StudentId
            JOIN Activities a ON pr.ActivityId = a.ActivityId
            ORDER BY pr.OccurredAt;";

        var rows = new List<RecordRow>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                rows.Add(ReadRecordRow(reader));
            }
        }

        var records = new List<ParticipationRecord>(rows.Count);
        foreach (RecordRow row in rows)
        {
            records.Add(BuildRecord(connection, row));
        }

        return records.AsReadOnly();
    }

    /// <inheritdoc />
    public IReadOnlyList<ParticipationRecord> GetAllStudentRecords(int studentId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT pr.Id, pr.OccurredAt, pr.EventId,
                   s.StudentId, s.Name, s.Email, s.Points,
                   a.ActivityId, a.Name, a.Description, a.PointValue,
                   a.StartTime, a.EndTime, a.LocationInVenue
            FROM ParticipationRecords pr
            JOIN Students s ON pr.StudentId = s.StudentId
            JOIN Activities a ON pr.ActivityId = a.ActivityId
            WHERE pr.StudentId = $studentId
            ORDER BY pr.OccurredAt;";
        command.Parameters.AddWithValue("$studentId", studentId);

        var rows = new List<RecordRow>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                rows.Add(ReadRecordRow(reader));
            }
        }

        if (rows.Count == 0)
        {
            throw new KeyNotFoundException($"No records with student id {studentId} found.");
        }

        var records = new List<ParticipationRecord>(rows.Count);
        foreach (RecordRow row in rows)
        {
            records.Add(BuildRecord(connection, row));
        }

        return records.AsReadOnly();
    }

    /// <inheritdoc />
    public int GetTotalPointsForStudent(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("A student identifier is required.", nameof(studentId));
        }

        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT COALESCE(SUM(a.PointValue), 0)
            FROM ParticipationRecords pr
            JOIN Activities a ON pr.ActivityId = a.ActivityId
            WHERE pr.StudentId = $studentId;";
        command.Parameters.AddWithValue("$studentId", studentId);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <inheritdoc />
    public void Delete(Guid id)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM ParticipationRecords WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Participation record {id} was not found.");
        }
    }

    /// <summary>
    /// Returns the total number of activity participation records for a student.
    /// </summary>
    public int GetTotalActivitiesCompletedForStudent(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException(
                "A student identifier must be positive.",
                nameof(studentId));
        }

        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT COUNT(*)
            FROM ParticipationRecords
            WHERE StudentId = $studentId;";
        command.Parameters.AddWithValue("$studentId", studentId);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>
    /// Returns the total number of distinct events a student participated in.
    /// </summary>
    public int GetTotalEventsParticipatedForStudent(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException(
                "A student identifier must be positive.",
                nameof(studentId));
        }

        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT COUNT(DISTINCT EventId)
            FROM ParticipationRecords
            WHERE StudentId = $studentId AND EventId IS NOT NULL;";
        command.Parameters.AddWithValue("$studentId", studentId);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <inheritdoc />
    public void DisplayDashboard(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException(
                "A student identifier must be positive.",
                nameof(studentId));
        }

        Console.WriteLine(" Student Dashboard:");

        Console.WriteLine(
            " Total points accumulated: " +
            GetTotalPointsForStudent(studentId));

        Console.WriteLine(
            " Total activities completed: " +
            GetTotalActivitiesCompletedForStudent(studentId));

        Console.WriteLine(
            " Total events participated in: " +
            GetTotalEventsParticipatedForStudent(studentId));

        Console.WriteLine(" Activity History: ");

        try
        {
            foreach (ParticipationRecord record in GetAllStudentRecords(studentId))
            {
                Console.WriteLine(record.ToString());
            }
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine("Student has no activity history.");
        }
    }

    private ParticipationRecord BuildRecord(SqliteConnection connection, RecordRow row)
    {
        var student = new Student(row.StudentId, row.StudentName, row.StudentEmail);
        if (row.StudentPoints > 0)
        {
            student.AddPoints(row.StudentPoints);
        }
        else if (row.StudentPoints < 0)
        {
            student.DecreasePoints(-row.StudentPoints);
        }

        IReadOnlyList<IParticipationRule> rules = LoadRulesForActivity(connection, row.ActivityId);
        var activity = new Activity(
            row.ActivityId,
            row.ActivityName,
            row.ActivityDescription,
            row.PointValue,
            row.StartTime,
            row.EndTime,
            row.LocationInVenue,
            rules);

        return new ParticipationRecord(
            row.Id,
            student,
            activity,
            row.OccurredAt,
            row.EventId);
    }

    private IReadOnlyList<IParticipationRule> LoadRulesForActivity(SqliteConnection connection, Guid activityId)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT RuleName
            FROM ActivityRules
            WHERE ActivityId = $activityId;";
        command.Parameters.AddWithValue("$activityId", activityId.ToString());

        using var reader = command.ExecuteReader();
        var rules = new List<IParticipationRule>();
        while (reader.Read())
        {
            string ruleName = reader.GetString(0);
            rules.Add(ruleName switch
            {
                "ActivityExpirationRule" => new ActivityExpirationRule(),
                "NoDuplicateActivityRule" => new NoDuplicateActivityRule(this),
                _ => throw new InvalidOperationException($"Unknown participation rule '{ruleName}'.")
            });
        }

        return rules.AsReadOnly();
    }

    private static RecordRow ReadRecordRow(SqliteDataReader reader)
    {
        return new RecordRow(
            Guid.Parse(reader.GetString(0)),
            DateTime.Parse(reader.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            reader.IsDBNull(2) ? null : Guid.Parse(reader.GetString(2)),
            reader.GetInt32(3),
            reader.GetString(4),
            reader.GetString(5),
            reader.GetInt32(6),
            Guid.Parse(reader.GetString(7)),
            reader.GetString(8),
            reader.GetString(9),
            reader.GetInt32(10),
            reader.IsDBNull(11)
                ? null
                : DateTime.Parse(reader.GetString(11), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            reader.IsDBNull(12)
                ? null
                : DateTime.Parse(reader.GetString(12), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            reader.IsDBNull(13) ? null : reader.GetString(13));
    }

    private readonly record struct RecordRow(
        Guid Id,
        DateTime OccurredAt,
        Guid? EventId,
        int StudentId,
        string StudentName,
        string StudentEmail,
        int StudentPoints,
        Guid ActivityId,
        string ActivityName,
        string ActivityDescription,
        int PointValue,
        DateTime? StartTime,
        DateTime? EndTime,
        string? LocationInVenue);
}
