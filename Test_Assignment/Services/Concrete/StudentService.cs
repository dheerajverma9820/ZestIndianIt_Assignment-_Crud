using AutoMapper;
using Test_Assignment.Model.Entities;
using Test_Assignment.Model.RequestModel;
using Test_Assignment.Model.ResponseModel;
using Test_Assignment.Repositories.Abstract;
using Test_Assignment.Services.Abstract;

namespace Test_Assignment.Services.Concrete;

public class StudentService : IStudentService
{
    private readonly IStudentRepositories _studentRepositories;
    private readonly IMapper _mapper;

    public StudentService(IStudentRepositories studentRepositories, IMapper mapper)
    {
        _studentRepositories = studentRepositories;
        _mapper = mapper;
    }

    public async Task<StudentResponse?> GetByIdAsync(int id)
    {
        var student = await _studentRepositories.GetByIdAsync(id);
        return student is null ? null : _mapper.Map<StudentResponse>(student);
    }

    public async Task<IEnumerable<StudentResponse>> GetAllAsync()
    {
        var students = await _studentRepositories.GetAllAsync();
        return _mapper.Map<IEnumerable<StudentResponse>>(students);
    }

    public async Task<StudentResponse> AddAsync(StudentRequestModel request)
    {
        var student = _mapper.Map<Student>(request);
        student.CreatedDate = DateTime.UtcNow;

        var created = await _studentRepositories.AddAsync(student);
        return _mapper.Map<StudentResponse>(created);
    }

    public async Task<StudentResponse?> UpdateAsync(int id, UpdateStudentRequest request)
    {
        var mapped = _mapper.Map<Student>(request);
        mapped.Id = id;

        var updated = await _studentRepositories.UpdateAsync(mapped);
        return updated is null ? null : _mapper.Map<StudentResponse>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _studentRepositories.DeleteAsync(id);
    }
}
