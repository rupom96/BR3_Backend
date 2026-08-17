using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityReport")]
public partial class SecurityReport
{
    [Key]
    public long SecurityReportId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Caption { get; set; }

    public long? ReportModuleId { get; set; }

    [Column("SL")]
    public int? Sl { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("ReportModuleId")]
    [InverseProperty("SecurityReports")]
    public virtual SecurityReportModule? ReportModule { get; set; }

    [InverseProperty("SecurityReport")]
    public virtual ICollection<SecurityReportLevel> SecurityReportLevels { get; } = new List<SecurityReportLevel>();

    [InverseProperty("SecurityReport")]
    public virtual ICollection<SecurityReportUser> SecurityReportUsers { get; } = new List<SecurityReportUser>();
}
