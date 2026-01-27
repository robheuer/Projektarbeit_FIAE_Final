using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Services
{
    public class ScoreboardService
    {
        private readonly AppDbContext _context;

        public ScoreboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ScoreboardDto>> GetBoard(string board)
        {
            if(board == "Dice")
            {
                Console.WriteLine("<------- return DICE!");
                return await _context.ScoreDices.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    TotalUserscore = x.TotalUserscore

                }).ToListAsync();
            }
            else if (board == "Blackjack")
            {
                return await _context.ScoreBlackjacks.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,

                }).ToListAsync();
            }
            else if (board == "Hangman")
            {
                return await _context.ScoreHangmen.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Score = x.TotalScore,

                }).ToListAsync();
            }

            return null;
        }


        public async Task<List<ScoreboardDto>> PrintScoreboard()
        {

            return await _context.ScoreDices.
                Select(x => new ScoreboardDto() 
                { 
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    TotalUserscore = x.TotalUserscore

                }).ToListAsync();
        }
    }
}
