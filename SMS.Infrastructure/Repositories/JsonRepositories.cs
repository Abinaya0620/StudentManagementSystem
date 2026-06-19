using System.Text.Json;
using SMS.Core.Interfaces;
using SMS.Core.Models;
using System.Linq;

namespace SMS.Infrastructure.Repositories;

public class JsonStudentRepository : IStudentRepository
{
    private readonly string _filePath = "students.json";
    private readonly List<Student> _students;

    public JsonStudentRepository()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }
        else
        {
            _students = new List<Student>();
        }
    }
    private void SaveToFile()
    {
        var json = JsonSerializer.Serialize(_students, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }
    
    public void Add(Student student)
    {
        _students.Add(student);
        SaveToFile();
    }

    public void Delete(int id)
    {
        var student = GetById(id);
        if(student!=null)
        {
            _students.Remove(student);
            SaveToFile();
        }
    }

    public List<Student> GetAll()
    {
        return _students;
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }

    public void Update(Student student)
    {
        var existingStudent = GetById(student.Id);
        if(existingStudent!=null)
        {
            existingStudent.Name = student.Name;
            existingStudent.Grade = student.Grade;
            existingStudent.ExternalData = student.ExternalData;
            SaveToFile();
        }
    }
    public void Save(List<Student> students)
    {
        var json = JsonSerializer.Serialize(
            students,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(_filePath, json);
    }
}
