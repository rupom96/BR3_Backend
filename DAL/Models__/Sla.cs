using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SLA")]
public partial class Sla
{
    [Key]
    [Column("SLAId")]
    public long Slaid { get; set; }

    public long BuyerId { get; set; }

    [Column("SLAStartDate", TypeName = "datetime")]
    public DateTime? SlastartDate { get; set; }

    [Column("SLAEndDate", TypeName = "datetime")]
    public DateTime? SlaendDate { get; set; }

    [Column("SLAStartTime")]
    [StringLength(50)]
    [Unicode(false)]
    public string? SlastartTime { get; set; }

    [Column("SLAEndTime")]
    [StringLength(50)]
    [Unicode(false)]
    public string? SlaendTime { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string TermsAndConditions { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDate { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public int? ServiceEnsureTime { get; set; }

    public int? MaximumDiscountTime { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Severity { get; set; } = null!;

    public byte[]? Attachment { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DonwntimeCalculation { get; set; }

    public short? Uptime { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? CalculateOn { get; set; }

    public Guid? SalesOrderId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SupportType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SupportPriorityLevel { get; set; }

    [Column("CRM_BuyerSurveyDetailId")]
    public long? CrmBuyerSurveyDetailId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("Slas")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("SlaCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Slas")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CrmBuyerSurveyDetailId")]
    [InverseProperty("Slas")]
    public virtual CrmBuyerSurveyDetail? CrmBuyerSurveyDetail { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("SlaEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Slas")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("Slas")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [InverseProperty("Sla")]
    public virtual ICollection<Sladay> Sladays { get; } = new List<Sladay>();
}
