

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public UserController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    [HttpGet("get-users")]
    [Authorize]
    public IActionResult GetUsers()
    {
        var users = dbContext.Users.ToList();

        var userDtos = users.Select(u => u.ToUserDto()).ToList();
        var response = new
        {
            Message = "Users retrieved successfully",
            Count = userDtos.Count,
            Users = userDtos
        };

        return Ok(response);
    }
}