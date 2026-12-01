

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserControllers : ControllerBase
{
    private readonly AppDbContext dbContext;

    public UserControllers(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    [HttpGet("get-users")]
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