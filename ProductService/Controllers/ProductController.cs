using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult IGetProduct()
        {
            var products = new[]
            {
                new { Id = 1, ProductName = "" },
                new { Id = 2, ProductName = "" }
            };

            return Ok(products);
        }
        
    }
}
