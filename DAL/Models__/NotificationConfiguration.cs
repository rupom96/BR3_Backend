using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("NotificationConfiguration")]
public partial class NotificationConfiguration
{
    [Key]
    public long NotificationConfigurationId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Description { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Mode { get; set; }

    [Unicode(false)]
    public string? TablesWithJoiningDetail { get; set; }

    [Unicode(false)]
    public string? FixedParameter { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? SpecificParameter { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NotificationToParameter { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? NotificationToGroup { get; set; }

    [Column("SMSTemplate")]
    [StringLength(300)]
    [Unicode(false)]
    public string? Smstemplate { get; set; }

    public byte[]? MailTemplate { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? PopUpTemplate { get; set; }

    public long? CompanyId { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("NotificationConfigurations")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("NotificationConfigurations")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [InverseProperty("NotificationConfiguration")]
    public virtual ICollection<NotificationLog> NotificationLogs { get; } = new List<NotificationLog>();

    [InverseProperty("Notification")]
    public virtual ICollection<NotificationReceiver> NotificationReceivers { get; } = new List<NotificationReceiver>();

    [InverseProperty("Notification")]
    public virtual ICollection<NotificationSchedule> NotificationSchedules { get; } = new List<NotificationSchedule>();
}
