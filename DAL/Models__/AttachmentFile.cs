using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class AttachmentFile
{
    [Key]
    public long AttachmentFilesId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string Caption { get; set; } = null!;

    [StringLength(300)]
    [Unicode(false)]
    public string? Source { get; set; }

    [Column("AttachmentFile")]
    public byte[]? AttachmentFile1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FileName { get; set; }

    [StringLength(200)]
    public string? ContentType { get; set; }

    public long? SupportTicketCommentId { get; set; }

    [InverseProperty("AttachmentFiles")]
    public virtual ICollection<SupportTicketAttachment> SupportTicketAttachments { get; } = new List<SupportTicketAttachment>();
}
