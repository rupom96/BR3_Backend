using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Com_ComNotificationLog")]
public partial class ComComNotificationLog
{
    [Key]
    public long Id { get; set; }

    [Column("NotificationTypeID")]
    public long? NotificationTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NotificationTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SettlementTime { get; set; }

    public bool? Settlled { get; set; }

    [Column("SenderID")]
    [StringLength(50)]
    [Unicode(false)]
    public string? SenderId { get; set; }

    [Column("ReceiverID")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ReceiverId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? EventReferenceNo { get; set; }
}
