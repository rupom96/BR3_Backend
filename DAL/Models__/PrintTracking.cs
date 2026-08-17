using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PrintTracking")]
public partial class PrintTracking
{
    [Key]
    public long MushakTrackingId { get; set; }

    public long? ReportNameTrackId { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? EventNo { get; set; }

    public int? PrintCount { get; set; }

    [Column(TypeName = "date")]
    public DateTime? DateofEntry { get; set; }

    [ForeignKey("ReportNameTrackId")]
    [InverseProperty("PrintTrackings")]
    public virtual ReportNameTrack? ReportNameTrack { get; set; }
}
