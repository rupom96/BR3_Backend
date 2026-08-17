using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Attachment")]
public partial class BuyerAttachment
{
    [Key]
    public long BuyerAttachmentId { get; set; }

    public long BuyerId { get; set; }

    /// <summary>
    /// Image,Doc,Link
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? AttachmentType { get; set; }

    /// <summary>
    /// Detail of Attachement type; for example Logo Image, Banner Image
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? AttachementDetail { get; set; }

    [Column("AttachmentURL")]
    [Unicode(false)]
    public string? AttachmentUrl { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerAttachments")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerAttachments")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
