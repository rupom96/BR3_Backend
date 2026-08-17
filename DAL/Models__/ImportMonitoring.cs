using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Import_Monitoring")]
public partial class ImportMonitoring
{
    [Key]
    public long ImportMonitoringId { get; set; }

    [Column("LCNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string Lcno { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime OrderClosedDate { get; set; }

    public long OrderClosedBy { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }
}
