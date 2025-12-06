using Microsoft.AspNetCore.Mvc;

namespace QuoteService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuoteController : ControllerBase
    {
        [HttpGet]    
        public IActionResult GetQuote()
        {
            var quotes = new[]
            {
                new { ID=1,Author="Author1",Quote="authorquote1"},
                new { ID=2,Author="Author2",Quote="authorquote1"}

            };
            return Ok(quotes);
        }
        
    }
}
