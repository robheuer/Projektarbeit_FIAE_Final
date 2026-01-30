using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("score_hangman")]
[Index("UserName", Name = "user_name_hangman")]
public partial class ScoreHangman
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_name")]
    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [Column("win")]
    public int? Win { get; set; }

    [Column("lose")]
    public int? Lose { get; set; }
    
    [Column("longest_word")]
    public string? LongestWord { get; set;} 

    [Column("fastest_guess")]
    public decimal? FastestGuess { get; set;} 

    [Column("win_streak")]
    public int? WinStreak { get; set;} 

    [Column("total_score")]
    public int? TotalScore { get; set; }


    [ForeignKey("UserName")]
    [InverseProperty("ScoreHangmen")]
    public virtual Usertable UserNameNavigation { get; set; } = null!;
}
