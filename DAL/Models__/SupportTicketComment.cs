using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketComment")]
public partial class SupportTicketComment
{
    [Key]
    public long SupportTicketCommentId { get; set; }

    public long? ParentTicketId { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? Comment { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long? CreatedBy { get; set; }

    public long? SupportTicketStatusId { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("SupportTicketComments")]
    public virtual SecurityUser? CreatedBy1 { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("SupportTicketComments")]
    public virtual BuyerUnverified? CreatedByNavigation { get; set; }

    [ForeignKey("ParentTicketId")]
    [InverseProperty("SupportTicketComments")]
    public virtual SupportTicketing? ParentTicket { get; set; }

    [ForeignKey("SupportTicketStatusId")]
    [InverseProperty("SupportTicketComments")]
    public virtual SupportTicketStatus? SupportTicketStatus { get; set; }
}
