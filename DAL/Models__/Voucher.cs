using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Voucher")]
[Index("Approved", "CompanyId", "Date", Name = "APCD")]
[Index("CompanyId", "VoucherNo", Name = "Ind")]
[Index("VoucherNo", "Date", "LocationId", "CompanyId", Name = "Ind3")]
[Index("Posted", "CompanyId", "Date", Name = "PADC")]
[Index("Cancelled", "CompanyId", "Date", Name = "VCSA")]
public partial class Voucher
{
    [Key]
    public Guid VoucherId { get; set; }

    [StringLength(50)]
    public string VoucherNo { get; set; } = null!;

    [Column(TypeName = "smalldatetime")]
    public DateTime Date { get; set; }

    [Column(TypeName = "ntext")]
    public string Description { get; set; } = null!;

    public long PreparedBy { get; set; }

    public bool? Posted { get; set; }

    public long? PostedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PostingDate { get; set; }

    public bool? Cancelled { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    public long? CancelledBy { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long? ProjectId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string VoucherType { get; set; } = null!;

    public double CurrencyRate { get; set; }

    public bool? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    [InverseProperty("Voucher")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [ForeignKey("ApprovedBy")]
    [InverseProperty("VoucherApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [InverseProperty("Voucher")]
    public virtual ICollection<AssetDepreciation> AssetDepreciations { get; } = new List<AssetDepreciation>();

    [InverseProperty("Voucher")]
    public virtual ICollection<AssetDisposal> AssetDisposals { get; } = new List<AssetDisposal>();

    [InverseProperty("Voucher")]
    public virtual ICollection<BadstockAdjustment> BadstockAdjustments { get; } = new List<BadstockAdjustment>();

    [ForeignKey("CancelledBy")]
    [InverseProperty("VoucherCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [InverseProperty("Voucher")]
    public virtual ICollection<ChallanOrder> ChallanOrders { get; } = new List<ChallanOrder>();

    [InverseProperty("Voucher")]
    public virtual ICollection<ChallanReturn> ChallanReturns { get; } = new List<ChallanReturn>();

    [InverseProperty("Voucher")]
    public virtual ICollection<ChequeHistory> ChequeHistories { get; } = new List<ChequeHistory>();

    [InverseProperty("Voucher")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Vouchers")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Blcvoucher")]
    public virtual ICollection<CostSheetBlcltr> CostSheetBlcltrBlcvouchers { get; } = new List<CostSheetBlcltr>();

    [InverseProperty("TropeningVoucher")]
    public virtual ICollection<CostSheetBlcltr> CostSheetBlcltrTropeningVouchers { get; } = new List<CostSheetBlcltr>();

    [InverseProperty("CnfpaymentVoucher")]
    public virtual ICollection<CostSheetCnf> CostSheetCnfs { get; } = new List<CostSheetCnf>();

    [InverseProperty("DutyPaymentVoucher")]
    public virtual ICollection<CostSheetDuty> CostSheetDuties { get; } = new List<CostSheetDuty>();

    [InverseProperty("FreightPaymentVoucher")]
    public virtual ICollection<CostSheetFreight> CostSheetFreights { get; } = new List<CostSheetFreight>();

    [InverseProperty("InsuranceAdvanceVoucher")]
    public virtual ICollection<CostSheetIn> CostSheetIns { get; } = new List<CostSheetIn>();

    [InverseProperty("PaymentVoucher")]
    public virtual ICollection<CostSheetLimdetail> CostSheetLimdetails { get; } = new List<CostSheetLimdetail>();

    [InverseProperty("SgpaymentVoucher")]
    public virtual ICollection<CostSheetPsisg> CostSheetPsisgs { get; } = new List<CostSheetPsisg>();

    [InverseProperty("Voucher")]
    public virtual ICollection<CreditNote> CreditNotes { get; } = new List<CreditNote>();

    [InverseProperty("Voucher")]
    public virtual ICollection<DebitNote> DebitNotes { get; } = new List<DebitNote>();

    [InverseProperty("Voucher")]
    public virtual ICollection<EmployeeGeneratedSalary> EmployeeGeneratedSalaries { get; } = new List<EmployeeGeneratedSalary>();

    [InverseProperty("Voucher")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPayments { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [InverseProperty("Voucher")]
    public virtual ICollection<FixedAsset> FixedAssets { get; } = new List<FixedAsset>();

    [InverseProperty("Voucher")]
    public virtual ICollection<Grn> Grns { get; } = new List<Grn>();

    [ForeignKey("LocationId")]
    [InverseProperty("Vouchers")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Voucher")]
    public virtual ICollection<LpurchaseIn> LpurchaseIns { get; } = new List<LpurchaseIn>();

    [InverseProperty("Voucher")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [ForeignKey("PostedBy")]
    [InverseProperty("VoucherPostedByNavigations")]
    public virtual SecurityUser? PostedByNavigation { get; set; }

    [InverseProperty("Voucher")]
    public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

    [ForeignKey("PreparedBy")]
    [InverseProperty("VoucherPreparedByNavigations")]
    public virtual SecurityUser PreparedByNavigation { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("Vouchers")]
    public virtual Project? Project { get; set; }

    [InverseProperty("Voucher")]
    public virtual ICollection<PurchaseReturn> PurchaseReturns { get; } = new List<PurchaseReturn>();

    [InverseProperty("Voucher")]
    public virtual ICollection<Rmaadjustment> Rmaadjustments { get; } = new List<Rmaadjustment>();

    [InverseProperty("Voucher")]
    public virtual ICollection<RmastockAdjustment> RmastockAdjustments { get; } = new List<RmastockAdjustment>();

    [InverseProperty("Voucher")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();

    [InverseProperty("Voucher")]
    public virtual ICollection<SalesReturn> SalesReturns { get; } = new List<SalesReturn>();

    [InverseProperty("Voucher")]
    public virtual ICollection<StockAdjustment> StockAdjustments { get; } = new List<StockAdjustment>();

    [InverseProperty("Voucher")]
    public virtual ICollection<StockTransfer> StockTransfers { get; } = new List<StockTransfer>();

    [InverseProperty("Voucher")]
    public virtual ICollection<VoucherDetailCheque> VoucherDetailCheques { get; } = new List<VoucherDetailCheque>();

    [InverseProperty("Voucher")]
    public virtual ICollection<VoucherDetail> VoucherDetails { get; } = new List<VoucherDetail>();

    [InverseProperty("Voucher")]
    public virtual ICollection<YearEndClosing> YearEndClosings { get; } = new List<YearEndClosing>();
}
