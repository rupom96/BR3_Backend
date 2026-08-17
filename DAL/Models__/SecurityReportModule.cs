using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityReportModule")]
public partial class SecurityReportModule
{
    [Key]
    public long ReportModuleId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("SL")]
    public int? Sl { get; set; }

    [InverseProperty("ReportModule")]
    public virtual ICollection<SecurityReport> SecurityReports { get; } = new List<SecurityReport>();
}
