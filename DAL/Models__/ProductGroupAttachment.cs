using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductGroup_Attachment")]
public partial class ProductGroupAttachment
{
    [Key]
    public long ProductGroupAttachmentId { get; set; }

    public long ProductGroupId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AttachmentType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AttachementDetail { get; set; }

    [Column("AttachmentURL")]
    [Unicode(false)]
    public string? AttachmentUrl { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductGroupAttachments")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("ProductGroupAttachments")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
