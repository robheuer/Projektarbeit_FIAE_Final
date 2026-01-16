using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("score_blackjack")]
[Index("UserId", Name = "user_id")]
public partial class ScoreBlackjack
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("user_id")]
    public uint UserId { get; set; }

    [Column("win")]
    public int? Win { get; set; }

    [Column("lose")]
    public int? Lose { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("ScoreBlackjacks")]
    public virtual Usertable User { get; set; } = null!;
}
