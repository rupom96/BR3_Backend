using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketing_ChangeLog")]
public partial class SupportTicketingChangeLog
{
    [Key]
    [Column("SupportTicketing_ChangeLogId")]
    public long SupportTicketingChangeLogId { get; set; }

    public long? SupportTicketingId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TicketNo { get; set; } = null!;

    [Column("Buyer_UnverifiedId")]
    public long? BuyerUnverifiedId { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Subject { get; set; }

    public long? SupportTicketTypeId { get; set; }

    public long? SupportTicketStatusId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Problem { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AssigedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EngineerStartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EngineerEndTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EngineerPauseTime { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReceivedMode { get; set; }

    [Column("CallCEnterTrackingID")]
    public long? CallCenterTrackingId { get; set; }

    public long? SupportTicketPriortyId { get; set; }

    public long? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    public long? AssignedTo { get; set; }

    [ForeignKey("AssignedTo")]
    [InverseProperty("SupportTicketingChangeLogAssignedToNavigations")]
    public virtual BuyerUnverified? AssignedToNavigation { get; set; }

    [ForeignKey("BuyerUnverifiedId")]
    [InverseProperty("SupportTicketingChangeLogBuyerUnverifieds")]
    public virtual BuyerUnverified? BuyerUnverified { get; set; }

    [ForeignKey("SupportTicketPriortyId")]
    [InverseProperty("SupportTicketingChangeLogs")]
    public virtual SupportTicketPriorty? SupportTicketPriorty { get; set; }

    [ForeignKey("SupportTicketStatusId")]
    [InverseProperty("SupportTicketingChangeLogs")]
    public virtual SupportTicketStatus? SupportTicketStatus { get; set; }

    [ForeignKey("SupportTicketTypeId")]
    [InverseProperty("SupportTicketingChangeLogs")]
    public virtual SupportTicketType? SupportTicketType { get; set; }
}
