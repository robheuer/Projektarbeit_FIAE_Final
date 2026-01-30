using Microsoft.AspNetCore.Mvc;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoreDicesController : ControllerBase
    {
        private readonly IScore _score;
        public ScoreDicesController(IScore score )
        {
            _score = score;
        }
        
        [HttpPost]
        public async Task<ActionResult<ScoreDice>> PostScoreDice(ScoreDiceDto scoreDice)
        {
            await _score.PutScore(scoreDice);
            return BadRequest();
        }
    }
}
