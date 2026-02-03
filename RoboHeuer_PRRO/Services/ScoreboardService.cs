using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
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

        public async Task<List<ScoreboardDto>> GetBoard(string game)
        {
            if(game == "Dice")
            {
                Console.WriteLine("--> Scoreboardservice initialized!\n--- --> Game = 'Dice'");
                var diceScore = await _context.ScoreDices.Select(x => new ScoreboardDto() 
                { 
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    TotalUserscore = x.TotalUserscore
                }).ToListAsync();
                return diceScore;

            }
            else if (game == "Blackjack")
            {
                Console.WriteLine("--> Scoreboardservice initialized!\n--- --> Game = 'Blackjack'");
                var blackjackScore = await _context.ScoreBlackjacks.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    WinRate = x.Win /(x.Win + x.Lose) * 100
                }).ToListAsync();
                return blackjackScore;

            }
            else if (game == "Hangman")
            {
                Console.WriteLine("--> Scoreboardservice initialized!\n--- --> Game = 'Hangman'");
                var hangmanScore = await _context.ScoreHangmen.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    WinStreak = x.WinStreak,
                    Score = x.TotalScore
                }).ToListAsync();
                return hangmanScore;

            }

            return null;

        }



        /// <summary>
        /// Service : nimmt zwei asp-route-[variablen] "board" und "property" entgegen. 
        /// Board ist ein string der die Score-Tabelle (ScoreDices, ScoreBlackjack,...) repräsentiert. 
        /// Property ist die Spalte in der Tabelle. 
        /// </summary>
        /// <param name="board"></param>
        /// <param name="property"></param>
        /// <returns></returns>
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
                    WinRate = (x.Win / (x.Win + x.Lose)) * 100
                    
                }).ToListAsync();

                scoreboard = property switch
                {
                    "Username" => scoreboard.OrderBy(x => x.UserName).ToList(),
                    "Win" => scoreboard.OrderByDescending(x => x.Win).ToList(),
                    "Lose" => scoreboard.OrderByDescending(x => x.Lose).ToList(),
                    "WinRate" => scoreboard.OrderByDescending(x => x.WinRate).ToList(),
                    _ => scoreboard
                };
            }
            else if (board == "Hangman")
            {
                scoreboard = await _context.ScoreHangmen.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Score = x.TotalScore

                }).ToListAsync();

                scoreboard = property switch
                {
                    "Username" => scoreboard.OrderBy(x => x.UserName).ToList(),
                    "Score" => scoreboard.OrderByDescending(x => x.Score).ToList(),
                    _ => scoreboard
                };
            }
            return scoreboard;
        }
        public async Task<List<ScoreboardDto>> GetBoard2(string board)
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
                return scoreboardList;
            }
            else if (board == "Blackjack")
            {
                return await _context.ScoreBlackjacks.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    WinRate = (x.Win / (x.Win + x.Lose)) * 100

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
