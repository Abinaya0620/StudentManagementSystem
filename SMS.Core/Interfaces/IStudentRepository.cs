using SMS.Core.Models;
namespace SMS.Core.Interfaces;

public interface IStudentRepository
{
    List<Student> GetAll();
    Student? GetById(int id);
    void Add(Student student);
    void Update(Student student);
    void Delete(int id);
    void Save(List<Student> students);
}