using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("EventTask")]
public partial class EventTask
{
    [Key]
    public long TaskId { get; set; }

    public double SerialNo { get; set; }

    public long BiznessEventId { get; set; }

    [StringLength(500)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("EventTasks")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("EventTasks")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("EventTasks")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("Task")]
    public virtual ICollection<EventTaskListMonitoringDetail> EventTaskListMonitoringDetails { get; } = new List<EventTaskListMonitoringDetail>();
}
