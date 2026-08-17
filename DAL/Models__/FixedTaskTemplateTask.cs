using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedTaskTemplateTask")]
public partial class FixedTaskTemplateTask
{
    [Key]
    public long FixedTaskTemplateTaskId { get; set; }

    public long FixedTaskTemplateId { get; set; }

    [StringLength(20)]
    public string? TaskCode { get; set; }

    [StringLength(50)]
    public string TaskName { get; set; } = null!;

    public long? ParentId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Qty { get; set; }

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

    public bool AcceptanceNeeded { get; set; }

    public bool WorkCompletionMarkNeeded { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MailTemplate { get; set; }

    [Column("SMSTemplate")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Smstemplate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedTaskTemplateTasks")]
    public virtual Company? Company { get; set; }

    [ForeignKey("FixedTaskTemplateId")]
    [InverseProperty("FixedTaskTemplateTasks")]
    public virtual FixedTaskTemplate FixedTaskTemplate { get; set; } = null!;

    [InverseProperty("FixedTaskTemplateTask")]
    public virtual ICollection<FixedTaskTemplateDocaccess> FixedTaskTemplateDocaccesses { get; } = new List<FixedTaskTemplateDocaccess>();

    [InverseProperty("FixedTaskTemplateTask")]
    public virtual ICollection<FixedTaskTemplateEmail> FixedTaskTemplateEmails { get; } = new List<FixedTaskTemplateEmail>();

    [InverseProperty("FixedTaskTemplateTask")]
    public virtual ICollection<FixedTaskTemplateNotification> FixedTaskTemplateNotifications { get; } = new List<FixedTaskTemplateNotification>();

    [InverseProperty("FixedTaskTemplateTask")]
    public virtual ICollection<FixedTaskTemplateResource> FixedTaskTemplateResources { get; } = new List<FixedTaskTemplateResource>();

    [InverseProperty("Predecessor")]
    public virtual ICollection<FixedTaskTemplateTaskPredesessor> FixedTaskTemplateTaskPredesessorPredecessors { get; } = new List<FixedTaskTemplateTaskPredesessor>();

    [InverseProperty("ProjectTask")]
    public virtual ICollection<FixedTaskTemplateTaskPredesessor> FixedTaskTemplateTaskPredesessorProjectTasks { get; } = new List<FixedTaskTemplateTaskPredesessor>();

    [InverseProperty("FixedTaskTemplateTask")]
    public virtual ICollection<FixedTaskTemplateViewingOption> FixedTaskTemplateViewingOptions { get; } = new List<FixedTaskTemplateViewingOption>();

    [InverseProperty("Parent")]
    public virtual ICollection<FixedTaskTemplateTask> InverseParent { get; } = new List<FixedTaskTemplateTask>();

    [ForeignKey("ParentId")]
    [InverseProperty("InverseParent")]
    public virtual FixedTaskTemplateTask? Parent { get; set; }

    [ForeignKey("TaskManagerId")]
    [InverseProperty("FixedTaskTemplateTasks")]
    public virtual FixedTaskTemplateResource? TaskManager { get; set; }
}
