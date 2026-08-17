using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Payment_Attachment")]
public partial class PaymentAttachment
{
    [Key]
    public long PaymentAttachmentId { get; set; }

    public long PaymentId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? AttachmentHead { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? FilePath { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PaymentAttachments")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("PaymentAttachments")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("PaymentAttachments")]
    public virtual Location? Location { get; set; }

    [ForeignKey("PaymentId")]
    [InverseProperty("PaymentAttachments")]
    public virtual Payment Payment { get; set; } = null!;
}
