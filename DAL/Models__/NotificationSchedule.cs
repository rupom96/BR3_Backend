using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("NotificationSchedule")]
public partial class NotificationSchedule
{
    [Key]
    public long NotificationScheduleId { get; set; }

    public long? NotificationId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SendingInterval { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Active { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartingTime { get; set; }

    [ForeignKey("NotificationId")]
    [InverseProperty("NotificationSchedules")]
    public virtual NotificationConfiguration? Notification { get; set; }
}
