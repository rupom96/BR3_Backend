using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Attachment")]
public partial class ProductAttachment
{
    [Key]
    public long ProductAttachmentId { get; set; }

    public long ProductId { get; set; }

    /// <summary>
    /// Image,Doc,Link
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string AttachmentType { get; set; } = null!;

    /// <summary>
    /// Detail of Attachement type; for example Logo Image, Banner Image
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? AttachementDetail { get; set; }

    [Column("AttachmentURL")]
    [Unicode(false)]
    public string AttachmentUrl { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductAttachments")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductAttachments")]
    public virtual Product Product { get; set; } = null!;
}
