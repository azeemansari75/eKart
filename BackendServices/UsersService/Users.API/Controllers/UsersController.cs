using Microsoft.AspNetCore.Mvc;
using Users.Core.DTOs;
using Users.Core.ServiceContracts;

namespace Users.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;

    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    // GET: api/users/{userId}
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUserByUserID(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            return BadRequest("Invalid User ID");
        }

        UserResponse? response = await _usersService.GetUserById(userId);

        if (response == null)
        {
            return NotFound("User not found");
        }

        return Ok(response);
    }
}
