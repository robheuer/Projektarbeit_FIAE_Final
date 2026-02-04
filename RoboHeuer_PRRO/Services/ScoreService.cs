using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;
using Microsoft.Extensions.Caching.Memory;

namespace RoboHeuer_PRRO.Services
{
    public class ScoreService : IScore
    {
        private readonly AppDbContext _context;
        private readonly IUser _user;
        private readonly IMemoryCache _memory;
        public ScoreService(AppDbContext context, IUser user, IMemoryCache memory) 
        {
            _context = context;
            _user = user;
            _memory = memory;
        }       
        public async Task PutScore(ScoreDiceDto scoreDice)
        {
            Console.WriteLine("ScoreService: ------------------------------------ WinnerState: " + scoreDice.Win);

            string currentUser = _memory.Get("CurrentUser").ToString();

            var userDice = await _context.ScoreDices
               .FirstOrDefaultAsync(u => u.UserName == currentUser);

            Console.WriteLine($"Username isssssssssssssssssss {currentUser}");

            var entity = new ScoreDice
            {
                UserName = currentUser,
                Win = 0,
                Lose = 0,
                Draw = 0,
                TotalUserscore = scoreDice.TotalUserscore
            };
            Console.WriteLine($"------------------------------------ current before insert to db");

            if (userDice == null)
            {
                CheckWinnerState(scoreDice.Win, entity);

                _context.ScoreDices.Add(entity);

                await _context.SaveChangesAsync();
            }
            else
            {
                var scoreDicesEntity = await _context.ScoreDices.FirstOrDefaultAsync(s => s.UserName == currentUser);
                CheckWinnerState(scoreDice.Win, scoreDicesEntity);

                scoreDicesEntity.TotalUserscore += scoreDice.TotalUserscore;

                await _context.SaveChangesAsync();
            }
        }
        public async Task PutScore(ScoreBlackjackDto scoreBlackjack)
        {
            string currentId = _memory.Get("CurrentUser").ToString();
            Console.WriteLine("----------------------------------------- " + currentId);

            var userBlackjack = await _context.ScoreBlackjacks
               .FirstOrDefaultAsync(u => u.UserName == currentId);
            
            var entity = new ScoreBlackjack
            {
                UserName = currentId,
                Win = 0,
                Lose = 0,
            };
            Console.WriteLine($"------------------------------------ current before insert to db");

            if (userBlackjack == null)
            {
                CheckWinnerState(scoreBlackjack.Win, entity);

                _context.ScoreBlackjacks.Add(entity);

                await _context.SaveChangesAsync();
            }
            else
            {
                var scoreBlackjackEntity = await _context.ScoreBlackjacks.FirstOrDefaultAsync(s => s.UserName == currentId);
                CheckWinnerState(scoreBlackjack.Win, scoreBlackjackEntity);

                await _context.SaveChangesAsync();
            }
        }
        public async Task PutScore(ScoreHangmanDto scoreHangman)
        {
            Console.WriteLine("ScoreService - start: ------------------------------------ WinnerState: " + scoreHangman.WinnerState);
            Console.WriteLine("ScoreService - start: ------------------------------------ Word: " + scoreHangman.Word);

            string currentUser = _memory.Get("CurrentUser").ToString();
            decimal cofizient = scoreHangman.Word.Length * 0.9m;

            Console.WriteLine("ScoreService: ----------------------------------------- " + currentUser);

            var userHangman = await _context.ScoreHangmen
               .FirstOrDefaultAsync(u => u.UserName == currentUser);
        
            Console.WriteLine($"ScoreService: ------------------------------------ current before insert to db");

            if (userHangman == null)
            {
                Console.WriteLine($"ScoreService: ------------------------------------ User NOT exists");

                var entity = new ScoreHangman
                {
                    UserName = currentUser,
                    Win = 0,
                    Lose = 0,
                    LongestWord = scoreHangman.Word,
                    WinStreak = 0,
                    TotalScore = 0
                };  

                CheckWinnerState(scoreHangman.WinnerState, entity, cofizient);

                _context.ScoreHangmen.Add(entity);

                await _context.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("ScoreService: --------------------------- User exists");

                var scoreHangmanEntity = await _context.ScoreHangmen.FirstOrDefaultAsync(s => s.UserName == currentUser);

                Console.WriteLine("ScoreService: --------------------------- current longest word: " + scoreHangmanEntity.LongestWord.Length);

                //Übershreibt längste erratenes Wort wen diese länger als vor War
                if ( scoreHangman.Word.Length > scoreHangmanEntity.LongestWord.Length)
                    scoreHangmanEntity.LongestWord = scoreHangman.Word;

                CheckWinnerState(scoreHangman.WinnerState, scoreHangmanEntity, cofizient);

                await _context.SaveChangesAsync();
            }
        }
        public void CheckWinnerState(int? winnerState, ScoreDice x)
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
                    x.Draw++;
                    break;
            }
        }
        public void CheckWinnerState(int? winnerState, ScoreBlackjack x)
        {
            switch (winnerState)
            {
                case 0:
                    x.Lose++;
                    break;
                case 1:
                    x.Win++;
                    break;
                default:
                    break;
            }
        }
        public void CheckWinnerState(int? winnerState, ScoreHangman x, decimal cofizient)
        {
            switch (winnerState)
            {
                case 0:
                    Console.WriteLine("ScoreService - CheckWinnerState: --------------------- Winerstate is - 0. LOSE");
                    x.Lose++;
                    x.WinStreak = 0;
                    break;
                case 1:
                    Console.WriteLine("ScoreService: - CheckWinnerState: --------------------- Winerstate is - 1. WIN");
                    x.WinStreak++;
                    x.Win++;
                    x.TotalScore += (int)(100 * cofizient);
                    break;
            }
        }
    }
}
