using Hdc_Booking_Service.Infrastructure.Security;
using Microsoft.AspNetCore.Mvc;

namespace Hdc_Booking_Service.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        //Temporary endpoint to test hashing
        [HttpPost("/hash-test")]
        public IActionResult HashTest([FromBody] string password)
        {
            var hash = PasswordHasher.HashPassword(password);
            var valid = PasswordHasher.VerifyPassword(password, hash);

            return Ok(new {hash, valid});
        }
    }
}
