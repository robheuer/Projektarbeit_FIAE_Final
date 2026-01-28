using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Org.BouncyCastle.Security;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Services
{
    public class ScoreboardService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _memory;

        public ScoreboardService(AppDbContext context, IMemoryCache memory)
        {
            _context = context;
            _memory = memory;
        }
        public async Task<List<ScoreboardDto>> SortBoards(string board, string property)
        {
            var original = _memory.Get("ScoreboardList") as List<ScoreboardDto> ?? new List<ScoreboardDto>();
            var scoreboard = original.ToList();

            if (board == "Dice")
            {
                scoreboard = await _context.ScoreDices.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    TotalUserscore = x.TotalUserscore

                }).ToListAsync();

                scoreboard = property switch
                {
                    

                    "Username" => scoreboard.OrderBy(x => x.UserName).ToList(),
                    "Win" => scoreboard.OrderByDescending(x => x.Win).ToList(),
                    "Lose" => scoreboard.OrderByDescending(x => x.Lose).ToList(),
                    "Score" => scoreboard.OrderByDescending(x => x.TotalUserscore).ToList(),
                    _ => scoreboard
                };
            }
            else if (board == "Blackjack")
            {
                scoreboard = await _context.ScoreBlackjacks.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,

                }).ToListAsync();

                scoreboard = property switch
                {
                    "Username" => scoreboard.OrderBy(x => x.UserName).ToList(),
                    "Win" => scoreboard.OrderByDescending(x => x.Win).ToList(),
                    "Lose" => scoreboard.OrderByDescending(x => x.Lose).ToList(),
                    _ => scoreboard
                };
            }
            else if (board == "Hangman")
            {
                scoreboard = await _context.ScoreHangmen.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Score = x.Score

                }).ToListAsync();

                scoreboard = property switch
                {
                    "Username" => scoreboard.OrderBy(x => x.UserName).ToList(),
                    "Win" => scoreboard.OrderByDescending(x => x.Win).ToList(),
                    "Lose" => scoreboard.OrderByDescending(x => x.Lose).ToList(),
                    _ => scoreboard
                };
            }

            return scoreboard;
        }
        public async Task<List<ScoreboardDto>> GetBoard(string board)
        {
            if(board == "Dice")
            {
                var scoreboardList = await _context.ScoreDices.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    TotalUserscore = x.TotalUserscore

                }).ToListAsync();
                //_memory.Set("ScoreboardList", scoreboardList);
                //return (List<ScoreboardDto>)_memory.Get("ScoreboardList");
                return scoreboardList;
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
                    Score = x.Score,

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
