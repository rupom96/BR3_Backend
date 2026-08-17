using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_TaskResource")]
public partial class ProjectTaskResource
{
    [Key]
    public long ProjectTaskResourceId { get; set; }

    public long ProjectTaskId { get; set; }

    /// <summary>
    /// U=User, R=Role
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? UserRole { get; set; }

    public long? UserId { get; set; }

    public long? RoleId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal PercentageUsed { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    public double? UnitCost { get; set; }

    public long? UnitId { get; set; }

    public double? Qty { get; set; }

    public double? Cost { get; set; }

    public long? AssignedTo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? NotificationSent { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? NotificationMode { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SendingDate { get; set; }

    public long? SendingTemplateId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AcceptanceByUser { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AcceptanceDateTime { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? AcceptanceRemarks { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public bool? IsTaskManager { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProjectTaskResourceEntryByNavigations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectTaskResources")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;

    [InverseProperty("TaskManager")]
    public virtual ICollection<ProjectTask> ProjectTasks { get; } = new List<ProjectTask>();

    [ForeignKey("RoleId")]
    [InverseProperty("ProjectTaskResources")]
    public virtual ProjectRole? Role { get; set; }

    [ForeignKey("UnitId")]
    [InverseProperty("ProjectTaskResources")]
    public virtual UnitType? Unit { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("ProjectTaskResourceUsers")]
    public virtual SecurityUser? User { get; set; }
}
