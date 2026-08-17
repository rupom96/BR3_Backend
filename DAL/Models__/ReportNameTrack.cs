using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReportNameTrack")]
public partial class ReportNameTrack
{
    [Key]
    public long ReportNameTrackId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("RPTName")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Rptname { get; set; }

    [InverseProperty("ReportNameTrack")]
    public virtual ICollection<PrintTracking> PrintTrackings { get; } = new List<PrintTracking>();
}
