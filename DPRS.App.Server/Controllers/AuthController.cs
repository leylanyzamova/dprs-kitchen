using DPRS.App.Server.Data;
using DPRS.App.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    public AuthController(AppDbContext context) { _context = context; }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User user)
    {
        if (user == null) return BadRequest();

        // ?ifreyi ?imdilik düz metin kaydediyoruz (Ö?renme a?amas? için)
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Kay?t ba?ar?l?!" });
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] User loginUser)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == loginUser.Email && u.PasswordHash == loginUser.PasswordHash);

        if (user == null) return Unauthorized("Email veya ?ifre hatal?.");

        return Ok(new { user.Username, user.Email, user.Role });
    }
}