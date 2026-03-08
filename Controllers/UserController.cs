using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet("userdetails")]
        public IActionResult UserDetails()
        {
            var users = new[] {
                new { id = 1, name = "John Doe", email = "john.doe@example.com", role = "Admin" },
                new { id = 2, name = "Jane Smith", email = "jane.smith@example.com", role = "User" },
                new { id = 3, name = "Bob Johnson", email = "bob.johnson@example.com", role = "Manager" },
                new { id = 4, name = "Alice Brown", email = "alice.brown@example.com", role = "User" },
                new { id = 5, name = "Charlie White", email = "charlie.white@example.com", role = "Guest" }
            };
            return Ok(users);
        }
    }
}
