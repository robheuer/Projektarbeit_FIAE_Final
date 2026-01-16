using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Models;
using RoboHeuer_PRRO.Data;

namespace RoboHeuer_PRRO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KartensController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KartensController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Kartens
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Karten>>> GetKarten_1()
        {
            return await _context.Kartens.ToListAsync();
        }

        // GET: api/Kartens/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Karten>> GetKarten(uint id)
        {
            var karten = await _context.Kartens.FindAsync(id);

            if (karten == null)
            {
                return NotFound();
            }

            return karten;
        }

        // PUT: api/Kartens/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKarten(uint id, Karten karten)
        {
            if (id != karten.KartenId)
            {
                return BadRequest();
            }

            _context.Entry(karten).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KartenExists(id))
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

        // POST: api/Kartens
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Karten>> PostKarten(Karten karten)
        {
            _context.Kartens.Add(karten);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetKarten", new { id = karten.KartenId }, karten);
        }

        // DELETE: api/Kartens/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKarten(uint id)
        {
            var karten = await _context.Kartens.FindAsync(id);
            if (karten == null)
            {
                return NotFound();
            }

            _context.Kartens.Remove(karten);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool KartenExists(uint id)
        {
            return _context.Kartens.Any(e => e.KartenId == id);
        }
    }
}
