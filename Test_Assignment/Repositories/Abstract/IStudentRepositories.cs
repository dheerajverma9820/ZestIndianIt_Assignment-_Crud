using Test_Assignment.Model.Entities;

namespace Test_Assignment.Repositories.Abstract;

public interface IStudentRepositories
{
    Task<Student?> GetByIdAsync(int id);
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student> AddAsync(Student student);
    Task<Student?> UpdateAsync(Student student);
    Task<bool> DeleteAsync(int id);
}
