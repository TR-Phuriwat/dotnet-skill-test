using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_skill_test.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;
    public UserController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet(Name = "getlist")]
    public async Task<IActionResult> GetUserList()
    {
        var model = _context.Users.AsNoTracking().ToList();
        return Ok(model);
    }

    [HttpPost(Name = "save")]
    public async Task<IActionResult> SaveUser([FromBody] UserModel user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();

        return Ok();
    }


}
