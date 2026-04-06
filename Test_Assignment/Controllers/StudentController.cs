using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Test_Assignment.Model.RequestModel;
using Test_Assignment.Model.ResponseModel;
using Test_Assignment.Services.Abstract;

namespace Test_Assignment.Controllers;

[ApiController]

[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _studentService.GetAllAsync();
        return Ok(new ApiResponse { Success = true, Message = "Students fetched successfully.", Data = data });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _studentService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(new ApiResponse { Success = false, Message = "Student not found." });
        }

        return Ok(new ApiResponse { Success = true, Message = "Student fetched successfully.", Data = data });
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] StudentRequestModel request)
    {
        var created = await _studentService.AddAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, new ApiResponse
        {
            Success = true,
            Message = "Student created successfully.",
            Data = created
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentRequest request)
    {
        var updated = await _studentService.UpdateAsync(id, request);
        if (updated is null)
        {
            return NotFound(new ApiResponse { Success = false, Message = "Student not found." });
        }

        return Ok(new ApiResponse { Success = true, Message = "Student updated successfully.", Data = updated });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _studentService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new ApiResponse { Success = false, Message = "Student not found." });
        }

        return Ok(new ApiResponse { Success = true, Message = "Student deleted successfully." });
    }
}
