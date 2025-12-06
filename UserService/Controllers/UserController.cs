using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace IntelliSearch.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        public UserController(ILogger<UserController> logger)
        {
            _logger = logger;
        }
        [HttpGet("{id}")]
        public IActionResult GetAction(int id) 
        {
            _logger.LogInformation("Get User Invoked for {userID}",id);
            return Ok();
        }
    }
}
