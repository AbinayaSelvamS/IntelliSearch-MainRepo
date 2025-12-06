using Microsoft.AspNetCore.Mvc;

namespace UserService.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetUser()
        {
            var users = new[]
            {
                new { ID=1,user="user1"},
                new { ID=2,user="user2"}

            };
            return Ok(users);
        }

    }
}
