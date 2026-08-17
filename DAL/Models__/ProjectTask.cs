using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_Task")]
public partial class ProjectTask
{
    [Key]
    public long ProjectTaskId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    public long ProjectId { get; set; }

    [StringLength(20)]
    public string? TaskCode { get; set; }

    [StringLength(50)]
    public string TaskName { get; set; } = null!;

    public long? ParentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndTime { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Qty { get; set; }

    /// <summary>
    /// Regular Task=Rg,Summary Task=Sm,Milestone=ML
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string TaskType { get; set; } = null!;

    public long? TaskManagerId { get; set; }

    public double? CostBudgeted { get; set; }

    public long? CompanyId { get; set; }

    public double? CostActual { get; set; }

    public bool Completed { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal Sequence { get; set; }

    public bool? AcceptanceNeeded { get; set; }

    public bool? WorkCompletionMarkNeeded { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MailTemplate { get; set; }

    [Column("SMSTemplate")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Smstemplate { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public bool? Started { get; set; }

    [Column("WBS_No")]
    [StringLength(20)]
    [Unicode(false)]
    public string? WbsNo { get; set; }

    public bool? AtRisk { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProjectTasks")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProjectTasks")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("Parent")]
    public virtual ICollection<ProjectTask> InverseParent { get; } = new List<ProjectTask>();

    [ForeignKey("ParentId")]
    [InverseProperty("InverseParent")]
    public virtual ProjectTask? Parent { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("ProjectTasks")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectTasks")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectInventory> ProjectInventories { get; } = new List<ProjectInventory>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectInventoryExe> ProjectInventoryExes { get; } = new List<ProjectInventoryExe>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectResourceExe> ProjectResourceExes { get; } = new List<ProjectResourceExe>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectTaskExeAttachment> ProjectTaskExeAttachments { get; } = new List<ProjectTaskExeAttachment>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectTaskExe> ProjectTaskExes { get; } = new List<ProjectTaskExe>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectTaskOhexe> ProjectTaskOhexes { get; } = new List<ProjectTaskOhexe>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectTaskOh> ProjectTaskOhs { get; } = new List<ProjectTaskOh>();

    [InverseProperty("Predecessor")]
    public virtual ICollection<ProjectTaskPredesessor> ProjectTaskPredesessorPredecessors { get; } = new List<ProjectTaskPredesessor>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectTaskPredesessor> ProjectTaskPredesessorProjectTasks { get; } = new List<ProjectTaskPredesessor>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<ProjectTaskResource> ProjectTaskResources { get; } = new List<ProjectTaskResource>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<TaskDocaccess> TaskDocaccesses { get; } = new List<TaskDocaccess>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<TaskEmail> TaskEmails { get; } = new List<TaskEmail>();

    [ForeignKey("TaskManagerId")]
    [InverseProperty("ProjectTasks")]
    public virtual ProjectTaskResource? TaskManager { get; set; }

    [InverseProperty("ProjectTask")]
    public virtual ICollection<TaskNotification> TaskNotifications { get; } = new List<TaskNotification>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<TaskViewingOption> TaskViewingOptions { get; } = new List<TaskViewingOption>();
}
