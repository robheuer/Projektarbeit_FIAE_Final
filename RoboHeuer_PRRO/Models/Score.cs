using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("score")]
[Index("Id", Name = "id_UNIQUE", IsUnique = true)]
public partial class Score
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_name")]
    [StringLength(45)]
    public string UserName { get; set; } = null!;

    [Column("dice_score")]
    public int? DiceScore { get; set; }

    [Column("dice_win")]
    public int? DiceWin { get; set; }

    [Column("dice_lose")]
    public int? DiceLose { get; set; }

    [Column("hangman_score")]
    public int? HangmanScore { get; set; }

    [Column("dice_secondRound")]
    public int? DiceSecondRound { get; set; }
}
