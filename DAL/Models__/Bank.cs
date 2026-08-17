using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Bank")]
[Index("BankId", "BankName", "AccountsId", "CompanyId", Name = "Ind")]
[Index("BankName", "CompanyId", Name = "Ind1")]
public partial class Bank
{
    [Key]
    public long BankId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string BankName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? AccountNo { get; set; }

    public long? AccountsId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Address1 { get; set; } = null!;

    [StringLength(10)]
    public string? Address2 { get; set; }

    public long CountryId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Phone { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? CellPhone { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? InterestMarge { get; set; }

    [Column("LCAccount")]
    public long? Lcaccount { get; set; }

    [Column("LTRAccount")]
    public long? Ltraccount { get; set; }

    public long? DutyAccount { get; set; }

    public bool ChequeSendingBank { get; set; }

    public long CompanyId { get; set; }

    public long EnteredBy { get; set; }

    public long? PrincipalBankId { get; set; }

    public long? AsBankId { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("BankAccounts")]
    public virtual Account? Accounts { get; set; }

    [ForeignKey("AsBankId")]
    [InverseProperty("InverseAsBank")]
    public virtual Bank? AsBank { get; set; }

    [InverseProperty("Bank")]
    public virtual ICollection<BankExpense> BankExpenses { get; } = new List<BankExpense>();

    [InverseProperty("Bank")]
    public virtual ICollection<BuyerAgreementCredit> BuyerAgreementCredits { get; } = new List<BuyerAgreementCredit>();

    [InverseProperty("RegularBank")]
    public virtual ICollection<BuyerFinancial> BuyerFinancials { get; } = new List<BuyerFinancial>();

    [InverseProperty("Bank")]
    public virtual ICollection<ChequeAwbpayment> ChequeAwbpayments { get; } = new List<ChequeAwbpayment>();

    [InverseProperty("Bank")]
    public virtual ICollection<ChequeAwb> ChequeAwbs { get; } = new List<ChequeAwb>();

    [InverseProperty("Bank")]
    public virtual ICollection<ChequeBook> ChequeBooks { get; } = new List<ChequeBook>();

    [InverseProperty("Bank")]
    public virtual ICollection<ChequeDetail> ChequeDetailBanks { get; } = new List<ChequeDetail>();

    [InverseProperty("Bank")]
    public virtual ICollection<ChequeDetailPayment> ChequeDetailPaymentBanks { get; } = new List<ChequeDetailPayment>();

    [InverseProperty("SendBank")]
    public virtual ICollection<ChequeDetailPayment> ChequeDetailPaymentSendBanks { get; } = new List<ChequeDetailPayment>();

    [InverseProperty("PosmachineBank")]
    public virtual ICollection<ChequeDetail> ChequeDetailPosmachineBanks { get; } = new List<ChequeDetail>();

    [InverseProperty("SendBank")]
    public virtual ICollection<ChequeDetail> ChequeDetailSendBanks { get; } = new List<ChequeDetail>();

    [InverseProperty("Bank")]
    public virtual ICollection<ChequeHistory> ChequeHistoryBanks { get; } = new List<ChequeHistory>();

    [InverseProperty("SendBank")]
    public virtual ICollection<ChequeHistory> ChequeHistorySendBanks { get; } = new List<ChequeHistory>();

    [InverseProperty("DepositedBank")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Banks")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("BankGuranteeBank")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisions { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("BankGuranteeBank")]
    public virtual ICollection<CorpQuotation> CorpQuotations { get; } = new List<CorpQuotation>();

    [InverseProperty("ImporterBank")]
    public virtual ICollection<CostSheet> CostSheetImporterBanks { get; } = new List<CostSheet>();

    [InverseProperty("SupplierBank")]
    public virtual ICollection<CostSheet> CostSheetSupplierBanks { get; } = new List<CostSheet>();

    [ForeignKey("CountryId")]
    [InverseProperty("Banks")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("DutyAccount")]
    [InverseProperty("BankDutyAccountNavigations")]
    public virtual Account? DutyAccountNavigation { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("Banks")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("IssueToBankNavigation")]
    public virtual ICollection<ExportLc> ExportLcIssueToBankNavigations { get; } = new List<ExportLc>();

    [InverseProperty("IssuingBankNavigation")]
    public virtual ICollection<ExportLc> ExportLcIssuingBankNavigations { get; } = new List<ExportLc>();

    [InverseProperty("Bank")]
    public virtual ICollection<Fdrsetup> Fdrsetups { get; } = new List<Fdrsetup>();

    [InverseProperty("AsBank")]
    public virtual ICollection<Bank> InverseAsBank { get; } = new List<Bank>();

    [InverseProperty("PrincipalBank")]
    public virtual ICollection<Bank> InversePrincipalBank { get; } = new List<Bank>();

    [ForeignKey("Lcaccount")]
    [InverseProperty("BankLcaccountNavigations")]
    public virtual Account? LcaccountNavigation { get; set; }

    [ForeignKey("Ltraccount")]
    [InverseProperty("BankLtraccountNavigations")]
    public virtual Account? LtraccountNavigation { get; set; }

    [InverseProperty("DepositedBank")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [InverseProperty("Bank")]
    public virtual ICollection<PreImportIn> PreImportIns { get; } = new List<PreImportIn>();

    [ForeignKey("PrincipalBankId")]
    [InverseProperty("InversePrincipalBank")]
    public virtual Bank? PrincipalBank { get; set; }

    [InverseProperty("Bank")]
    public virtual ICollection<VoucherDetailCheque> VoucherDetailCheques { get; } = new List<VoucherDetailCheque>();
}
