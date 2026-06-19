using SMS.Core.Exceptions;
using SMS.Core.Interfaces;
using SMS.Core.Models;
using System.Linq;

namespace SMS.Core.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IExternalApiService _apiService;

    public StudentService(IStudentRepository repository, IExternalApiService apiService)
    {
        _repository = repository;
        _apiService = apiService;
    }
    
    public void AddStudent(Student student)
    {
        ValidateStudent(student);

        var existingStudent = _repository.GetById(student.Id);

        if (existingStudent is not null)
        {
            throw new Exception("Student ID already exists.");
        }

        _repository.Add(student);
    }

    public List<Student> GetAllStudents()
    {
        return _repository.GetAll();
    }

    public void UpdateStudent(Student student)
    {
        ValidateStudent(student);

        _repository.Update(student);
    }

    public void DeleteStudent(int id)
    {
        _repository.Delete(id);
    }

    private static void ValidateStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
        {
            throw new Exception("Student name cannot be empty.");
        }

        string[] validGrades = ["A", "B", "C", "D", "F"];

        if (!validGrades.Contains(student.Grade.ToUpper()))
        {
            throw new InvalidGradeException(
                "Grade must be A, B, C, D, or F.");
        }
    }
    public List<Student> GetStudentsByGrade(string grade)
    {
        return _repository.GetAll()
            .Where(s => s.Grade.ToUpper() == grade.ToUpper())
            .ToList();
    }
    public List<Student> SortStudentsByName()
    {
        return _repository.GetAll()
            .OrderBy(s => s.Name)
            .ToList();
    }
    public void GroupStudentsByGrade()
    {
        var result = _repository.GetAll()
            .GroupBy(s => s.Grade);

        foreach (var group in result)
        {
            Console.WriteLine($"\nGrade: {group.Key}");

            foreach (var student in group)
            {
                Console.WriteLine($"  {student.Name}");
            }
        }
    }
    public void CountStudentsByGrade()
    {
        var result = _repository.GetAll()
            .GroupBy(s => s.Grade)
            .Select(g => new { Grade = g.Key, Count = g.Count() });

        foreach (var item in result)
        {
            Console.WriteLine($"Grade: {item.Grade}, Count: {item.Count}");
        }
    }
    public async Task AddStudentWithApiAsync(Student student)
    {

        var quote = await _apiService.GetRandomQuoteAsync();
        student.ExternalData = quote;
        _repository.Add(student);
    }
    public async Task FetchExternalDataForAllStudentsAsync()
{
    try
    {
        var students = _repository.GetAll();

        var tasks = students.Select(async student =>
        {
            student.ExternalData =
                await _apiService.GetRandomQuoteAsync();
        });

        await Task.WhenAll(tasks);

        _repository.Save(students);

        Console.WriteLine("External data updated.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"API Error: {ex.Message}");
    }
}
}