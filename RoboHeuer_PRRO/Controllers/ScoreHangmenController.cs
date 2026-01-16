using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoreHangmenController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ScoreHangmenController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ScoreHangmen
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ScoreHangman>>> GetScoreHangmen()
        {
            return await _context.ScoreHangmen.ToListAsync();
        }

        // GET: api/ScoreHangmen/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ScoreHangman>> GetScoreHangman(uint id)
        {
            var scoreHangman = await _context.ScoreHangmen.FindAsync(id);

            if (scoreHangman == null)
            {
                return NotFound();
            }

            return scoreHangman;
        }

        // PUT: api/ScoreHangmen/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutScoreHangman(uint id, ScoreHangman scoreHangman)
        {
            if (id != scoreHangman.Id)
            {
                return BadRequest();
            }

            _context.Entry(scoreHangman).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ScoreHangmanExists(id))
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

        // POST: api/ScoreHangmen
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ScoreHangman>> PostScoreHangman(ScoreHangman scoreHangman)
        {
            _context.ScoreHangmen.Add(scoreHangman);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetScoreHangman", new { id = scoreHangman.Id }, scoreHangman);
        }

        // DELETE: api/ScoreHangmen/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScoreHangman(uint id)
        {
            var scoreHangman = await _context.ScoreHangmen.FindAsync(id);
            if (scoreHangman == null)
            {
                return NotFound();
            }

            _context.ScoreHangmen.Remove(scoreHangman);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ScoreHangmanExists(uint id)
        {
            return _context.ScoreHangmen.Any(e => e.Id == id);
        }
    }
}
