using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("NotificationReceiver")]
public partial class NotificationReceiver
{
    [Key]
    public long NotificationReceiverId { get; set; }

    public long? NotificationId { get; set; }

    public long? ReceiverIndividual { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("NotificationReceivers")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("NotificationId")]
    [InverseProperty("NotificationReceivers")]
    public virtual NotificationConfiguration? Notification { get; set; }
}
