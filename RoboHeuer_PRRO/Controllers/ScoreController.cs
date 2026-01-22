using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RoboHeuer_PRRO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoreController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IUser _user;

        public ScoreController(AppDbContext context, IUser user)
        {
            _user = user;
            _context = context;
        }





        /*
        [HttpPost]
        public async Task<IActionResult> DiceScoreToDatabase([FromBody] ScoreDiceDto json)
        {
            var data = new ScoreDice {  };


            _context.ScoreDices.Add(data);
            await _context.SaveChangesAsync();

            return Ok(data);
        }



        // GET: api/Score
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ScoreDice>>> GetScoreDices()
        {
            return await _context.ScoreDices.ToListAsync();
        }

        // GET: api/Score/5
        
        [HttpGet("{id}")]
        public async Task<ActionResult<ScoreDice>> GetScoreDice(int id)
        {
            var scoreDice = await _context.ScoreDices.FindAsync(id);

            if (scoreDice == null)
            {
                return NotFound();
            }

            return scoreDice;
        }
        */
        // PUT: api/Score/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        /*
        [HttpPut("{id}")]
        public async Task<IActionResult> PutScoreDice(int id, ScoreDice scoreDice)
        {
            if (id != scoreDice.Id)
            {
                return BadRequest();
            }

            _context.Entry(scoreDice).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ScoreDiceExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
        */
        // POST: api/Score
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        /*
        [HttpPost]
        public async Task<ActionResult<ScoreDice>> PostScoreDice(ScoreDice scoreDice)
        {
            _context.ScoreDices.Add(scoreDice);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetScoreDice", new { id = scoreDice.Id }, scoreDice);
        }
        */
        // DELETE: api/Score/5
        /*
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScoreDice(int id)
        {
            var scoreDice = await _context.ScoreDices.FindAsync(id);
            if (scoreDice == null)
            {
                return NotFound();
            }

            _context.ScoreDices.Remove(scoreDice);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ScoreDiceExists(int id)
        {
            return _context.ScoreDices.Any(e => e.Id == id);
        }
        */
    }
}
