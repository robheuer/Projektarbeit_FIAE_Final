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
using static Dapper.SqlMapper;

namespace RoboHeuer_PRRO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoreDicesController : ControllerBase
    {
        //private readonly AppDbContext _context;
        private readonly IScore _score;


        public ScoreDicesController(/*AppDbContext context,*/ IScore score )
        {
            //_context = context;
            _score = score;
        }
        /*
        // GET: api/ScoreDices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ScoreDice>>> GetScoreDices()
        {
            return await _context.ScoreDices.ToListAsync();
        }

        // GET: api/ScoreDices/5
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
        /*
        // PUT: api/ScoreDices/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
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
        //[HttpPut("{id}")]
        /*
        [HttpPut]
        public async Task<IActionResult> PutScoreDice(ScoreDice scoreDice)
        {


            if (_user.User != scoreDice.UserName)
            {
                return BadRequest();
            }

            var user = await _context.Usertables
                .FirstOrDefaultAsync(u => u.UserName == _user.User);

            var entity = new ScoreDice
            {
                UserName = _user.User,
                Win = 666,
                Lose = 666
                
            };


            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ScoreDiceExists(_user.User))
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
        // POST: api/ScoreDices
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ScoreDice>> PostScoreDice(ScoreDiceDto scoreDice)
        {
            Console.WriteLine($"------------------------------------------{scoreDice.Win} <- win,{scoreDice.Lose} <- Lose,{scoreDice.TotalUserscore} <- TotalUserscore, ");

            _score.PutScore(scoreDice);
            /*

            var user = await _context.Usertables
                .FirstOrDefaultAsync(u => u.UserName == _user.User);

            var userDice = await _context.ScoreDices
               .FirstOrDefaultAsync(u => u.UserName == _user.User);
            
            var entity = new ScoreDice
            {
                UserName = _user.User,
                Win = 0,
                Lose = 0,
                TotalUserscore = scoreDice.TotalUserscore

            };

            if (userDice == null)
            {
                Console.WriteLine("User ist noch nicht da");

                CheckWinnerState(scoreDice.Win, entity);

                _context.ScoreDices.Add(entity);
                await _context.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("User ist da");
                Console.WriteLine(userDice.UserName);
                var scoreDicesEntity = await _context.ScoreDices.FirstOrDefaultAsync(s => s.UserName == _user.User);

                CheckWinnerState(scoreDice.Win, scoreDicesEntity);

                scoreDicesEntity.TotalUserscore += entity.TotalUserscore;

                
                
                await _context.SaveChangesAsync();
            }
            */

           

            
            /*
            bool isSecondRound = await _context.ScoreDices
                .AnyAsync(s => s.UserName == _user.User && s.SecondRound == 1);

            if (isSecondRound)
            {
                entity = new ScoreDice
                {
                    //UserName = _user.User,
                    Win = scoreDice.Win,
                    Lose = scoreDice.Lose
                };
                var scoreDicesEntity = await _context.ScoreDices.FirstOrDefaultAsync(s => s.UserName == _user.User);
                scoreDicesEntity.Win = scoreDice.Win;
                scoreDicesEntity.Lose = scoreDice.Lose;
                await _context.SaveChangesAsync();
            }
            else
            {
                entity = new ScoreDice
                {
                    UserName = _user.User,
                    Win = scoreDice.Win,
                    Lose = scoreDice.Lose,
                    SecondRound = 1
                };
                _context.ScoreDices.Add(entity);
                await _context.SaveChangesAsync();
            }
            */
            return BadRequest();
        }
        /*
        public void CheckWinnerState(int winnerState, ScoreDice x)
        {
            switch (winnerState)
            {
                case 0:
                    x.Lose++;
                    break;
                case 1:
                    x.Win++;
                    break;
                case 2:
                    break;
            }
        }
        */
        /*
        // DELETE: api/ScoreDices/5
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
        private bool ScoreDiceExists(string name)
        {
            return _context.ScoreDices.Any(e => e.UserName == name);
        }
        */

    }
}
