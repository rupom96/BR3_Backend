using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketing")]
public partial class SupportTicketing
{
    [Key]
    public long SupportTicketingId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string TicketNo { get; set; } = null!;

    [Column("Buyer_UnverifiedId")]
    public long? BuyerUnverifiedId { get; set; }

    public long CompanyId { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Subject { get; set; }

    public long? SupportTicketTypeId { get; set; }

    public long? SupportTicketStatusId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Problem { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long? CreatedBy { get; set; }

    public long? AssignedTo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AssigedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EngineerStartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EngineerEndTime { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReceivedMode { get; set; }

    [Column("CallCEnterTrackingID")]
    public long? CallCenterTrackingId { get; set; }

    public long? SupportTicketPriortyId { get; set; }

    public long? SupportTicketSubjectId { get; set; }

    [ForeignKey("AssignedTo")]
    [InverseProperty("SupportTicketings")]
    public virtual Employee? AssignedToNavigation { get; set; }

    [ForeignKey("BuyerUnverifiedId")]
    [InverseProperty("SupportTicketings")]
    public virtual BuyerUnverified? BuyerUnverified { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SupportTicketings")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CreatedBy")]
    [InverseProperty("SupportTicketings")]
    public virtual SecurityUser? CreatedByNavigation { get; set; }

    [InverseProperty("SupportTicketing")]
    public virtual ICollection<SupportTicketAttachment> SupportTicketAttachments { get; } = new List<SupportTicketAttachment>();

    [InverseProperty("ParentTicket")]
    public virtual ICollection<SupportTicketComment> SupportTicketComments { get; } = new List<SupportTicketComment>();

    [ForeignKey("SupportTicketPriortyId")]
    [InverseProperty("SupportTicketings")]
    public virtual SupportTicketPriorty? SupportTicketPriorty { get; set; }

    [ForeignKey("SupportTicketStatusId")]
    [InverseProperty("SupportTicketings")]
    public virtual SupportTicketStatus? SupportTicketStatus { get; set; }

    [ForeignKey("SupportTicketSubjectId")]
    [InverseProperty("SupportTicketings")]
    public virtual SupportTicketSubject? SupportTicketSubject { get; set; }

    [ForeignKey("SupportTicketTypeId")]
    [InverseProperty("SupportTicketings")]
    public virtual SupportTicketType? SupportTicketType { get; set; }

    [InverseProperty("SupportTicketing")]
    public virtual ICollection<TicketAssign> TicketAssigns { get; } = new List<TicketAssign>();
}
