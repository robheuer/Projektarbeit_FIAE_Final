using Microsoft.AspNetCore.Mvc;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Interfacess
{
    public interface IScore
    {
        public Task PutScore(ScoreDiceDto scoreDice); 
<<<<<<< HEAD
   

=======
        public Task PutScore(ScoreBlackjackDto scoreBlackjack);
        public Task PutScore(ScoreHangmanDto scoreHangman);
>>>>>>> Develop
    }
}
