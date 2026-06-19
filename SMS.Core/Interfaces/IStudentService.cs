using SMS.Core.Models;
namespace SMS.Core.Interfaces;

public interface IStudentService
{
    void AddStudent(Student student);
    List<Student> GetAllStudents();
    void UpdateStudent(Student student);
    void DeleteStudent(int id);
    List<Student> GetStudentsByGrade(string grade);
    List<Student> SortStudentsByName();
    void CountStudentsByGrade();
    Task AddStudentWithApiAsync(Student student);
    Task FetchExternalDataForAllStudentsAsync();    
    
}