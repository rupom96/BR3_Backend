using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TaskNotification")]
public partial class TaskNotification
{
    [Key]
    public long TaskNotificationId { get; set; }

    public long ProjectId { get; set; }

    public long CostPhaseId { get; set; }

    public long ProjectTaskId { get; set; }

    public long AssignedUserId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AssignedUserId")]
    [InverseProperty("TaskNotificationAssignedUsers")]
    public virtual SecurityUser AssignedUser { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("TaskNotifications")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CostPhaseId")]
    [InverseProperty("TaskNotifications")]
    public virtual ProjectCostPhase CostPhase { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("TaskNotifications")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("TaskNotifications")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("TaskNotificationUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
