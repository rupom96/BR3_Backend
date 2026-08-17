using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_ResourceExe")]
public partial class ProjectResourceExe
{
    [Key]
    public long ProjectResourceExeId { get; set; }

    public long ProjectTaskId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndTime { get; set; }

    public long? UnitId { get; set; }

    public double Cost { get; set; }

    public double Qty { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryTime { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProjectResourceExeEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectResourceExes")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectResourceExes")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("ProjectResourceExeUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
