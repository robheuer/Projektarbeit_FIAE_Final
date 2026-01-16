using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RoboHeuer_PRRO.Models;

[Table("karten")]
public partial class Karten
{
    [Key]
    [Column("karten_id")]
    public uint KartenId { get; set; }

    [Column("form")]
    [StringLength(50)]
    public string Form { get; set; } = null!;

    [Column("wert")]
    public uint Wert { get; set; }

    [Column("bezeichnung")]
    [StringLength(50)]
    public string Bezeichnung { get; set; } = null!;

    [Column("bild")]
    [StringLength(255)]
    public string Bild { get; set; } = null!;
}
