using Microsoft.EntityFrameworkCore;
using Test_Assignment.Data;
using Test_Assignment.Model.Entities;
using Test_Assignment.Repositories.Abstract;

namespace Test_Assignment.Repositories.Concrete;

public class StudentRepositories : IStudentRepositories
{
    private readonly ApplicationDbContext _context;

    public StudentRepositories(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _context.Students.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync();
    }

    public async Task<Student> AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<Student?> UpdateAsync(Student student)
    {
        var existing = await _context.Students.FirstOrDefaultAsync(x => x.Id == student.Id);
        if (existing is null)
        {
            return null;
        }

        existing.Name = student.Name;
        existing.Email = student.Email;
        existing.Age = student.Age;
        existing.Course = student.Course;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
        if (student is null)
        {
            return false;
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }
}
