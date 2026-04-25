using Microsoft.AspNetCore.Mvc;

namespace Dispatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        if (request.Username == "dispatcher" && request.Password == "dispatch123")
        {
            return Ok(new
            {
                username = "dispatcher",
                role = "Dispatcher",
                token = "demo-token"
            });
        }

        return Unauthorized(new { message = "Invalid username or password." });
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
