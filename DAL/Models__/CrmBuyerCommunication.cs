using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_BuyerCommunication")]
public partial class CrmBuyerCommunication
{
    [Key]
    public long CommunicationId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CommunicationCode { get; set; } = null!;

    public long BuyerId { get; set; }

    public long StatusId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CommunicationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhoneNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NextScheduleDate { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? CommunicationDetail { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? MeetingAgenda { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? MeetingDetail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? MeetingMinutes { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? MeetingDecision { get; set; }

    [Column("MeetingDecisionYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? MeetingDecisionYn { get; set; }

    [Column("DoneYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? DoneYn { get; set; }

    public long CommunicationTypeId { get; set; }

    public long? NextCommunicationTypeId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? FailReason { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? ReasonAccepted { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Feedback { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CommunicationAgainst { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ProbableDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? SupervisorFeedback { get; set; }

    public long? BrandId { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? NextScheduleDetails { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Latitude { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Longitude { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CrmBuyerCommunicationApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CrmBuyerCommunications")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CommunicationTypeId")]
    [InverseProperty("CrmBuyerCommunicationCommunicationTypes")]
    public virtual CrmCommunicationType CommunicationType { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("CrmBuyerCommunications")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("CrmBuyerCommunicationEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CrmBuyerCommunications")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("NextCommunicationTypeId")]
    [InverseProperty("CrmBuyerCommunicationNextCommunicationTypes")]
    public virtual CrmCommunicationType? NextCommunicationType { get; set; }

    [ForeignKey("StatusId")]
    [InverseProperty("CrmBuyerCommunications")]
    public virtual CrmBuyerStatus Status { get; set; } = null!;
}
