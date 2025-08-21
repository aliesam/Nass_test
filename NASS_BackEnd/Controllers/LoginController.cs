using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NASS_BackEnd.Data;

namespace NASS_BackEnd.Controllers
{
     
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly Auth _jwtAuth;

        private readonly ApplicationDbContext db;
        public LoginController(ApplicationDbContext _db) { _jwtAuth = new Auth(); db = _db; }
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login_(login_info lo)
        {
            var user_ = await db.Users.AsNoTracking().FirstOrDefaultAsync(a => a.Username == lo.username);
            if (user_ != null)
            {
                if (Hash_.VerifyPassword(lo.password, user_.PasswordHash))
                {
                    var em = user_.Email;

                    var id = user_.Id.ToString();
                    var token = _jwtAuth.Authentication(user_.Username, em, id);
                    return Ok(token);
                }
            }

            return Unauthorized();

        }
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromServices] RevokedTokenStore store)
        {
            string accessToken = await HttpContext.GetTokenAsync("access_token");
            var jti = User.FindFirst("jti")?.Value;

            if (jti != null)
            {
                await store.RevokeAsync(jti);
            }

            return Ok(new { message = "Logged out" });
        }
    }

    public class login_info
    {
        public string username { get; set; }
        public string password { get; set; }
    }
}
