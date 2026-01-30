using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("usertable")]
[Index("UserId", Name = "user_id_UNIQUE", IsUnique = true)]
[Index("UserName", Name = "user_name_UNIQUE", IsUnique = true)]
public partial class Usertable
{
    [ScaffoldColumn(false)]
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [Remote(action: "CheckUserName", controller: "User", ErrorMessage = "User ungültig")]
    [Display(Name = " ", Prompt = "Username")]
    [Column("user_name")]
    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [Column("email")]
    [StringLength(50)]
    [UIHint("Email")]
    [Display(Name = " ", Prompt = "E-mail (optional)")]
    //^[a-zA-Z0-9._]+@[a-zA-Z0-9._]+\.[a-zA-Z]+$
    [RegularExpression(@"^[a-zA-Z0-9._]+@[a-zA-Z0-9._]+\.[a-zA-Z]+$", ErrorMessage = "Ungültige E-Mail")]
    public string? Email { get; set; }

    [InverseProperty("UserNameNavigation")]
    public virtual ICollection<ScoreBlackjack> ScoreBlackjacks { get; set; } = new List<ScoreBlackjack>();

    [InverseProperty("UserNameNavigation")]
    public virtual ICollection<ScoreHangman> ScoreHangmen { get; set; } = new List<ScoreHangman>();
}
