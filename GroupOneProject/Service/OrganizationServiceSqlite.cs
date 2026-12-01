using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Persistence;
using Microsoft.Data.Sqlite;

namespace GroupOneProject.Service;

/// <summary>
/// Provides SQLite-backed CRUD operations for organizations.
/// </summary>
public class OrganizationServiceSqlite : IOrganizationService
{
    public void AddOrganization(Organization organization)
    {
        if (organization == null)
        {
            throw new ArgumentNullException(nameof(organization));
        }

        using var connection = DbInitializer.OpenConnection();

        using (var idCheck = connection.CreateCommand())
        {
            idCheck.CommandText = "SELECT EXISTS(SELECT 1 FROM Organizations WHERE OrganizationId = $id);";
            idCheck.Parameters.AddWithValue("$id", organization.OrganizationId.ToString());
            if (Convert.ToInt64(idCheck.ExecuteScalar()) != 0)
            {
                throw new ArgumentException("An organization with this ID already exists.");
            }
        }

        using var insert = connection.CreateCommand();
        insert.CommandText = @"
            INSERT INTO Organizations (OrganizationId, Name, Email)
            VALUES ($id, $name, $email);";
        insert.Parameters.AddWithValue("$id", organization.OrganizationId.ToString());
        insert.Parameters.AddWithValue("$name", organization.Name);
        insert.Parameters.AddWithValue("$email", organization.Email);
        insert.ExecuteNonQuery();
    }

    public IReadOnlyList<Organization> GetAllOrganizations()
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT OrganizationId, Name, Email
            FROM Organizations
            ORDER BY Name, OrganizationId;";

        using var reader = command.ExecuteReader();
        var organizations = new List<Organization>();
        while (reader.Read())
        {
            organizations.Add(MapOrganization(reader));
        }

        return organizations.AsReadOnly();
    }

    public Organization FindOrganization(Guid organizationId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT OrganizationId, Name, Email
            FROM Organizations
            WHERE OrganizationId = $id;";
        command.Parameters.AddWithValue("$id", organizationId.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new KeyNotFoundException("Organization was not found.");
        }

        return MapOrganization(reader);
    }

    public void RemoveOrganization(Guid organizationId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Organizations WHERE OrganizationId = $id;";
        command.Parameters.AddWithValue("$id", organizationId.ToString());

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Organization was not found.");
        }
    }

    private static Organization MapOrganization(SqliteDataReader reader)
    {
        return new Organization(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            reader.GetString(2));
    }
}
