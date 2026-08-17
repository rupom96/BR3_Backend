using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ExportLC")]
public partial class ExportLc
{
    [Key]
    [Column("ExportLCId")]
    public long ExportLcid { get; set; }

    public long BuyerId { get; set; }

    [Column("B2BBuyerId")]
    public long? B2bbuyerId { get; set; }

    [Column("LCNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string Lcno { get; set; } = null!;

    [Column("LCDate", TypeName = "datetime")]
    public DateTime Lcdate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ShipmentDate { get; set; }

    [Column("LCExpiryDate", TypeName = "datetime")]
    public DateTime? LcexpiryDate { get; set; }

    [Column("LCAmmendment")]
    public double Lcammendment { get; set; }

    [Column("B2BLCNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string? B2blcno { get; set; }

    [Column("B2BLCDate", TypeName = "datetime")]
    public DateTime? B2blcdate { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SalesConfirmationNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? VessalName { get; set; }

    [Column("BOEDate", TypeName = "datetime")]
    public DateTime? Boedate { get; set; }

    [Column("CustomerSuggestedETD", TypeName = "datetime")]
    public DateTime? CustomerSuggestedEtd { get; set; }

    [Column("IRCNo")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Ircno { get; set; }

    public long IssuingBank { get; set; }

    public long? IssueToBank { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Applicant { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? AdvisingRefNo { get; set; }

    [Column("LCAdvisingCommission")]
    public double LcadvisingCommission { get; set; }

    [Column("LCTotal")]
    public double Lctotal { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDateTime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AmendmentDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ExportContainerNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExportContainerDate { get; set; }

    [Column("BOETimeLimit")]
    public int? BoetimeLimit { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CommercialInvoiceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CommercialInvoiceDate { get; set; }

    public long? PortOfLoadingId { get; set; }

    public long? PortOfDischargeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DocSentToParty { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PartyAcceptanceDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BankSubmissionDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BankAcceptance { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? MaturityDate { get; set; }

    [ForeignKey("B2bbuyerId")]
    [InverseProperty("ExportLcB2bbuyers")]
    public virtual Buyer? B2bbuyer { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ExportLcBuyers")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("ExportLcs")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("ExportLcs")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("ExportLc")]
    public virtual ICollection<ExportLcdetail> ExportLcdetails { get; } = new List<ExportLcdetail>();

    [ForeignKey("IssueToBank")]
    [InverseProperty("ExportLcIssueToBankNavigations")]
    public virtual Bank? IssueToBankNavigation { get; set; }

    [ForeignKey("IssuingBank")]
    [InverseProperty("ExportLcIssuingBankNavigations")]
    public virtual Bank IssuingBankNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ExportLcs")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PortOfDischargeId")]
    [InverseProperty("ExportLcPortOfDischarges")]
    public virtual PortInformation? PortOfDischarge { get; set; }

    [ForeignKey("PortOfLoadingId")]
    [InverseProperty("ExportLcPortOfLoadings")]
    public virtual PortInformation? PortOfLoading { get; set; }
}
