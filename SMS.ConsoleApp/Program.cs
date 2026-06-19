using SMS.Core.Interfaces;
using SMS.Core.Models;
using SMS.Core.Services;
using SMS.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using SMS.Infrastructure.Services;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();
string baseUrl =
    configuration["ApiSettings:BaseUrl"] ?? "";

Console.WriteLine(baseUrl);
var logger = new Logger();

HttpClient httpClient = new HttpClient();
IExternalApiService apiService = new ExternalApiService(httpClient);
IStudentRepository repository = new JsonStudentRepository();
IStudentService studentService = new StudentService(repository, apiService);

while (true)
{
    Console.WriteLine("\n===== STUDENT MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Update Student");
    Console.WriteLine("4. Delete Student");
    Console.WriteLine("5. Exit");
    Console.WriteLine("6. Students by Grade");
    Console.WriteLine("7. Sort Students by Name");
    Console.WriteLine("8. Count Students by Grade");
    Console.WriteLine("9. Fetch External Data for Students");
    Console.Write("Enter choice: ");

    string choice = Console.ReadLine() ?? "";

    try
    {
        switch (choice)
        {
            case "1":
                await AddStudent(studentService, logger);
                break;

            case "2":
                ViewStudents(studentService);
                break;

            case "3":
                UpdateStudent(studentService);
                break;

            case "4":
                DeleteStudent(studentService, logger);
                break;

            case "5":
                return;

            case "6":
                StudentsByGrade(studentService);
                break;

            case "7":
                SortStudents(studentService);
                break;

            case "8":
                CountByGrade(studentService);
                break;

            case "9":
                await studentService.FetchExternalDataForAllStudentsAsync();
                logger.Log("External data fetched for all students");
                break;

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nUnexpected Error: {ex.Message}");
    }

    }
static async Task AddStudent(IStudentService service, Logger logger)
{
    Console.Write("Enter ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Please enter a valid number.");
        return;
    }

    Console.Write("Enter Name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Enter Grade (A/B/C/D/F): ");
    string grade = Console.ReadLine() ?? "";

    var student = new Student
    {
        Id = id,
        Name = name,
        Grade = grade
    };

    await service.AddStudentWithApiAsync(student);

    logger.Log($"Student added. Id={student.Id}");

    Console.WriteLine("Student added successfully!");
}
static void ViewStudents(IStudentService service)
{
    var students = service.GetAllStudents();

    Console.WriteLine("\n--- STUDENT LIST ---");

    foreach (var s in students)
    {
        Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Grade: {s.Grade}, External Data: {s.ExternalData}");
    }
}
static void UpdateStudent(IStudentService service)
{
    try
    {
        Console.Write("Enter ID to update: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Please enter a valid ID.");
            return;
        }

        Console.Write("Enter New Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter New Grade: ");
        string grade = Console.ReadLine() ?? "";

        var student = new Student
        {
            Id = id,
            Name = name,
            Grade = grade
        };

        service.UpdateStudent(student);

        Console.WriteLine("Student updated successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error updating student: {ex.Message}");
    }
}
static void DeleteStudent(IStudentService service, Logger logger)
{
    try
    {
        Console.Write("Enter ID to delete: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Please enter a valid ID.");
            return;
        }

        service.DeleteStudent(id);

        logger.Log($"Student deleted. Id={id}");

        Console.WriteLine("Student deleted successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error deleting student: {ex.Message}");
    }
}   
static void StudentsByGrade(IStudentService service)
{
    Console.Write("Enter Grade (A/B/C/D/F): ");
    string grade = Console.ReadLine() ?? "";

    var students = service.GetStudentsByGrade(grade);

    Console.WriteLine($"\nStudents with Grade {grade}:");

    foreach (var s in students)
    {
        Console.WriteLine($"{s.Id} - {s.Name}");
    }
}
static void SortStudents(IStudentService service)
{
    var students = service.SortStudentsByName();

    Console.WriteLine("\nSorted Students:");

    foreach (var s in students)
    {
        Console.WriteLine($"{s.Name}");
    }
}
static void CountByGrade(IStudentService service)
{
    service.CountStudentsByGrade();
}
