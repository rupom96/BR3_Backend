using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("EventTaskListMonitoringDetail")]
public partial class EventTaskListMonitoringDetail
{
    [Key]
    public long EventTaskListMonitoringDetailId { get; set; }

    public long EventTaskListMonitoringId { get; set; }

    public long TaskId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PlannedDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Completion { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ReceivedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ActualDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [ForeignKey("EventTaskListMonitoringId")]
    [InverseProperty("EventTaskListMonitoringDetails")]
    public virtual EventTaskListMonitoring EventTaskListMonitoring { get; set; } = null!;

    [ForeignKey("TaskId")]
    [InverseProperty("EventTaskListMonitoringDetails")]
    public virtual EventTask Task { get; set; } = null!;
}
