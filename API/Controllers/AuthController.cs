using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MMSAPI.Model;

namespace MMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MMSDBContext _context;

        public AuthController(MMSDBContext context)
        {
            _context = context;
        }


        private readonly string validUsername = "admin";
        private readonly string validPassword = "12345";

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

            var user = await _context.loginMaster
                .FirstOrDefaultAsync(x => x.loginID == request.loginID && x.Password == request.Password && x.isActive);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            return Ok(new
            {
                message = "Login successful",
                token = "sample-jwt-token-123", // You should generate a real JWT here
                user = new { user.Id, user.loginID, user.userTypeID }
            });
        }

        private bool loginDetailsExists(int id)
        {
            return _context.loginMaster.Any(e => e.Id == id);
        }
    }

   
}
