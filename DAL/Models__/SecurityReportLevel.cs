using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityReport_Level")]
public partial class SecurityReportLevel
{
    [Key]
    public long SecurityReportLevelId { get; set; }

    public long? LevelId { get; set; }

    public long? SecurityReportId { get; set; }

    public long? LocationId { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityReportLevels")]
    public virtual Company? Company { get; set; }

    [ForeignKey("LevelId")]
    [InverseProperty("SecurityReportLevels")]
    public virtual Level? Level { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("SecurityReportLevels")]
    public virtual Location? Location { get; set; }

    [ForeignKey("SecurityReportId")]
    [InverseProperty("SecurityReportLevels")]
    public virtual SecurityReport? SecurityReport { get; set; }
}
