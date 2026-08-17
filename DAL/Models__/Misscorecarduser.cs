using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("misscorecarduser")]
public partial class Misscorecarduser
{
    [Key]
    [Column("MISScoreCardUserId")]
    public long MisscoreCardUserId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string ScoreCardId { get; set; } = null!;

    public long UserId { get; set; }

    public long ComanyId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string PositionOnScreen { get; set; } = null!;

    [Column("positiontop")]
    [StringLength(10)]
    [Unicode(false)]
    public string Positiontop { get; set; } = null!;

    [Column("positionleft")]
    [StringLength(10)]
    [Unicode(false)]
    public string Positionleft { get; set; } = null!;
}
