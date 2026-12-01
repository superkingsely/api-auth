

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly AppDbContext dbContext;
    private readonly JwtService jwtService;

    public LoginController(AppDbContext dbContext, JwtService jwtService)
    {
        this.dbContext = dbContext;
        this.jwtService = jwtService;
    }

    [HttpPost]
    public IActionResult Login([FromBody] LoginDto loginDto)
    {
        var user = dbContext.Users.FirstOrDefault(u => u.Email == loginDto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password ?? "", user.HashPassword))
        {
            return Unauthorized(new { Message = "Invalid email or password" });
        }
        var token = jwtService.GenerateToken(user);

        var response = new
        {
            Message = "Login successful",
            Token = token,
            UserId = user.Id,
            Username = user.Username
        };

        return Ok(response);
    }
}   