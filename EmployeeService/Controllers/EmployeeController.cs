using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmployee()
        {
            var employees = new[]
            {
                new{Id=1, Name="emp1"},
                new{Id=2, Name="emp2"}
            };
            return Ok(employees);
        }
  
    }
}
