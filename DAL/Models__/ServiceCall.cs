using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Service_Call")]
public partial class ServiceCall
{
    [Key]
    public long ServiceCallId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CallNo { get; set; }

    public long? CallTypeId { get; set; }

    public long? SectionId { get; set; }

    public long? ProductGroupId { get; set; }

    public long? ProductId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateTime { get; set; }

    public long? ReceivedBy { get; set; }

    public long? EnteredBy { get; set; }

    public long? BuyerId { get; set; }

    public long? EndUserId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Reference { get; set; }

    public bool? Vip { get; set; }

    public bool? RepeatCall { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ServiceSiteAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SitePhoneNo { get; set; }

    public long? ServiceArea { get; set; }

    [StringLength(10)]
    public string? VoiceChatPath { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? VoiceClipPath { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? CallDuration { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndTime { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? AdditionalNote { get; set; }

    public long? RelatedCallId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AllocationDateTime { get; set; }

    public long? LocationId { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CallReceiveLat { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CallReceiveLong { get; set; }

    public double? DirectCost { get; set; }

    public double? SpareCost { get; set; }

    public double? OtherCost { get; set; }

    public double? ConveyanceClaimAmount { get; set; }

    public double? ServiceClaimAmount { get; set; }

    public double? SpareClaimAmount { get; set; }

    public double? ConveyaceSettledAmount { get; set; }

    public double? ServiceSettledAmout { get; set; }

    public double? SpareSettledAmount { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? CurrentServiceStage { get; set; }

    public long? CurrentServiceTrackId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Incomplete { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? CashReceived { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? InvoiceDate { get; set; }

    public bool? Fixed { get; set; }

    public long? ComplainTypeId { get; set; }

    public long? CourierServiceId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SlipNo { get; set; }

    public double? AdditionalCharge { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? OriginaInvoiceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OriginalInvoiceDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FollowUpDate { get; set; }

    [InverseProperty("ServiceCall")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [ForeignKey("CompanyId")]
    [InverseProperty("ServiceCalls")]
    public virtual Company? Company { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("ServiceCalls")]
    public virtual Location? Location { get; set; }

    [InverseProperty("ServiceCall")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();
}
