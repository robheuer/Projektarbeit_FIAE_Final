using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboHeuer_PRRO.Models;

[Table("usertable")]
public partial class Usertable
{
    [ScaffoldColumn(false)]
    [Key]
    [Column("user_id")]
    public uint UserId { get; set; }

    [Required]
    [Remote(action: "CheckUserName", controller: "User", ErrorMessage = "Dieser Benutzername ist bereits vergeben")]
    [Column("user_name")]
    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [Column("email")]
    [StringLength(50)]
    public string? Email { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<ScoreBlackjack> ScoreBlackjacks { get; set; } = new List<ScoreBlackjack>();

    [InverseProperty("User")]
    public virtual ICollection<ScoreDice> ScoreDices { get; set; } = new List<ScoreDice>();

    [InverseProperty("User")]
    public virtual ICollection<ScoreHangman> ScoreHangmen { get; set; } = new List<ScoreHangman>();
}
