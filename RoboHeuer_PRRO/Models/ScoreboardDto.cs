using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboHeuer_PRRO.Models
{
    public class ScoreboardDto
    {
        public string UserName { get; set; } = null!;
        public int? Win { get; set; }
        public int? Lose { get; set; }
        public int? TotalUserscore { get; set; }
        public int? Score { get; set; }
        public double? WinRate { get; set; }
        public int? WinStreak { get; set; }
        public int? TotalRounds { get; set; }
        public string? LongestWord { get; set; }
        public int? Draw {  get; set; }
    }
}
