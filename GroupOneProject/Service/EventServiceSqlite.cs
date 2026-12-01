using System.Globalization;
using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Persistence;
using GroupOneProject.Service.ParticipationRules;
using Microsoft.Data.Sqlite;

namespace GroupOneProject.Service;

/// <summary>
/// Provides SQLite-backed CRUD operations for events and their activities.
/// </summary>
public class EventServiceSqlite : IActivityManager, IEventManager
{
        // _participationService is only necessary for rules right now, so ignoring it
    // private readonly IParticipationService _participationService;
    //
    // public EventServiceSqlite(IParticipationService participationService)
    // {
    //     ArgumentNullException.ThrowIfNull(participationService);
    //     _participationService = participationService;
    // }

    /// <inheritdoc />
    public void AddEvent(Event ev)
    {
        if (ev == null)
        {
            throw new ArgumentNullException(nameof(ev));
        }

        using var connection = DbInitializer.OpenConnection();

        if (EventExists(connection, ev.EventId))
        {
            throw new ArgumentException("An event with this ID already exists.");
        }

        using var transaction = connection.BeginTransaction();

        using (var eventCmd = connection.CreateCommand())
        {
            eventCmd.Transaction = transaction;
            eventCmd.CommandText = @"
                INSERT INTO Events (EventId, EventName)
                VALUES ($eventId, $eventName);";
            eventCmd.Parameters.AddWithValue("$eventId", ev.EventId.ToString());
            eventCmd.Parameters.AddWithValue("$eventName", ev.EventName);
            eventCmd.ExecuteNonQuery();
        }

        foreach (Guid organizationId in ev.OrganizationIds)
        {
            using var orgCmd = connection.CreateCommand();
            orgCmd.Transaction = transaction;
            orgCmd.CommandText = @"
                INSERT INTO EventOrganizations (EventId, OrganizationId)
                VALUES ($eventId, $organizationId);";
            orgCmd.Parameters.AddWithValue("$eventId", ev.EventId.ToString());
            orgCmd.Parameters.AddWithValue("$organizationId", organizationId.ToString());
            orgCmd.ExecuteNonQuery();
        }

        foreach (Activity activity in ev.GetAllActivities())
        {
            InsertActivity(connection, transaction, ev.EventId, activity);
        }

        transaction.Commit();
    }

    /// <inheritdoc />
    public Event GetEvent(Guid eventId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT EventId, EventName
            FROM Events
            WHERE EventId = $eventId;";
        command.Parameters.AddWithValue("$eventId", eventId.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new KeyNotFoundException("Event not found");
        }

        string eventName = reader.GetString(1);
        reader.Close();

        return HydrateEvent(connection, eventId, eventName);
    }

    /// <inheritdoc />
    public IReadOnlyList<Event> GetAllEvents()
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT EventId, EventName
            FROM Events
            ORDER BY EventName, EventId;";

