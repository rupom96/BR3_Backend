using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Com_NotificationTypeDetail")]
public partial class ComNotificationTypeDetail
{
    [Key]
    public long Id { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Senderid { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Receiverid { get; set; }

    [Column("NotificationTypeID")]
    public long? NotificationTypeId { get; set; }

    [ForeignKey("NotificationTypeId")]
    [InverseProperty("ComNotificationTypeDetails")]
    public virtual ComNotificationType? NotificationType { get; set; }
}
