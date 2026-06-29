using Microsoft.AspNetCore.Mvc;

namespace tfl_card_api.Controllers
{
    [ApiController]
    [Route("api/matches")]
    public class MatchController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetMatches()
        {  
            return Ok(new[] { "Match1", "Match2" });
        }

        [HttpGet("{id}")]
        public IActionResult GetMatchById(int id)
        {
            return Ok($"Match {id}");
        }

        [HttpPost]
        public IActionResult CreateMatch([FromBody] string name)
        {
            return Ok($"Created {name}");
        }
    }
}
