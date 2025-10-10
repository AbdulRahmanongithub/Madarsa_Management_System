using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MMSAPI.Model;

namespace MMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MMSDBContext _context;
        private readonly IConfiguration _config;


        public AuthController(MMSDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }


        [HttpGet("getLoginDetails")]
        public async Task<ActionResult<IEnumerable<Auth>>> GetLoginDetails()
        {
            return await _context.loginMaster.ToListAsync();
        }

        [HttpGet("getLoginDetails/{id}")]
        public async Task<ActionResult<Auth>> GetLoginDetails(int id)
        {
            var LoginDetails = await _context.loginMaster.FindAsync(id);

            if (LoginDetails == null)
            {
                return NotFound();
            }

            return LoginDetails;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutLoginDetails(int id, Auth Login)
        {
            if (id != Login.Id)
            {
                return BadRequest();
            }

            _context.Entry(Login).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!loginDetailsExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Auth request)
        {
            if (request == null || string.IsNullOrEmpty(request.loginID) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Username or Password is missing" });
            }

            var user = await (from l in _context.loginMaster
                              join ut in _context.UserTypeMaster on l.userTypeID equals ut.Id
                              where l.loginID == request.loginID
                                    && l.Password == request.Password
                                    && l.isActive
                              select new
                              {
                                  l.Id,
                                  l.loginID,
                                  l.userTypeID,
                                  Role = ut.UserTypeName
                              }).FirstOrDefaultAsync();


            

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            // Generate JWT token
            var token = GenerateJwtToken(user.loginID, user.Role);


            return Ok(new
            {
                message = "Login successful",
                token,
                user = new { user.Id, user.loginID, user.Role }
            });
        }
        private string GenerateJwtToken(string username, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds);
            string tokenString = string.Empty;

            try
            {
                tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {

            }

            return tokenString;
        }
        private bool loginDetailsExists(int id)
        {
            return _context.loginMaster.Any(e => e.Id == id);
        }
    }

   
}
