using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityUser_Attachment")]
public partial class SecurityUserAttachment
{
    [Key]
    public long SecurityUserAttachmentId { get; set; }

    public long SecurityUser { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string AttachmentType { get; set; } = null!;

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
    [InverseProperty("SecurityUserAttachmentEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SecurityUser")]
    [InverseProperty("SecurityUserAttachmentSecurityUserNavigations")]
    public virtual SecurityUser SecurityUserNavigation { get; set; } = null!;
}
