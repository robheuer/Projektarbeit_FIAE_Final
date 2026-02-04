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

        public async Task<List<ScoreboardDto>> GetBoard(string game, string direction, string column)
        {
            if(game == "Dice")
            {
                Console.WriteLine("--> Scoreboardservice initialized!\n--- --> Game = 'Dice'");
                var diceScore = _context.ScoreDices.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    Draw = x.Draw,
                    TotalUserscore = x.TotalUserscore
                });

                if (direction == "Ascent")
                {
                    Console.WriteLine("Ascent Sorting");
                    diceScore = column switch
                    {
                        "Username" => diceScore.OrderBy(x => x.UserName),
                        "Win" => diceScore.OrderBy(x => x.Win),
                        "Lose" => diceScore.OrderBy(x => x.Lose),
                        "Draw" => diceScore.OrderBy(x => x.Draw),
                        "Totalscore" => diceScore.OrderBy(x => x.TotalUserscore),
                        _ => diceScore
                    };

                }else if(direction == "Descent")
                {
                    Console.WriteLine("Ascent Sorting");
                    diceScore = column switch
                    {
                        "Username" => diceScore.OrderByDescending(x => x.UserName),
                        "Win" => diceScore.OrderByDescending(x => x.Win),
                        "Lose" => diceScore.OrderByDescending(x => x.Lose),
                        "Draw" => diceScore.OrderByDescending(x => x.Draw),
                        "Totalscore" => diceScore.OrderByDescending(x => x.TotalUserscore),
                        _ => diceScore
                    };
                }

                return await diceScore.ToListAsync();
            }
            else if (game == "Blackjack")
            {
                Console.WriteLine("--> Scoreboardservice initialized!\n--- --> Game = 'Blackjack'");
                var blackjackScore = _context.ScoreBlackjacks.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    TotalRounds = x.Win + x.Lose,
                    WinRate = Math.Round((double)x.Win / ((double)x.Win + (double)x.Lose) * 100,2)
                });

                if (direction == "Ascent")
                {
                    Console.WriteLine("Ascent Sorting");
                    blackjackScore = column switch
                    {
                        "Username" => blackjackScore.OrderBy(x => x.UserName),
                        "Win" => blackjackScore.OrderBy(x => x.Win),
                        "Lose" => blackjackScore.OrderBy(x => x.Lose),
                        "TotalRounds" => blackjackScore.OrderBy(x => x.TotalRounds),
                        "WinRate" => blackjackScore.OrderBy(x => x.WinRate),
                        _ => blackjackScore
                    };
                }
                else if (direction == "Descent")
                {
                    Console.WriteLine("Descent Sorting");
                    blackjackScore = column switch
                    {
                        "Username" => blackjackScore.OrderByDescending(x => x.UserName),
                        "Win" => blackjackScore.OrderByDescending(x => x.Win),
                        "Lose" => blackjackScore.OrderByDescending(x => x.Lose),
                        "TotalRounds" => blackjackScore.OrderByDescending(x => x.TotalRounds),
                        "WinRate" => blackjackScore.OrderByDescending(x => x.WinRate),
                        _ => blackjackScore
                    };
                }
                return await blackjackScore.ToListAsync();
            }
            else if (game == "Hangman")
            {
                Console.WriteLine("--> Scoreboardservice initialized!\n--- --> Game = 'Blackjack'");
                var hangmanScore = _context.ScoreHangmen.Select(x => new ScoreboardDto()
                {
                    UserName = x.UserName,
                    Win = x.Win,
                    Lose = x.Lose,
                    WinStreak = x.WinStreak,
                    LongestWord = x.LongestWord,
                    WinRate = Math.Round((double)x.Win / ((double)x.Win + (double)x.Lose) * 100, 2),
                    Score = x.TotalScore
                });

                if (direction == "Ascent")
                {
                    Console.WriteLine("Ascent Sorting");
                    hangmanScore = column switch
                    {
                        "Username" => hangmanScore.OrderBy(x => x.UserName),
                        "Win" => hangmanScore.OrderBy(x => x.Win),
                        "Lose" => hangmanScore.OrderBy(x => x.Lose),
                        "WinStreak" => hangmanScore.OrderBy(x => x.WinStreak),
                        "LongestWord" => hangmanScore.OrderBy(x => x.LongestWord),
                        "WinRate" => hangmanScore.OrderBy (x => x.WinRate),
                        "Score" => hangmanScore.OrderBy(x => x.Score),
                        _ => hangmanScore
                    };
                }
                else if (direction == "Descent")
                {
                    Console.WriteLine("Descent Sorting");
                    hangmanScore = column switch
                    {
                        "Username" => hangmanScore.OrderByDescending(x => x.UserName),
                        "Win" => hangmanScore.OrderByDescending(x => x.Win),
                        "Lose" => hangmanScore.OrderByDescending(x => x.Lose),
                        "WinStreak" => hangmanScore.OrderByDescending(x => x.WinStreak),
                        "LongestWord" => hangmanScore.OrderByDescending(x => x.LongestWord),
                        "WinRate" => hangmanScore.OrderByDescending(x => x.WinRate),
                        "Score" => hangmanScore.OrderByDescending(x => x.Score),
                        _ => hangmanScore
                    };
                }
                return await hangmanScore.ToListAsync();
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
