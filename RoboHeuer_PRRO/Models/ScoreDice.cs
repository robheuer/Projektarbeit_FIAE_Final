using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("score_dice")]
[Index("Id", Name = "id_UNIQUE", IsUnique = true)]
public partial class ScoreDice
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

    [Column("total_user_score")]
    public int? TotalUserscore { get; set; }

    [Column("draw")]
    public int? Draw {  get; set; }
}