        var rows = new List<(Guid EventId, string EventName)>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                rows.Add((Guid.Parse(reader.GetString(0)), reader.GetString(1)));
            }
        }

        var events = new List<Event>(rows.Count);
        foreach (var row in rows)
        {
            events.Add(HydrateEvent(connection, row.EventId, row.EventName));
        }

        return events.AsReadOnly();
    }

    /// <inheritdoc />
    public void RemoveEvent(Guid eventId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Events WHERE EventId = $eventId;";
        command.Parameters.AddWithValue("$eventId", eventId.ToString());

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Event not found.");
        }
    }

    /// <inheritdoc />
    public void AddActivity(Guid eventId, Activity activity)
    {
        if (activity == null)
        {
            throw new ArgumentNullException(nameof(activity));
        }

        using var connection = DbInitializer.OpenConnection();

        if (!EventExists(connection, eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }

        using (var checkCmd = connection.CreateCommand())
        {
            checkCmd.CommandText = "SELECT EXISTS(SELECT 1 FROM Activities WHERE ActivityId = $activityId);";
            checkCmd.Parameters.AddWithValue("$activityId", activity.ActivityId.ToString());
            if (Convert.ToInt64(checkCmd.ExecuteScalar()) != 0)
            {
                throw new ArgumentException("An activity with this ID already exists.");
            }
        }

        using var transaction = connection.BeginTransaction();
        InsertActivity(connection, transaction, eventId, activity);
        transaction.Commit();
    }

    /// <inheritdoc />
    public Activity GetActivity(Guid eventId, Guid activityId)
    {
        using var connection = DbInitializer.OpenConnection();

        if (!EventExists(connection, eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT ActivityId, Name, Description, PointValue, StartTime, EndTime, LocationInVenue
            FROM Activities
            WHERE EventId = $eventId AND ActivityId = $activityId;";
        command.Parameters.AddWithValue("$eventId", eventId.ToString());
        command.Parameters.AddWithValue("$activityId", activityId.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new KeyNotFoundException($"Activity {activityId} was not found.");
        }

        var row = ReadActivityRow(reader);
        reader.Close();

        return BuildActivity(connection, row);
    }

    /// <inheritdoc />
    public IReadOnlyList<Activity> GetAllActivities(Guid eventId)
    {
        using var connection = DbInitializer.OpenConnection();

        if (!EventExists(connection, eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }

        return LoadActivitiesForEvent(connection, eventId).AsReadOnly();
    }

    /// <inheritdoc />
    public void RemoveActivity(Guid eventId, Guid activityId)
    {
        using var connection = DbInitializer.OpenConnection();

        if (!EventExists(connection, eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }

        using var command = connection.CreateCommand();
        command.CommandText = @"
            DELETE FROM Activities
            WHERE EventId = $eventId AND ActivityId = $activityId;";
        command.Parameters.AddWithValue("$eventId", eventId.ToString());
        command.Parameters.AddWithValue("$activityId", activityId.ToString());

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Activity {activityId} was not found.");
        }
    }

    private Event HydrateEvent(SqliteConnection connection, Guid eventId, string eventName)
    {
        List<Guid> organizationIds = LoadOrganizationIds(connection, eventId);
        var ev = new Event(eventId, eventName, organizationIds);

        // Remove the temporary "Attend" activity created by Event's constructor before restoring saved activities.
        foreach (Activity generatedActivity in ev.GetAllActivities().ToList())
        {
            ev.RemoveActivity(generatedActivity.ActivityId);
        }

        foreach (Activity activity in LoadActivitiesForEvent(connection, eventId))
        {
            ev.AddActivity(activity);
        }

        return ev;
    }

    private static List<Guid> LoadOrganizationIds(SqliteConnection connection, Guid eventId)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT OrganizationId
            FROM EventOrganizations
            WHERE EventId = $eventId;";
        command.Parameters.AddWithValue("$eventId", eventId.ToString());

        using var reader = command.ExecuteReader();
        var ids = new List<Guid>();
        while (reader.Read())
        {
            ids.Add(Guid.Parse(reader.GetString(0)));
        }

        return ids;
    }

    private List<Activity> LoadActivitiesForEvent(SqliteConnection connection, Guid eventId)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT ActivityId, Name, Description, PointValue, StartTime, EndTime, LocationInVenue
            FROM Activities
            WHERE EventId = $eventId
            ORDER BY Name, ActivityId;";
        command.Parameters.AddWithValue("$eventId", eventId.ToString());

        var rows = new List<ActivityRow>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                rows.Add(ReadActivityRow(reader));
            }
        }

        var activities = new List<Activity>(rows.Count);
        foreach (ActivityRow row in rows)
        {
            activities.Add(BuildActivity(connection, row));
        }

        return activities;
    }

    private Activity BuildActivity(SqliteConnection connection, ActivityRow row)
    {
        // ignoring rules for now because instead of being coordinated through participation record they go
        // through activity, which would require this Service to take an IParticipationService, which goes
        // against the UML
        // IReadOnlyList<IParticipationRule> rules = LoadRulesForActivity(connection, row.ActivityId);
        return new Activity(
            row.ActivityId,
            row.Name,
            row.Description,
            row.PointValue,
            row.StartTime,
            row.EndTime,
            row.LocationInVenue);
    }

    // private IReadOnlyList<IParticipationRule> LoadRulesForActivity(SqliteConnection connection, Guid activityId)
    // {
    //     using var command = connection.CreateCommand();
    //     command.CommandText = @"
    //         SELECT RuleName
    //         FROM ActivityRules
    //         WHERE ActivityId = $activityId;";
    //     command.Parameters.AddWithValue("$activityId", activityId.ToString());
    //
    //     using var reader = command.ExecuteReader();
    //     var rules = new List<IParticipationRule>();
    //     while (reader.Read())
    //     {
    //         rules.Add(CreateRule(reader.GetString(0)));
    //     }
    //
    //     return rules.AsReadOnly();
    // }

    // private IParticipationRule CreateRule(string ruleName)
    // {
    //     return ruleName switch
    //     {
    //         "ActivityExpirationRule" => new ActivityExpirationRule(),
    //         "NoDuplicateActivityRule" => new NoDuplicateActivityRule(_participationService),
    //         _ => throw new InvalidOperationException($"Unknown participation rule '{ruleName}'.")
    //     };
    // }

    private static void InsertActivity(
        SqliteConnection connection,
        SqliteTransaction transaction,
        Guid eventId,
        Activity activity)
    {
        using (var cmd = connection.CreateCommand())
        {
            cmd.Transaction = transaction;
            cmd.CommandText = @"
                INSERT INTO Activities (
                    ActivityId, EventId, Name, Description, PointValue,
                    StartTime, EndTime, LocationInVenue)
                VALUES (
                    $activityId, $eventId, $name, $description, $pointValue,
                    $startTime, $endTime, $locationInVenue);";
            cmd.Parameters.AddWithValue("$activityId", activity.ActivityId.ToString());
            cmd.Parameters.AddWithValue("$eventId", eventId.ToString());
            cmd.Parameters.AddWithValue("$name", activity.Name);
            cmd.Parameters.AddWithValue("$description", activity.Description);
            cmd.Parameters.AddWithValue("$pointValue", activity.PointValue);
            cmd.Parameters.AddWithValue(
                "$startTime",
                activity.StartTime.HasValue
                    ? activity.StartTime.Value.ToString("O", CultureInfo.InvariantCulture)
                    : DBNull.Value);
            cmd.Parameters.AddWithValue(
                "$endTime",
                activity.EndTime.HasValue
                    ? activity.EndTime.Value.ToString("O", CultureInfo.InvariantCulture)
                    : DBNull.Value);
            cmd.Parameters.AddWithValue(
                "$locationInVenue",
                (object?)activity.LocationInVenue ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        foreach (IParticipationRule rule in activity.Rules)
        {
            using var ruleCmd = connection.CreateCommand();
            ruleCmd.Transaction = transaction;
            ruleCmd.CommandText = @"
                INSERT INTO ActivityRules (ActivityId, RuleName)
                VALUES ($activityId, $ruleName);";
            ruleCmd.Parameters.AddWithValue("$activityId", activity.ActivityId.ToString());
            ruleCmd.Parameters.AddWithValue("$ruleName", rule.Name);
            ruleCmd.ExecuteNonQuery();
        }
    }

    private static bool EventExists(SqliteConnection connection, Guid eventId)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Events WHERE EventId = $eventId);";
        command.Parameters.AddWithValue("$eventId", eventId.ToString());
        return Convert.ToInt64(command.ExecuteScalar()) != 0;
    }

    private static ActivityRow ReadActivityRow(SqliteDataReader reader)
    {
        return new ActivityRow(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetInt32(3),
            reader.IsDBNull(4)
                ? null
                : DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            reader.IsDBNull(5)
                ? null
                : DateTime.Parse(reader.GetString(5), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            reader.IsDBNull(6) ? null : reader.GetString(6));
    }

    private readonly record struct ActivityRow(
        Guid ActivityId,
        string Name,
        string Description,
        int PointValue,
        DateTime? StartTime,
        DateTime? EndTime,
        string? LocationInVenue);
}
