using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;
using SQLitePCL;
using RoboHeuer_PRRO.Services;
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
            string currentUser = _memory.Get("CurrentUser").ToString();

            /*var user = await _context.Usertables
               .FirstOrDefaultAsync(u => u.UserName == _user.User);
            */
            var userDice = await _context.ScoreDices
               .FirstOrDefaultAsync(u => u.UserName == currentUser);

            var entity = new ScoreDice
            {
                UserName = currentUser,
                Win = 0,
                Lose = 0,
                TotalUserscore = scoreDice.TotalUserscore

            };
            Console.WriteLine($"------------------------------------ current before insert to db");

            if (userDice == null)
            {
                Console.WriteLine("User ist noch nicht da");

                Console.WriteLine($"-- before check winStatus {entity.UserName} {entity.Win} {entity.Lose} {entity.TotalUserscore}");

                CheckWinnerState(scoreDice.Win, entity);

                Console.WriteLine($"--  after check winStatus {entity.UserName} {entity.Win} {entity.Lose} {entity.TotalUserscore}");


                

                Console.WriteLine("Wurde geschrieben" + _context.ScoreDices.AddAsync(entity));

                await _context.SaveChangesAsync();

                //Console.WriteLine("save? " + await _context.SaveChangesAsync());
            }
            else
            {
                Console.WriteLine("User ist da");
                Console.WriteLine(userDice.UserName);
                var scoreDicesEntity = await _context.ScoreDices.FirstOrDefaultAsync(s => s.UserName == currentUser);

                Console.WriteLine("Before CheckWinnerState");

                CheckWinnerState(scoreDice.Win, scoreDicesEntity);

                scoreDicesEntity.TotalUserscore += scoreDice.TotalUserscore;
                Console.WriteLine("After CheckWinnerState");


                await _context.SaveChangesAsync();
            }
        }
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
    }
}
