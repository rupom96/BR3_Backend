using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("NotificationLog")]
public partial class NotificationLog
{
    [Key]
    public long NotificationLogId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SentOn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SentToPhoneNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SentToEmailId { get; set; }

    [Unicode(false)]
    public string? FullMsg { get; set; }

    public long? CompanyId { get; set; }

    public long? NotificationConfigurationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("NotificationLogs")]
    public virtual Company? Company { get; set; }

    [ForeignKey("NotificationConfigurationId")]
    [InverseProperty("NotificationLogs")]
    public virtual NotificationConfiguration? NotificationConfiguration { get; set; }
}
