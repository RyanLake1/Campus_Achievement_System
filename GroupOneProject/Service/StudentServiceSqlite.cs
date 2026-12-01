using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Persistence;
using Microsoft.Data.Sqlite;

namespace GroupOneProject.Service;

/// <summary>
/// Provides SQLite-backed CRUD operations for students.
/// </summary>
public class StudentServiceSqlite : IStudentService
{
    public void AddStudent(Student student)
    {
        if (student == null)
        {
            throw new ArgumentNullException(nameof(student));
        }

        using var connection = DbInitializer.OpenConnection();

        using (var idCheck = connection.CreateCommand())
        {
            idCheck.CommandText = "SELECT EXISTS(SELECT 1 FROM Students WHERE StudentId = $id);";
            idCheck.Parameters.AddWithValue("$id", student.StudentId);
            if (Convert.ToInt64(idCheck.ExecuteScalar()) != 0)
            {
                throw new ArgumentException("A student with this ID already exists.");
            }
        }

        string trimmedEmail = student.Email.Trim();
        using (var emailCheck = connection.CreateCommand())
        {
            emailCheck.CommandText = "SELECT EXISTS(SELECT 1 FROM Students WHERE Email = $email COLLATE NOCASE);";
            emailCheck.Parameters.AddWithValue("$email", trimmedEmail);
            if (Convert.ToInt64(emailCheck.ExecuteScalar()) != 0)
            {
                throw new ArgumentException("A student with this email already exists.");
            }
        }

        using var insert = connection.CreateCommand();
        insert.CommandText = @"
            INSERT INTO Students (StudentId, Name, Email, Points)
            VALUES ($id, $name, $email, $points);";
        insert.Parameters.AddWithValue("$id", student.StudentId);
        insert.Parameters.AddWithValue("$name", student.Name);
        insert.Parameters.AddWithValue("$email", trimmedEmail);
        insert.Parameters.AddWithValue("$points", student.Points);
        insert.ExecuteNonQuery();
    }

    public IReadOnlyList<Student> GetAllStudents()
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT StudentId, Name, Email, Points
            FROM Students
            ORDER BY StudentId;";

        using var reader = command.ExecuteReader();
        var students = new List<Student>();
        while (reader.Read())
        {
            students.Add(MapStudent(reader));
        }

        return students.AsReadOnly();
    }

    public Student FindStudent(int studentId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT StudentId, Name, Email, Points
            FROM Students
            WHERE StudentId = $id;";
        command.Parameters.AddWithValue("$id", studentId);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new KeyNotFoundException("Student was not found.");
        }

        return MapStudent(reader);
    }

    public void RemoveStudent(int studentId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Students WHERE StudentId = $id;";
        command.Parameters.AddWithValue("$id", studentId);

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Student was not found.");
        }
    }

    public void UpdateStudentPoints(int studentId, int points)
    {
        Student student = FindStudent(studentId);

        if (points >= 0)
        {
            student.AddPoints(points);
        }
        else
        {
            student.DecreasePoints(-points);
        }

        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Students
            SET Points = $points
            WHERE StudentId = $id;";
        command.Parameters.AddWithValue("$points", student.Points);
        command.Parameters.AddWithValue("$id", studentId);
        command.ExecuteNonQuery();
    }

    private static Student MapStudent(SqliteDataReader reader)
    {
        int studentId = reader.GetInt32(0);
        string name = reader.GetString(1);
        string email = reader.GetString(2);
        int points = reader.GetInt32(3);

        var student = new Student(studentId, name, email);

        return student;
    }
}
