using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("misscorecarddetail_old")]
public partial class MisscorecarddetailOld
{
    [Key]
    [Column("MISScoreCardDetailId")]
    public long MisscoreCardDetailId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string ScoreCardId { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string ItemListId { get; set; } = null!;
}
