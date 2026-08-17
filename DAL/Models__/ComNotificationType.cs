using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Com_NotificationType")]
public partial class ComNotificationType
{
    [Key]
    public long Id { get; set; }

    [Column("category")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Category { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Descriprion { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Query { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ReportPath { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? IntervalinHour { get; set; }

    public long? Templateid { get; set; }

    public long? BiznessEventId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? SendingMode { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AutoSending { get; set; }

    [InverseProperty("NotificationType")]
    public virtual ICollection<ComNotificationTypeDetail> ComNotificationTypeDetails { get; } = new List<ComNotificationTypeDetail>();
}
