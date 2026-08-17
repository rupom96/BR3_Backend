using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductCategory_Attachment")]
public partial class ProductCategoryAttachment
{
    [Key]
    public long ProductCategoryAttachmentId { get; set; }

    public long ProductCategoryId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AttachmentType { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? AttachementDetail { get; set; }

    [Column("AttachmentURL")]
    [StringLength(100)]
    [Unicode(false)]
    public string? AttachmentUrl { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("ProductCategoryId")]
    [InverseProperty("ProductCategoryAttachments")]
    public virtual Category ProductCategory { get; set; } = null!;
}
