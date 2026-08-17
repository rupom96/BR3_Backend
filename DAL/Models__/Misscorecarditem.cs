using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("misscorecarditem")]
public partial class Misscorecarditem
{
    [Key]
    [Column("MISScoreCardItemId")]
    public long MisscoreCardItemId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string ScoreCardId { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    [StringLength(1500)]
    [Unicode(false)]
    public string Query { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string Link { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string MouseOver { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ItemTitle { get; set; } = null!;

    [Column("companyid")]
    [StringLength(10)]
    [Unicode(false)]
    public string Companyid { get; set; } = null!;

    [Column("ismoneyitem")]
    [StringLength(1)]
    [Unicode(false)]
    public string Ismoneyitem { get; set; } = null!;

    [Column("configuration")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Configuration { get; set; }
}
