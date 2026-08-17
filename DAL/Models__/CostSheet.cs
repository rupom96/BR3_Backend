using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet")]
[Index("CostSheetId", "ImportNo", "ImportDate", "ImporterBankId", "Approved", "LocationId", "CompanyId", Name = "NonClusteredIndex-20150531-134001")]
[Index("ImportDate", "ImporterBankId", "SupplierBankId", Name = "NonClusteredIndex-20150531-134026")]
public partial class CostSheet
{
    [Key]
    public long CostSheetId { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string ImportNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ImportDate { get; set; }

    public long ImporterId { get; set; }

    public long? ImporterBankId { get; set; }

    public long? SupplierBankId { get; set; }

    public long EnteredBy { get; set; }

    [Column("PInvoiceId")]
    public long PinvoiceId { get; set; }

    public double InvoiceValue { get; set; }

    public double ExRateInv { get; set; }

    public double InvoiceValueS { get; set; }

    public double? TaxInvoiceValue { get; set; }

    [Column("ExRateTI")]
    public double? ExRateTi { get; set; }

    public double? TaxInvoiceValueS { get; set; }

    [Column("LCNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string Lcno { get; set; } = null!;

    [Column("LCDate", TypeName = "datetime")]
    public DateTime? Lcdate { get; set; }

    [Column("LCValue")]
    public double? Lcvalue { get; set; }

    [Column("ExRateLCValue")]
    public double? ExRateLcvalue { get; set; }

    [Column("LCValueS")]
    public double? LcvalueS { get; set; }

    [Column("LIMLTRNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Limltrno { get; set; }

    [Column("LIMLTRAmount")]
    public double? Limltramount { get; set; }

    public double? MarginAmount { get; set; }

    [Column("DirectPaymentFC")]
    public double? DirectPaymentFc { get; set; }

    public double? BankCharge { get; set; }

    public double? Insurance { get; set; }

    public double? FreightCharge { get; set; }

    [Column("CNFCharge")]
    public double? Cnfcharge { get; set; }

    public double? Duty { get; set; }

    [Column("BLCInterest")]
    public double? Blcinterest { get; set; }

    [Column("LIMLTRInterest")]
    public double? Limltrinterest { get; set; }

    public double? Miscellaneous { get; set; }

    public double? Profit { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [Column("LCClosed")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Lcclosed { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public double? TransportCharge { get; set; }

    public double? HandlingCharge { get; set; }

    [Column("BSTICharge")]
    public double? Bsticharge { get; set; }

    public double? PortDamarage { get; set; }

    [Column("PrimaryLCValue")]
    public double PrimaryLcvalue { get; set; }

    [Column("LCShipmentDate", TypeName = "datetime")]
    public DateTime? LcshipmentDate { get; set; }

    [Column("LCExpiryDate", TypeName = "datetime")]
    public DateTime? LcexpiryDate { get; set; }

    [Column("ETA", TypeName = "datetime")]
    public DateTime? Eta { get; set; }

    [Column("ETD", TypeName = "datetime")]
    public DateTime? Etd { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? VesselName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BlNo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ProductionNo { get; set; }

    [Column("LTRInterest")]
    public double? Ltrinterest { get; set; }

    public double? OtherExpenses { get; set; }

    [Column("LTRDueDate", TypeName = "datetime")]
    public DateTime? LtrdueDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? MonitoringStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AmmendmentDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? BillOfEntryNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BillOfEntryDate { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CostSheetApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("CostSheetCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CostSheets")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetBc> CostSheetBcs { get; } = new List<CostSheetBc>();

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetBlcltr> CostSheetBlcltrs { get; } = new List<CostSheetBlcltr>();

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetCnf> CostSheetCnfs { get; } = new List<CostSheetCnf>();

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetDuty> CostSheetDuties { get; } = new List<CostSheetDuty>();

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetFreight> CostSheetFreights { get; } = new List<CostSheetFreight>();

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetIn> CostSheetIns { get; } = new List<CostSheetIn>();

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetLimdetail> CostSheetLimdetails { get; } = new List<CostSheetLimdetail>();

    [InverseProperty("CostSheet")]
    public virtual ICollection<CostSheetPsisg> CostSheetPsisgs { get; } = new List<CostSheetPsisg>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("CostSheetEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("ImporterId")]
    [InverseProperty("CostSheets")]
    public virtual AllCompany Importer { get; set; } = null!;

    [ForeignKey("ImporterBankId")]
    [InverseProperty("CostSheetImporterBanks")]
    public virtual Bank? ImporterBank { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("CostSheets")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PinvoiceId")]
    [InverseProperty("CostSheets")]
    public virtual Pinvoice Pinvoice { get; set; } = null!;

    [ForeignKey("SupplierBankId")]
    [InverseProperty("CostSheetSupplierBanks")]
    public virtual Bank? SupplierBank { get; set; }
}
