using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketAttachment")]
public partial class SupportTicketAttachment
{
    [Key]
    public long SupportTicketAttachmentId { get; set; }

    public long? SupportTicketingId { get; set; }

    public long? AttachmentFilesId { get; set; }

    [ForeignKey("AttachmentFilesId")]
    [InverseProperty("SupportTicketAttachments")]
    public virtual AttachmentFile? AttachmentFiles { get; set; }

    [ForeignKey("SupportTicketingId")]
    [InverseProperty("SupportTicketAttachments")]
    public virtual SupportTicketing? SupportTicketing { get; set; }
}
