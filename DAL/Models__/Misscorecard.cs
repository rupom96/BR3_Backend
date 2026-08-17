using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("misscorecard")]
public partial class Misscorecard
{
    [Key]
    [Column("MISScoreCardId")]
    public long MisscoreCardId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string ScoreCardId { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    public int ContentBodyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime RefreshTime { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CardGroup { get; set; }

    public long? Priority { get; set; }
}
