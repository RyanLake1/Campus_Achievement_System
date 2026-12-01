using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Persistence;
using Microsoft.Data.Sqlite;

namespace GroupOneProject.Service;

/// <summary>
/// Provides SQLite-backed CRUD operations for organization members.
/// </summary>
public class OrgMemberServiceSqlite : IOrgMemberService
{
    private const string PlaceholderPassword = "ignored for now";

    public void AddOrgMember(OrgMember orgMember)
    {
        if (orgMember == null)
        {
            throw new ArgumentNullException(nameof(orgMember));
        }

        using var connection = DbInitializer.OpenConnection();

        using (var idCheck = connection.CreateCommand())
        {
            idCheck.CommandText = "SELECT EXISTS(SELECT 1 FROM OrgMembers WHERE OrgMemberId = $id);";
            idCheck.Parameters.AddWithValue("$id", orgMember.OrgMemberId.ToString());
            if (Convert.ToInt64(idCheck.ExecuteScalar()) != 0)
            {
                throw new ArgumentException("An organization member with this ID already exists.");
            }
        }

        string trimmedEmail = orgMember.Email.Trim();
        using (var emailCheck = connection.CreateCommand())
        {
            emailCheck.CommandText = "SELECT EXISTS(SELECT 1 FROM OrgMembers WHERE Email = $email COLLATE NOCASE);";
            emailCheck.Parameters.AddWithValue("$email", trimmedEmail);
            if (Convert.ToInt64(emailCheck.ExecuteScalar()) != 0)
            {
                throw new ArgumentException("An organization member with this email already exists.");
            }
        }

        using var insert = connection.CreateCommand();
        insert.CommandText = @"
            INSERT INTO OrgMembers (OrgMemberId, OrganizationId, Name, Email, Password)
            VALUES ($id, $orgId, $name, $email, $password);";
        insert.Parameters.AddWithValue("$id", orgMember.OrgMemberId.ToString());
        insert.Parameters.AddWithValue("$orgId", orgMember.OrganizationId.ToString());
        insert.Parameters.AddWithValue("$name", orgMember.Name);
        insert.Parameters.AddWithValue("$email", trimmedEmail);
        insert.Parameters.AddWithValue("$password", string.Empty);
        insert.ExecuteNonQuery();
    }

    public IReadOnlyList<OrgMember> GetAllOrgMembers()
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT OrgMemberId, OrganizationId, Name, Email
            FROM OrgMembers
            ORDER BY Name, OrgMemberId;";

        using var reader = command.ExecuteReader();
        var members = new List<OrgMember>();
        while (reader.Read())
        {
            members.Add(MapOrgMember(reader));
        }

        return members.AsReadOnly();
    }

    public OrgMember FindOrgMember(Guid orgMemberId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT OrgMemberId, OrganizationId, Name, Email
            FROM OrgMembers
            WHERE OrgMemberId = $id;";
        command.Parameters.AddWithValue("$id", orgMemberId.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new KeyNotFoundException("Organization member not found.");
        }

        return MapOrgMember(reader);
    }

    public void RemoveOrgMember(Guid orgMemberId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM OrgMembers WHERE OrgMemberId = $id;";
        command.Parameters.AddWithValue("$id", orgMemberId.ToString());

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Organization member not found.");
        }
    }

    private static OrgMember MapOrgMember(SqliteDataReader reader)
    {
        return new OrgMember(
            Guid.Parse(reader.GetString(0)),
            Guid.Parse(reader.GetString(1)),
            reader.GetString(2),
            reader.GetString(3),
            PlaceholderPassword);
    }
}
