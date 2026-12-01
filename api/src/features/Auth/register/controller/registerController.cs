

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RegisterController : ControllerBase
{
    public RegisterController()
    {
    }

    [HttpPost("register-user")]
    public IActionResult Register([FromBody] CreateUserDto createUserDto)
    {
        return Ok();
    }
}