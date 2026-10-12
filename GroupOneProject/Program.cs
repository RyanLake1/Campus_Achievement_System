using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service;

namespace GroupOneProject;

public class Program
{
    // Look in UseCaseDemonstration and UseCase for the program to run.
    
    // public static void Main()
    // {
    //     IStudentService studentService = new StudentService();
    //
    //     Student student1 = new Student(
    //         1001,
    //         "Eric Tang",
    //         "eric.tang@uncc.edu");
    //
    //     Student student2 = new Student(
    //         1002,
    //         "Ryan Lake",
    //         "ryan.lake@uncc.edu");
    //
    //     Console.WriteLine("=== CREATE ===");
    //
    //     studentService.AddStudent(student1);
    //     studentService.AddStudent(student2);
    //
    //     Console.WriteLine("Two students were added.");
    //     Console.WriteLine();
    //
    //     Console.WriteLine("=== READ ONE ===");
    //
    //     Student foundStudent = studentService.FindStudent(1001);
    //
    //     Console.WriteLine(
    //         $"ID: {foundStudent.StudentId}");
    //     Console.WriteLine(
    //         $"Name: {foundStudent.Name}");
    //     Console.WriteLine(
    //         $"Email: {foundStudent.Email}");
    //     Console.WriteLine(
    //         $"Points: {foundStudent.Points}");
    //     Console.WriteLine();
    //
    //     Console.WriteLine("=== READ ALL ===");
    //
    //     foreach (Student student in studentService.GetAllStudents())
    //     {
    //         Console.WriteLine(
    //             $"{student.StudentId} - " +
    //             $"{student.Name} - " +
    //             $"Points: {student.Points}");
    //     }
    //
    //     Console.WriteLine();
    //
    //     Console.WriteLine("=== UPDATE ===");
    //
    //     studentService.UpdateStudentPoints(1001, 25);
    //
    //     Student updatedStudent = studentService.FindStudent(1001);
    //
    //     Console.WriteLine(
    //         $"{updatedStudent.Name} now has " +
    //         $"{updatedStudent.Points} points.");
    //     Console.WriteLine();
    //
    //     Console.WriteLine("=== DELETE ===");
    //
    //     studentService.RemoveStudent(1002);
    //
    //     Console.WriteLine("Student 1002 was removed.");
    //     Console.WriteLine("Remaining students:");
    //
    //     foreach (Student student in studentService.GetAllStudents())
    //     {
    //         Console.WriteLine(
    //             $"{student.StudentId} - " +
    //             $"{student.Name} - " +
    //             $"Points: {student.Points}");
    //     }
    //
    //     Console.WriteLine();
    //
    //     Console.WriteLine("=== REJECTED DOMAIN OPERATION ===");
    //
    //     try
    //     {
    //         student1.AddPoints(-10);
    //     }
    //     catch (ArgumentOutOfRangeException exception)
    //     {
    //         Console.WriteLine($"Rejected: {exception.Message}");
    //         Console.WriteLine(
    //             $"Student 1001 still has {student1.Points} points.");
    //     }
    //
    //     Console.WriteLine();
    //
    //     Console.WriteLine("=== REJECTED SERVICE OPERATION ===");
    //
    //     try
    //     {
    //         studentService.AddStudent(student1);
    //     }
    //     catch (ArgumentException exception)
    //     {
    //         Console.WriteLine($"Rejected: {exception.Message}");
    //     }
    //     
    //     Console.WriteLine("\n=== ORGANIZATION SERVICE TESTING ===");
    //     
    //     //Quick organization service test
    //     Organization org1 = new Organization(Guid.NewGuid(), "Debate Club", "debateclub@email.com");
    //     Organization org2 = new Organization(Guid.NewGuid(), "UNC Football", "football@email.com");
    //
    //     //create/add
    //     IOrganizationService orgService = new OrganizationService();
    //     orgService.AddOrganization(org1);
    //     orgService.AddOrganization(org2);
    //
    //     //get all
    //     foreach (Organization org in orgService.GetAllOrganizations())
    //     {
    //         Console.WriteLine("Org: " + org.Name + " " + org.Email + " " + org.OrganizationId);
    //     }
    //     
    //     //get 1
    //     Console.WriteLine("Finding org 1: " + orgService.FindOrganization(org1.OrganizationId).Name);
    //     
    //     //remove
    //     orgService.RemoveOrganization(org2.OrganizationId);
    //     Console.WriteLine("all orgs after removal: ");
    //     foreach (Organization org in orgService.GetAllOrganizations())
    //     {
    //         Console.WriteLine("Org: " + org.Name + " " + org.Email + " " + org.OrganizationId);
    //     }
        
    // }
}