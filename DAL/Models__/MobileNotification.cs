using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Mobile_Notification")]
public partial class MobileNotification
{
    [Key]
    public long NotificationId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? FromMobileNo { get; set; }

    public long? FromUserId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ToMobileNo { get; set; }

    public long? ToUserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Type { get; set; }

    public string? Msg { get; set; }

    public bool Seen { get; set; }

    public string? ReplyMsg { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? OrderId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileNotifications")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("FromUserId")]
    [InverseProperty("MobileNotificationFromUsers")]
    public virtual Buyer? FromUser { get; set; }

    [ForeignKey("ToUserId")]
    [InverseProperty("MobileNotificationToUsers")]
    public virtual Buyer? ToUser { get; set; }
}
