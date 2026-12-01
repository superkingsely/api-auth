

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RegisterController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public RegisterController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpPost("register-user")]
    public IActionResult Register([FromBody] CreateUserDto createUserDto)
    {
        var user = createUserDto.ToUser();
        user.HashPassword = BCrypt.Net.BCrypt.HashPassword(user.Password ?? "");
        

        dbContext.Users.Add(user);
        dbContext.SaveChanges();

        var response = new
        {
            Message = "User registered successfully",
            UserId = user.Id,
            Username = user.Username
        };

        return Ok(response);
    }
}