using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("score_blackjack")]
[Index("UserName", Name = "user_name_idx")]
public partial class ScoreBlackjack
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

    [ForeignKey("UserName")]
    [InverseProperty("ScoreBlackjacks")]
    public virtual Usertable UserNameNavigation { get; set; } = null!;
}
