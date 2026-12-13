using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Models;
using LibrarySystem.Services;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;

    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    [HttpGet]
    public IActionResult GetUsers()
    {
        var users = _usersService.GetAllUsers();
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetUserById(int id)
    {
        var user = _usersService
            .GetAllUsers()
            .FirstOrDefault(existingUser => existingUser.Id == id);

        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public IActionResult AddUser([FromBody] LibraryUser? newUser)
    {
        if (newUser is null)
        {
            return BadRequest("נתוני הקורא חסרים או שגויים.");
        }

        var createdUser = _usersService.AddUser(newUser);

        return CreatedAtAction(
            nameof(GetUserById),
            new { id = createdUser.Id },
            createdUser);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateUser(int id, [FromBody] LibraryUser? updatedUser)
    {
        if (updatedUser is null)
        {
            return BadRequest("נתוני הקורא חסרים או שגויים.");
        }

        var user = _usersService.UpdateUser(id, updatedUser);

        return user is null ? NotFound() : Ok(user);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        var deleted = _usersService.DeleteUser(id);

        return deleted ? NoContent() : NotFound();
    }
}