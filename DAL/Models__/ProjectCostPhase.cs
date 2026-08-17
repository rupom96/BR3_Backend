using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_CostPhase")]
public partial class ProjectCostPhase
{
    [Key]
    public long ProjectCostPhaseId { get; set; }

    public long ProjectId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime SavedOn { get; set; }

    public long SavedBy { get; set; }

    [StringLength(100)]
    public string? Description { get; set; }

    public long? CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProjectCostPhases")]
    public virtual Company? Company { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("ProjectCostPhases")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectInventory> ProjectInventories { get; } = new List<ProjectInventory>();

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectInventoryExe> ProjectInventoryExes { get; } = new List<ProjectInventoryExe>();

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectResourceExe> ProjectResourceExes { get; } = new List<ProjectResourceExe>();

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectTaskExe> ProjectTaskExes { get; } = new List<ProjectTaskExe>();

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectTaskOhexe> ProjectTaskOhexes { get; } = new List<ProjectTaskOhexe>();

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectTaskOh> ProjectTaskOhs { get; } = new List<ProjectTaskOh>();

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectTaskPredesessor> ProjectTaskPredesessors { get; } = new List<ProjectTaskPredesessor>();

    [InverseProperty("ProjectCostPhase")]
    public virtual ICollection<ProjectTask> ProjectTasks { get; } = new List<ProjectTask>();

    [ForeignKey("SavedBy")]
    [InverseProperty("ProjectCostPhases")]
    public virtual SecurityUser SavedByNavigation { get; set; } = null!;

    [InverseProperty("CostPhase")]
    public virtual ICollection<TaskDocaccess> TaskDocaccesses { get; } = new List<TaskDocaccess>();

    [InverseProperty("CostPhase")]
    public virtual ICollection<TaskEmail> TaskEmails { get; } = new List<TaskEmail>();

    [InverseProperty("CostPhase")]
    public virtual ICollection<TaskNotification> TaskNotifications { get; } = new List<TaskNotification>();

    [InverseProperty("CostPhase")]
    public virtual ICollection<TaskViewingOption> TaskViewingOptions { get; } = new List<TaskViewingOption>();
}
