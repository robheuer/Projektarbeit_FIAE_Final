using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("score_hangman")]
[Index("UserId", Name = "user_id")]
public partial class ScoreHangman
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("user_id")]
    public uint UserId { get; set; }

    [Column("score")]
    public int? Score { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("ScoreHangmen")]
    public virtual Usertable User { get; set; } = null!;
}
