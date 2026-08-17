using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Index("Name", Name = "NonClusteredIndex-20150601-141934")]
[Index("AccountsId", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150601-141947")]
public partial class Account
{
    [Key]
    public long AccountsId { get; set; }

    public int AccGroupId { get; set; }

    public long AccSubGroupId { get; set; }

    public long ControlAccountId { get; set; }

    public long SubsidiaryAccountId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime OpeningDate { get; set; }

    public double OpeningBalance { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string BalanceType { get; set; } = null!;

    [StringLength(16)]
    [Unicode(false)]
    public string StatementType { get; set; } = null!;

    public long CompanyId { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Notes { get; set; }

    public long LocationId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? CurrencyRate { get; set; }

    [Required]
    public bool? IsActive { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AccountsAnalysis { get; set; }

    [Column("CashFlowCatID")]
    public long? CashFlowCatId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BalancingOnCashFlow { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReSetCurrencyDate { get; set; }

    public double? ReSetCurrencyRate { get; set; }

    [ForeignKey("AccGroupId")]
    [InverseProperty("Accounts")]
    public virtual AccGroup AccGroup { get; set; } = null!;

    [ForeignKey("AccSubGroupId")]
    [InverseProperty("Accounts")]
    public virtual AccSubGroup AccSubGroup { get; set; } = null!;

    [InverseProperty("Accounts")]
    public virtual ICollection<AccountsAnalysisHeadAssign> AccountsAnalysisHeadAssigns { get; } = new List<AccountsAnalysisHeadAssign>();

    [InverseProperty("AccountHead")]
    public virtual ICollection<AccountsBudgetDetail> AccountsBudgetDetails { get; } = new List<AccountsBudgetDetail>();

    [InverseProperty("Accounts")]
    public virtual ICollection<AccountsUserSecurity> AccountsUserSecurities { get; } = new List<AccountsUserSecurity>();

    [InverseProperty("Accounts")]
    public virtual ICollection<Bank> BankAccounts { get; } = new List<Bank>();

    [InverseProperty("DutyAccountNavigation")]
    public virtual ICollection<Bank> BankDutyAccountNavigations { get; } = new List<Bank>();

    [InverseProperty("LcaccountNavigation")]
    public virtual ICollection<Bank> BankLcaccountNavigations { get; } = new List<Bank>();

    [InverseProperty("LtraccountNavigation")]
    public virtual ICollection<Bank> BankLtraccountNavigations { get; } = new List<Bank>();

    [ForeignKey("CashFlowCatId")]
    [InverseProperty("Accounts")]
    public virtual CashFlowCategorySetup? CashFlowCat { get; set; }

    [InverseProperty("Accounts")]
    public virtual ICollection<ChargeType> ChargeTypes { get; } = new List<ChargeType>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Accounts")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Accounts")]
    public virtual ICollection<ContraAccount> ContraAccountAccounts { get; } = new List<ContraAccount>();

    [InverseProperty("Contra")]
    public virtual ICollection<ContraAccount> ContraAccountContras { get; } = new List<ContraAccount>();

    [ForeignKey("ControlAccountId")]
    [InverseProperty("Accounts")]
    public virtual ControlAccount ControlAccount { get; set; } = null!;

    [InverseProperty("PayableAccountNavigation")]
    public virtual ICollection<CostSheetBc> CostSheetBcs { get; } = new List<CostSheetBc>();

    [InverseProperty("Cnfaccount")]
    public virtual ICollection<CostSheetCnf> CostSheetCnfs { get; } = new List<CostSheetCnf>();

    [InverseProperty("FreightAccount")]
    public virtual ICollection<CostSheetFreight> CostSheetFreights { get; } = new List<CostSheetFreight>();

    [InverseProperty("PayableAccountNavigation")]
    public virtual ICollection<CostSheetIn> CostSheetIns { get; } = new List<CostSheetIn>();

    [InverseProperty("Sgaccount")]
    public virtual ICollection<CostSheetPsisg> CostSheetPsisgs { get; } = new List<CostSheetPsisg>();

    [InverseProperty("Accounts")]
    public virtual ICollection<DailyLedger> DailyLedgers { get; } = new List<DailyLedger>();

    [InverseProperty("Accounts")]
    public virtual ICollection<DistributorAndAccountsHeadAssignHistory> DistributorAndAccountsHeadAssignHistories { get; } = new List<DistributorAndAccountsHeadAssignHistory>();

    [InverseProperty("Accounts")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPayments { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [InverseProperty("Accounts")]
    public virtual ICollection<Employee> Employees { get; } = new List<Employee>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("Accounts")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("Accounts")]
    public virtual ICollection<EventLedgerDetail> EventLedgerDetails { get; } = new List<EventLedgerDetail>();

    [InverseProperty("AccountHeadVoucher")]
    public virtual ICollection<FixedAsset> FixedAssetAccountHeadVouchers { get; } = new List<FixedAsset>();

    [InverseProperty("AccumulatedDepreciationHead")]
    public virtual ICollection<FixedAsset> FixedAssetAccumulatedDepreciationHeads { get; } = new List<FixedAsset>();

    [InverseProperty("DepreciationHead")]
    public virtual ICollection<FixedAsset> FixedAssetDepreciationHeads { get; } = new List<FixedAsset>();

    [ForeignKey("LocationId")]
    [InverseProperty("Accounts")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Accounts")]
    public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

    [InverseProperty("Accounts")]
    public virtual ICollection<ProjectTaskOhexe> ProjectTaskOhexes { get; } = new List<ProjectTaskOhexe>();

    [InverseProperty("Accounts")]
    public virtual ICollection<ProjectTaskOh> ProjectTaskOhs { get; } = new List<ProjectTaskOh>();

    [InverseProperty("Accounts")]
    public virtual ICollection<SecurityActivityUserAccountsHead> SecurityActivityUserAccountsHeads { get; } = new List<SecurityActivityUserAccountsHead>();

    [InverseProperty("Accounts")]
    public virtual ICollection<SpareAddOn> SpareAddOns { get; } = new List<SpareAddOn>();

    [ForeignKey("SubsidiaryAccountId")]
    [InverseProperty("Accounts")]
    public virtual SubsidiaryAccount SubsidiaryAccount { get; set; } = null!;

    [InverseProperty("Accounts")]
    public virtual ICollection<VehicleExpense> VehicleExpenses { get; } = new List<VehicleExpense>();

    [InverseProperty("Accounts")]
    public virtual ICollection<VehicleMovementDetailOverHead> VehicleMovementDetailOverHeads { get; } = new List<VehicleMovementDetailOverHead>();

    [InverseProperty("Accounts")]
    public virtual ICollection<VoucherDetail> VoucherDetails { get; } = new List<VoucherDetail>();

    [InverseProperty("Accounts")]
    public virtual ICollection<VoucherMatchingDetail> VoucherMatchingDetails { get; } = new List<VoucherMatchingDetail>();
}
