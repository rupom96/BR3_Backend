using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CorpQuotation_Attachment")]
public partial class CorpQuotationAttachment
{
    [Key]
    public long CorpQuotationAttachmentId { get; set; }

    public long CorpQuotationId { get; set; }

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
    [InverseProperty("CorpQuotationAttachments")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
