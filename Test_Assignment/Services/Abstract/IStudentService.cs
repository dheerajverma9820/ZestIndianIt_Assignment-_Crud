using Test_Assignment.Model.RequestModel;
using Test_Assignment.Model.ResponseModel;

namespace Test_Assignment.Services.Abstract;

public interface IStudentService
{
    Task<StudentResponse?> GetByIdAsync(int id);
    Task<IEnumerable<StudentResponse>> GetAllAsync();
    Task<StudentResponse> AddAsync(StudentRequestModel request);
    Task<StudentResponse?> UpdateAsync(int id, UpdateStudentRequest request);
    Task<bool> DeleteAsync(int id);
}
