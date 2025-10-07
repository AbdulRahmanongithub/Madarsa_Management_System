using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string validUsername = "admin";
        private readonly string validPassword = "12345";

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Username or Password is missing" });
            }

            if (request.Username == validUsername && request.Password == validPassword)
            {
                return Ok(new
                {
                    message = "Login successful",
                    token = "sample-jwt-token-123" // In real case, generate JWT token
                });
            }

            return Unauthorized(new { message = "Invalid username or password" });
        }
    }

    // DTO (Data Transfer Object)
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
