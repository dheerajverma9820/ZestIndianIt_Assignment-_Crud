using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Test_Assignment.Data;
using Test_Assignment.Helpers;
using Test_Assignment.Model.RequestModel;
using Test_Assignment.Model.ResponseModel;

namespace Test_Assignment.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtToken _jwtToken;
    private readonly ApplicationDbContext _context;

    public AuthController(JwtToken jwtToken, ApplicationDbContext context)
    {
        _jwtToken = jwtToken;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == request.Email && x.Password == request.Password);

        if (user is null)
        {
            return Unauthorized(new ApiResponse { Success = false, Message = "Invalid username or password." });
        }

        var token = _jwtToken.GenerateToken(user.Email);
        return Ok(new ApiResponse
        {
            Success = true,
            Message = "Login successful.",
            Data = new { token }
        });
    }
}
