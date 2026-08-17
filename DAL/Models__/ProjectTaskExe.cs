using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_TaskExe")]
public partial class ProjectTaskExe
{
    [Key]
    public long ProjectTaskExeId { get; set; }

    public long ProjectTaskId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public double ProgressPercentage { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Comment { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndTime { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProjectTaskExes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectTaskExes")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectTaskExes")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;

    [InverseProperty("ProjectTaskExe")]
    public virtual ICollection<ProjectTaskExeAttachment> ProjectTaskExeAttachments { get; } = new List<ProjectTaskExeAttachment>();
}
