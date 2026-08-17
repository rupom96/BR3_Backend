using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedTaskTemplateNotification")]
public partial class FixedTaskTemplateNotification
{
    [Key]
    public long FixedTaskTemplateNotificationId { get; set; }

    public long FixedTaskTemplateTaskId { get; set; }

    public long AssignedUserId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AssignedUserId")]
    [InverseProperty("FixedTaskTemplateNotificationAssignedUsers")]
    public virtual SecurityUser AssignedUser { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedTaskTemplateNotifications")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("FixedTaskTemplateTaskId")]
    [InverseProperty("FixedTaskTemplateNotifications")]
    public virtual FixedTaskTemplateTask FixedTaskTemplateTask { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("FixedTaskTemplateNotificationUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
