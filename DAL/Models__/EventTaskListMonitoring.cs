using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("EventTaskListMonitoring")]
public partial class EventTaskListMonitoring
{
    [Key]
    public long EventTaskListMonitoringId { get; set; }

    public long BiznessEventId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    [StringLength(50)]
    public string EventRefNo { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? EventNumber { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("EventTaskListMonitorings")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("EventTaskListMonitorings")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("EventTaskListMonitorings")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("EventTaskListMonitoring")]
    public virtual ICollection<EventTaskListMonitoringDetail> EventTaskListMonitoringDetails { get; } = new List<EventTaskListMonitoringDetail>();
}
