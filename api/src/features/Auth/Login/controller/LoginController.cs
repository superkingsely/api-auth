

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public LoginController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto loginDto)
    {
        var user = dbContext.Users.FirstOrDefault(u => u.Email == loginDto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password ?? "", user.HashPassword))
        {
            return Unauthorized(new { Message = "Invalid email or password" });
        }

        var response = new
        {
            Message = "Login successful",
            Token = "non for now",
            UserId = user.Id,
            Username = user.Username
        };

        return Ok(response);
    }
}   