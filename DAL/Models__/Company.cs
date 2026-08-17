using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Company")]
public partial class Company
{
    [Key]
    public long CompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string Address { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Phone { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("URL")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Url { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string CurrencySign { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string CurrencyFormat { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string CommaSeparator { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? CostUpdated { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastClosing { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OpeningDate { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string BaseCurrency { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string? SecondaryCurrency { get; set; }

    public double? ConversionRate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FinancialYear { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? BuyerUpdated { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SupplierUpdated { get; set; }

    public long CountryId { get; set; }

    [Column(TypeName = "image")]
    public byte[]? CmpLogo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TimeZoneName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TimeZoneKey { get; set; }

    [Column("ParentCompanyYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string ParentCompanyYn { get; set; } = null!;

    public long? ParentCompanyId { get; set; }

    [Column("TINNo")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Tinno { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TaxCircle { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? VatRegNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    public long? LanguageId { get; set; }

    public byte[]? CompanyLogo { get; set; }

    public double? OverDueInterestPerInvoiceMonthly { get; set; }

    public double? ChequeDishonorCharge { get; set; }

    [StringLength(200)]
    public string? NameBangla { get; set; }

    [StringLength(300)]
    public string? AddressBangla { get; set; }

    public long? BusinessTypeId { get; set; }

    [Column("IRCNo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Ircno { get; set; }

    [Column("BINNo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Binno { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? VatRatio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastSafeMode { get; set; }

    public long? FinancialActivityId { get; set; }

    public long? FinancialSubActivityId { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<AccGroup> AccGroups { get; } = new List<AccGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<Account> Accounts { get; } = new List<Account>();

    [InverseProperty("Company")]
    public virtual ICollection<AccountsAnalysisGroup> AccountsAnalysisGroups { get; } = new List<AccountsAnalysisGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<AccountsAnalysisHead> AccountsAnalysisHeads { get; } = new List<AccountsAnalysisHead>();

    [InverseProperty("Company")]
    public virtual ICollection<AccountsAnalysisTransaction> AccountsAnalysisTransactions { get; } = new List<AccountsAnalysisTransaction>();

    [InverseProperty("Company")]
    public virtual ICollection<AccountsBudget> AccountsBudgets { get; } = new List<AccountsBudget>();

    [InverseProperty("Company")]
    public virtual ICollection<AccountsUserSecurity> AccountsUserSecurities { get; } = new List<AccountsUserSecurity>();

    [InverseProperty("Company")]
    public virtual ICollection<AdjustmentNo> AdjustmentNos { get; } = new List<AdjustmentNo>();

    [InverseProperty("AdjustmentRequisitionFromNavigation")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitionAdjustmentRequisitionFromNavigations { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("AdjustmentRequisitionToNavigation")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitionAdjustmentRequisitionToNavigations { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("Company")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitionCompanies { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("Company")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [InverseProperty("Company")]
    public virtual ICollection<Alert> Alerts { get; } = new List<Alert>();

    [InverseProperty("Company")]
    public virtual ICollection<AllCompany> AllCompanyCompanies { get; } = new List<AllCompany>();

    [InverseProperty("SisterConcernNavigation")]
    public virtual ICollection<AllCompany> AllCompanySisterConcernNavigations { get; } = new List<AllCompany>();

    [InverseProperty("Company")]
    public virtual ICollection<Area> Areas { get; } = new List<Area>();

    [InverseProperty("Company")]
    public virtual ICollection<AssetDepreciation> AssetDepreciations { get; } = new List<AssetDepreciation>();

    [InverseProperty("Company")]
    public virtual ICollection<AssetDisposal> AssetDisposals { get; } = new List<AssetDisposal>();

    [InverseProperty("Company")]
    public virtual ICollection<AssetGroup> AssetGroups { get; } = new List<AssetGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<BadStock> BadStocks { get; } = new List<BadStock>();

    [InverseProperty("Company")]
    public virtual ICollection<BadstockAdjustment> BadstockAdjustments { get; } = new List<BadstockAdjustment>();

    [InverseProperty("Company")]
    public virtual ICollection<BankAccountType> BankAccountTypes { get; } = new List<BankAccountType>();

    [InverseProperty("Company")]
    public virtual ICollection<BankExpense> BankExpenses { get; } = new List<BankExpense>();

    [InverseProperty("Company")]
    public virtual ICollection<Bank> Banks { get; } = new List<Bank>();

    [InverseProperty("Company")]
    public virtual ICollection<Bearer> Bearers { get; } = new List<Bearer>();

    [InverseProperty("Company")]
    public virtual ICollection<BiznessEventActionRole> BiznessEventActionRoles { get; } = new List<BiznessEventActionRole>();

    [InverseProperty("Company")]
    public virtual ICollection<BiznessEventActionUser> BiznessEventActionUsers { get; } = new List<BiznessEventActionUser>();

    [InverseProperty("Company")]
    public virtual ICollection<BiznessEventDetail> BiznessEventDetails { get; } = new List<BiznessEventDetail>();

    [InverseProperty("Company")]
    public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

    [InverseProperty("Company")]
    public virtual ICollection<BookingSold> BookingSolds { get; } = new List<BookingSold>();

    [InverseProperty("Company")]
    public virtual ICollection<Brand> Brands { get; } = new List<Brand>();

    [InverseProperty("Company")]
    public virtual ICollection<Brfeature> Brfeatures { get; } = new List<Brfeature>();

    [ForeignKey("BusinessTypeId")]
    [InverseProperty("Companies")]
    public virtual BusinessType? BusinessType { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<BuyerAdditional> BuyerAdditionals { get; } = new List<BuyerAdditional>();

    [InverseProperty("AsCompany")]
    public virtual ICollection<Buyer> BuyerAsCompanies { get; } = new List<Buyer>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerBooking> BuyerBookings { get; } = new List<BuyerBooking>();

    [InverseProperty("Company")]
    public virtual ICollection<Buyer> BuyerCompanies { get; } = new List<Buyer>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerCreditManagementPg> BuyerCreditManagementPgs { get; } = new List<BuyerCreditManagementPg>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerDepartment> BuyerDepartments { get; } = new List<BuyerDepartment>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerDesignation> BuyerDesignations { get; } = new List<BuyerDesignation>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerGrading> BuyerGradings { get; } = new List<BuyerGrading>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerGroup> BuyerGroups { get; } = new List<BuyerGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerLedgerGroupAssign> BuyerLedgerGroupAssigns { get; } = new List<BuyerLedgerGroupAssign>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerLedgerGroup> BuyerLedgerGroups { get; } = new List<BuyerLedgerGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerMedicalRequest> BuyerMedicalRequests { get; } = new List<BuyerMedicalRequest>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerMonthlyBalance> BuyerMonthlyBalances { get; } = new List<BuyerMonthlyBalance>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerOverDueInterestLogDetail> BuyerOverDueInterestLogDetails { get; } = new List<BuyerOverDueInterestLogDetail>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerOverDueInterestLog> BuyerOverDueInterestLogs { get; } = new List<BuyerOverDueInterestLog>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerSection> BuyerSections { get; } = new List<BuyerSection>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerSubGroup> BuyerSubGroups { get; } = new List<BuyerSubGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerType> BuyerTypes { get; } = new List<BuyerType>();

    [InverseProperty("Company")]
    public virtual ICollection<BuyerUnverified> BuyerUnverifieds { get; } = new List<BuyerUnverified>();

    [InverseProperty("Company")]
    public virtual ICollection<CampaignType> CampaignTypes { get; } = new List<CampaignType>();

    [InverseProperty("Company")]
    public virtual ICollection<Campaign> Campaigns { get; } = new List<Campaign>();

    [InverseProperty("Company")]
    public virtual ICollection<Capacity> Capacities { get; } = new List<Capacity>();

    [InverseProperty("Company")]
    public virtual ICollection<Caption> Captions { get; } = new List<Caption>();

    [InverseProperty("Company")]
    public virtual ICollection<CashAndBankIdentification> CashAndBankIdentifications { get; } = new List<CashAndBankIdentification>();

    [InverseProperty("Company")]
    public virtual ICollection<CashFlowCategorySetup> CashFlowCategorySetups { get; } = new List<CashFlowCategorySetup>();

    [InverseProperty("Company")]
    public virtual ICollection<Category> Categories { get; } = new List<Category>();

    [InverseProperty("Company")]
    public virtual ICollection<ChallanOrder> ChallanOrders { get; } = new List<ChallanOrder>();

    [InverseProperty("Company")]
    public virtual ICollection<ChallanReturn> ChallanReturns { get; } = new List<ChallanReturn>();

    [InverseProperty("Company")]
    public virtual ICollection<ChallanStock> ChallanStocks { get; } = new List<ChallanStock>();

    [InverseProperty("Company")]
    public virtual ICollection<ChargeType> ChargeTypes { get; } = new List<ChargeType>();

    [InverseProperty("Company")]
    public virtual ICollection<ChequeAwbpayment> ChequeAwbpayments { get; } = new List<ChequeAwbpayment>();

    [InverseProperty("Company")]
    public virtual ICollection<ChequeAwb> ChequeAwbs { get; } = new List<ChequeAwb>();

    [InverseProperty("Company")]
    public virtual ICollection<ChequePrintHistory> ChequePrintHistories { get; } = new List<ChequePrintHistory>();

    [InverseProperty("Company")]
    public virtual ICollection<CollectionNo> CollectionNos { get; } = new List<CollectionNo>();

    [InverseProperty("Company")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [InverseProperty("Company")]
    public virtual ICollection<Color> Colors { get; } = new List<Color>();

    [InverseProperty("Company")]
    public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

    [InverseProperty("Company")]
    public virtual ICollection<ComplainReceived> ComplainReceiveds { get; } = new List<ComplainReceived>();

    [InverseProperty("Company")]
    public virtual ICollection<ConditionalCreditLimitRequisition> ConditionalCreditLimitRequisitions { get; } = new List<ConditionalCreditLimitRequisition>();

    [InverseProperty("Company")]
    public virtual ICollection<ConditionalLimit> ConditionalLimits { get; } = new List<ConditionalLimit>();

    [InverseProperty("Company")]
    public virtual ICollection<ConnectivityType> ConnectivityTypes { get; } = new List<ConnectivityType>();

    [InverseProperty("Company")]
    public virtual ICollection<ContraAccount> ContraAccounts { get; } = new List<ContraAccount>();

    [InverseProperty("Company")]
    public virtual ICollection<ControlAccount> ControlAccounts { get; } = new List<ControlAccount>();

    [InverseProperty("Company")]
    public virtual ICollection<ConversionBatch> ConversionBatches { get; } = new List<ConversionBatch>();

    [InverseProperty("Company")]
    public virtual ICollection<Conversion> Conversions { get; } = new List<Conversion>();

    [InverseProperty("Company")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisions { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("Company")]
    public virtual ICollection<CorpQuotation> CorpQuotations { get; } = new List<CorpQuotation>();

    [InverseProperty("Company")]
    public virtual ICollection<CostSheet> CostSheets { get; } = new List<CostSheet>();

    [ForeignKey("CountryId")]
    [InverseProperty("Companies")]
    public virtual Country Country { get; set; } = null!;

    [InverseProperty("Company")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitorings { get; } = new List<CreditCollectionMonitoring>();

    [InverseProperty("Company")]
    public virtual ICollection<CreditManagementLog> CreditManagementLogs { get; } = new List<CreditManagementLog>();

    [InverseProperty("Company")]
    public virtual ICollection<CreditNoteRequisition> CreditNoteRequisitions { get; } = new List<CreditNoteRequisition>();

    [InverseProperty("Company")]
    public virtual ICollection<CreditNote> CreditNotes { get; } = new List<CreditNote>();

    [InverseProperty("Company")]
    public virtual ICollection<CrmBuyerCommunication> CrmBuyerCommunications { get; } = new List<CrmBuyerCommunication>();

    [InverseProperty("Company")]
    public virtual ICollection<CrmBuyerStatus> CrmBuyerStatuses { get; } = new List<CrmBuyerStatus>();

    [InverseProperty("Company")]
    public virtual ICollection<CrmCommunicationType> CrmCommunicationTypes { get; } = new List<CrmCommunicationType>();

    [InverseProperty("Company")]
    public virtual ICollection<CrmInstallationStatus> CrmInstallationStatuses { get; } = new List<CrmInstallationStatus>();

    [InverseProperty("Company")]
    public virtual ICollection<CrmLeadForward> CrmLeadForwards { get; } = new List<CrmLeadForward>();

    [InverseProperty("Company")]
    public virtual ICollection<CrmSource> CrmSources { get; } = new List<CrmSource>();

    [InverseProperty("Company")]
    public virtual ICollection<Cssheet> Cssheets { get; } = new List<Cssheet>();

    [InverseProperty("Company")]
    public virtual ICollection<CurrencyRate> CurrencyRates { get; } = new List<CurrencyRate>();

    [InverseProperty("Company")]
    public virtual ICollection<CurrentStock> CurrentStocks { get; } = new List<CurrentStock>();

    [InverseProperty("Company")]
    public virtual ICollection<CustomDuty> CustomDuties { get; } = new List<CustomDuty>();

    [InverseProperty("Company")]
    public virtual ICollection<CustomerDelivery> CustomerDeliveries { get; } = new List<CustomerDelivery>();

    [InverseProperty("Company")]
    public virtual ICollection<CustomerDemandOrder> CustomerDemandOrders { get; } = new List<CustomerDemandOrder>();

    [InverseProperty("Company")]
    public virtual ICollection<CustomerInsuranceHistory> CustomerInsuranceHistories { get; } = new List<CustomerInsuranceHistory>();

    [InverseProperty("Company")]
    public virtual ICollection<CustomerInsurance> CustomerInsurances { get; } = new List<CustomerInsurance>();

    [InverseProperty("Company")]
    public virtual ICollection<CustomerStatus> CustomerStatuses { get; } = new List<CustomerStatus>();

    [InverseProperty("Company")]
    public virtual ICollection<DailyLedger> DailyLedgers { get; } = new List<DailyLedger>();

    [InverseProperty("Company")]
    public virtual ICollection<DebitNote> DebitNotes { get; } = new List<DebitNote>();

    [InverseProperty("Company")]
    public virtual ICollection<DefaultSupportUser> DefaultSupportUsers { get; } = new List<DefaultSupportUser>();

    [InverseProperty("Company")]
    public virtual ICollection<DeliveryOrder> DeliveryOrders { get; } = new List<DeliveryOrder>();

    [InverseProperty("Company")]
    public virtual ICollection<Department> Departments { get; } = new List<Department>();

    [InverseProperty("Company")]
    public virtual ICollection<DepreciationPolicy> DepreciationPolicies { get; } = new List<DepreciationPolicy>();

    [InverseProperty("Company")]
    public virtual ICollection<Designation> Designations { get; } = new List<Designation>();

    [InverseProperty("Company")]
    public virtual ICollection<DiscountAllAuthority> DiscountAllAuthorities { get; } = new List<DiscountAllAuthority>();

    [InverseProperty("Company")]
    public virtual ICollection<DiscountProductGroupBuyer> DiscountProductGroupBuyers { get; } = new List<DiscountProductGroupBuyer>();

    [InverseProperty("Company")]
    public virtual ICollection<DiscountTypeDetail> DiscountTypeDetails { get; } = new List<DiscountTypeDetail>();

    [InverseProperty("Company")]
    public virtual ICollection<DiscountType> DiscountTypes { get; } = new List<DiscountType>();

    [InverseProperty("Company")]
    public virtual ICollection<DiscountUser> DiscountUsers { get; } = new List<DiscountUser>();

    [InverseProperty("Company")]
    public virtual ICollection<Discount> Discounts { get; } = new List<Discount>();

    [InverseProperty("Company")]
    public virtual ICollection<DistributorAndAccountsHeadAssignHistory> DistributorAndAccountsHeadAssignHistories { get; } = new List<DistributorAndAccountsHeadAssignHistory>();

    [InverseProperty("Company")]
    public virtual ICollection<District> Districts { get; } = new List<District>();

    [InverseProperty("Company")]
    public virtual ICollection<Division> Divisions { get; } = new List<Division>();

    [InverseProperty("Company")]
    public virtual ICollection<EmployeeAllAuthority> EmployeeAllAuthorities { get; } = new List<EmployeeAllAuthority>();

    [InverseProperty("Company")]
    public virtual ICollection<EmployeeAssignToDistributor> EmployeeAssignToDistributors { get; } = new List<EmployeeAssignToDistributor>();

    [InverseProperty("Company")]
    public virtual ICollection<EmployeeEmployeeAssign> EmployeeEmployeeAssigns { get; } = new List<EmployeeEmployeeAssign>();

    [InverseProperty("Company")]
    public virtual ICollection<EmployeeGeneratedSalary> EmployeeGeneratedSalaries { get; } = new List<EmployeeGeneratedSalary>();

    [InverseProperty("Company")]
    public virtual ICollection<EmployeeLocationAssign> EmployeeLocationAssigns { get; } = new List<EmployeeLocationAssign>();

    [InverseProperty("Company")]
    public virtual ICollection<Employee> Employees { get; } = new List<Employee>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Companies")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<EventLedger> EventLedgers { get; } = new List<EventLedger>();

    [InverseProperty("Company")]
    public virtual ICollection<EventTaskListMonitoring> EventTaskListMonitorings { get; } = new List<EventTaskListMonitoring>();

    [InverseProperty("Company")]
    public virtual ICollection<EventTask> EventTasks { get; } = new List<EventTask>();

    [InverseProperty("Company")]
    public virtual ICollection<ExportLc> ExportLcs { get; } = new List<ExportLc>();

    [InverseProperty("Company")]
    public virtual ICollection<Fdrsetup> Fdrsetups { get; } = new List<Fdrsetup>();

    [InverseProperty("Company")]
    public virtual ICollection<FeatureDetail> FeatureDetails { get; } = new List<FeatureDetail>();

    [ForeignKey("FinancialSubActivityId")]
    [InverseProperty("Companies")]
    public virtual FinancialSubActivity? FinancialSubActivity { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<FixedAccountsId> FixedAccountsIds { get; } = new List<FixedAccountsId>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedAsset> FixedAssets { get; } = new List<FixedAsset>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplateDocaccess> FixedTaskTemplateDocaccesses { get; } = new List<FixedTaskTemplateDocaccess>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplateEmail> FixedTaskTemplateEmails { get; } = new List<FixedTaskTemplateEmail>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplateNotification> FixedTaskTemplateNotifications { get; } = new List<FixedTaskTemplateNotification>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplateResource> FixedTaskTemplateResources { get; } = new List<FixedTaskTemplateResource>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplateTaskPredesessor> FixedTaskTemplateTaskPredesessors { get; } = new List<FixedTaskTemplateTaskPredesessor>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplateTask> FixedTaskTemplateTasks { get; } = new List<FixedTaskTemplateTask>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplateViewingOption> FixedTaskTemplateViewingOptions { get; } = new List<FixedTaskTemplateViewingOption>();

    [InverseProperty("Company")]
    public virtual ICollection<FixedTaskTemplate> FixedTaskTemplates { get; } = new List<FixedTaskTemplate>();

    [InverseProperty("Company")]
    public virtual ICollection<Grn> Grns { get; } = new List<Grn>();

    [InverseProperty("Company")]
    public virtual ICollection<ImportIn> ImportIns { get; } = new List<ImportIn>();

    [InverseProperty("Company")]
    public virtual ICollection<IndentDistributor> IndentDistributorCompanies { get; } = new List<IndentDistributor>();

    [InverseProperty("IndentFromNavigation")]
    public virtual ICollection<IndentDistributor> IndentDistributorIndentFromNavigations { get; } = new List<IndentDistributor>();

    [InverseProperty("IndentToNavigation")]
    public virtual ICollection<IndentDistributor> IndentDistributorIndentToNavigations { get; } = new List<IndentDistributor>();

    [InverseProperty("Company")]
    public virtual ICollection<IndentNo> IndentNos { get; } = new List<IndentNo>();

    [InverseProperty("ParentCompany")]
    public virtual ICollection<Company> InverseParentCompany { get; } = new List<Company>();

    [InverseProperty("Company")]
    public virtual ICollection<InvoiceNo> InvoiceNos { get; } = new List<InvoiceNo>();

    [ForeignKey("LanguageId")]
    [InverseProperty("Companies")]
    public virtual Language? Language { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<LedgerCombinedStock> LedgerCombinedStocks { get; } = new List<LedgerCombinedStock>();

    [InverseProperty("Company")]
    public virtual ICollection<Level> Levels { get; } = new List<Level>();

    [InverseProperty("Company")]
    public virtual ICollection<Limstock> Limstocks { get; } = new List<Limstock>();

    [InverseProperty("Company")]
    public virtual ICollection<Location> Locations { get; } = new List<Location>();

    [InverseProperty("Company")]
    public virtual ICollection<LpurchaseInNo> LpurchaseInNos { get; } = new List<LpurchaseInNo>();

    [InverseProperty("Company")]
    public virtual ICollection<LpurchaseIn> LpurchaseIns { get; } = new List<LpurchaseIn>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileBanner> MobileBanners { get; } = new List<MobileBanner>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileCustomerGroupPointsLevel> MobileCustomerGroupPointsLevels { get; } = new List<MobileCustomerGroupPointsLevel>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileDberrorLog> MobileDberrorLogs { get; } = new List<MobileDberrorLog>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileMyList> MobileMyLists { get; } = new List<MobileMyList>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileNotification> MobileNotifications { get; } = new List<MobileNotification>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileSalesOrderReview> MobileSalesOrderReviews { get; } = new List<MobileSalesOrderReview>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileSendInvite> MobileSendInvites { get; } = new List<MobileSendInvite>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileWalletCommission> MobileWalletCommissions { get; } = new List<MobileWalletCommission>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileWalletLocationWiseOb> MobileWalletLocationWiseObs { get; } = new List<MobileWalletLocationWiseOb>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileWalletTransaction> MobileWalletTransactions { get; } = new List<MobileWalletTransaction>();

    [InverseProperty("Company")]
    public virtual ICollection<MobileWallet> MobileWallets { get; } = new List<MobileWallet>();

    [InverseProperty("Company")]
    public virtual ICollection<MultiLanguageCaption> MultiLanguageCaptions { get; } = new List<MultiLanguageCaption>();

    [InverseProperty("Company")]
    public virtual ICollection<MultiLevelApprovalConfig> MultiLevelApprovalConfigs { get; } = new List<MultiLevelApprovalConfig>();

    [InverseProperty("Company")]
    public virtual ICollection<MultiLevelApprovalMatrix> MultiLevelApprovalMatrices { get; } = new List<MultiLevelApprovalMatrix>();

    [InverseProperty("Company")]
    public virtual ICollection<MultiLevelApproval> MultiLevelApprovals { get; } = new List<MultiLevelApproval>();

    [InverseProperty("Company")]
    public virtual ICollection<MultipleVoucherMatching> MultipleVoucherMatchings { get; } = new List<MultipleVoucherMatching>();

    [InverseProperty("Company")]
    public virtual ICollection<NotificationConfiguration> NotificationConfigurations { get; } = new List<NotificationConfiguration>();

    [InverseProperty("Company")]
    public virtual ICollection<NotificationLog> NotificationLogs { get; } = new List<NotificationLog>();

    [InverseProperty("Company")]
    public virtual ICollection<OmsConfiguration> OmsConfigurations { get; } = new List<OmsConfiguration>();

    [InverseProperty("Company")]
    public virtual ICollection<OpeningProductSerial> OpeningProductSerials { get; } = new List<OpeningProductSerial>();

    [ForeignKey("ParentCompanyId")]
    [InverseProperty("InverseParentCompany")]
    public virtual Company? ParentCompany { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<PaymentAttachment> PaymentAttachments { get; } = new List<PaymentAttachment>();

    [InverseProperty("Company")]
    public virtual ICollection<PaymentMode> PaymentModes { get; } = new List<PaymentMode>();

    [InverseProperty("Company")]
    public virtual ICollection<PaymentTerm> PaymentTerms { get; } = new List<PaymentTerm>();

    [InverseProperty("Company")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [InverseProperty("Company")]
    public virtual ICollection<PdtJobOrder> PdtJobOrders { get; } = new List<PdtJobOrder>();

    [InverseProperty("Company")]
    public virtual ICollection<PermanentJourneyPlanner> PermanentJourneyPlanners { get; } = new List<PermanentJourneyPlanner>();

    [InverseProperty("Company")]
    public virtual ICollection<PinvoiceExport> PinvoiceExports { get; } = new List<PinvoiceExport>();

    [InverseProperty("Company")]
    public virtual ICollection<Pinvoice> Pinvoices { get; } = new List<Pinvoice>();

    [InverseProperty("Company")]
    public virtual ICollection<Point> Points { get; } = new List<Point>();

    [InverseProperty("Company")]
    public virtual ICollection<PortInformation> PortInformations { get; } = new List<PortInformation>();

    [InverseProperty("Company")]
    public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

    [InverseProperty("Company")]
    public virtual ICollection<PpmPackage> PpmPackages { get; } = new List<PpmPackage>();

    [InverseProperty("Company")]
    public virtual ICollection<PreImportIn> PreImportIns { get; } = new List<PreImportIn>();

    [InverseProperty("Company")]
    public virtual ICollection<PriceAllAuthority> PriceAllAuthorities { get; } = new List<PriceAllAuthority>();

    [InverseProperty("Company")]
    public virtual ICollection<PriceProductBuyer> PriceProductBuyers { get; } = new List<PriceProductBuyer>();

    [InverseProperty("Company")]
    public virtual ICollection<PriceProductGroupBuyer> PriceProductGroupBuyers { get; } = new List<PriceProductGroupBuyer>();

    [InverseProperty("Company")]
    public virtual ICollection<PriceTypeDetail> PriceTypeDetails { get; } = new List<PriceTypeDetail>();

    [InverseProperty("Company")]
    public virtual ICollection<PriceType> PriceTypes { get; } = new List<PriceType>();

    [InverseProperty("Company")]
    public virtual ICollection<PriceUser> PriceUsers { get; } = new List<PriceUser>();

    [InverseProperty("Company")]
    public virtual ICollection<Price> Prices { get; } = new List<Price>();

    [InverseProperty("Company")]
    public virtual ICollection<Problem> Problems { get; } = new List<Problem>();

    [InverseProperty("Company")]
    public virtual ICollection<ProcurementRequisition> ProcurementRequisitions { get; } = new List<ProcurementRequisition>();

    [InverseProperty("Company")]
    public virtual ICollection<ProductForecastMaster> ProductForecastMasters { get; } = new List<ProductForecastMaster>();

    [InverseProperty("Company")]
    public virtual ICollection<ProductGroup> ProductGroups { get; } = new List<ProductGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<ProductTaxVm> ProductTaxVms { get; } = new List<ProductTaxVm>();

    [InverseProperty("Company")]
    public virtual ICollection<Product> Products { get; } = new List<Product>();

    [InverseProperty("Company")]
    public virtual ICollection<Profession> Professions { get; } = new List<Profession>();

    [InverseProperty("Company")]
    public virtual ICollection<ProjectCostPhaseSetup> ProjectCostPhaseSetups { get; } = new List<ProjectCostPhaseSetup>();

    [InverseProperty("Company")]
    public virtual ICollection<ProjectCostPhase> ProjectCostPhases { get; } = new List<ProjectCostPhase>();

    [InverseProperty("Company")]
    public virtual ICollection<ProjectGroup> ProjectGroups { get; } = new List<ProjectGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<ProjectRole> ProjectRoles { get; } = new List<ProjectRole>();

    [InverseProperty("Company")]
    public virtual ICollection<ProjectTaskPredesessor> ProjectTaskPredesessors { get; } = new List<ProjectTaskPredesessor>();

    [InverseProperty("Company")]
    public virtual ICollection<ProjectTask> ProjectTasks { get; } = new List<ProjectTask>();

    [InverseProperty("Company")]
    public virtual ICollection<ProjectUser> ProjectUsers { get; } = new List<ProjectUser>();

    [InverseProperty("Company")]
    public virtual ICollection<Project> Projects { get; } = new List<Project>();

    [InverseProperty("Company")]
    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; } = new List<PurchaseOrder>();

    [InverseProperty("Company")]
    public virtual ICollection<PurchaseReturn> PurchaseReturns { get; } = new List<PurchaseReturn>();

    [InverseProperty("Company")]
    public virtual ICollection<Quotation> Quotations { get; } = new List<Quotation>();

    [InverseProperty("Company")]
    public virtual ICollection<Reason> Reasons { get; } = new List<Reason>();

    [InverseProperty("Company")]
    public virtual ICollection<RechargeManagement> RechargeManagements { get; } = new List<RechargeManagement>();

    [InverseProperty("Company")]
    public virtual ICollection<RegionMaster> RegionMasters { get; } = new List<RegionMaster>();

    [InverseProperty("Company")]
    public virtual ICollection<Region> Regions { get; } = new List<Region>();

    [InverseProperty("Company")]
    public virtual ICollection<ReplacedProductIn> ReplacedProductIns { get; } = new List<ReplacedProductIn>();

    [InverseProperty("Company")]
    public virtual ICollection<ReplacementOut> ReplacementOuts { get; } = new List<ReplacementOut>();

    [InverseProperty("Company")]
    public virtual ICollection<Rmaadjustment> Rmaadjustments { get; } = new List<Rmaadjustment>();

    [InverseProperty("Company")]
    public virtual ICollection<RmastockAdjustment> RmastockAdjustments { get; } = new List<RmastockAdjustment>();

    [InverseProperty("Company")]
    public virtual ICollection<Rmastock> Rmastocks { get; } = new List<Rmastock>();

    [InverseProperty("Company")]
    public virtual ICollection<RmatransferReceive> RmatransferReceives { get; } = new List<RmatransferReceive>();

    [InverseProperty("Company")]
    public virtual ICollection<Rmatransfer> Rmatransfers { get; } = new List<Rmatransfer>();

    [InverseProperty("Company")]
    public virtual ICollection<SalaryAllowance> SalaryAllowances { get; } = new List<SalaryAllowance>();

    [InverseProperty("Company")]
    public virtual ICollection<SalesInvoice> SalesInvoices { get; } = new List<SalesInvoice>();

    [InverseProperty("Company")]
    public virtual ICollection<SalesOrderAttachment> SalesOrderAttachments { get; } = new List<SalesOrderAttachment>();

    [InverseProperty("Company")]
    public virtual ICollection<SalesOrderExchange> SalesOrderExchanges { get; } = new List<SalesOrderExchange>();

    [InverseProperty("Company")]
    public virtual ICollection<SalesOrderNo> SalesOrderNos { get; } = new List<SalesOrderNo>();

    [InverseProperty("Company")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();

    [InverseProperty("Company")]
    public virtual ICollection<SalesReturn> SalesReturns { get; } = new List<SalesReturn>();

    [InverseProperty("Company")]
    public virtual ICollection<SalesTeam> SalesTeams { get; } = new List<SalesTeam>();

    [InverseProperty("Company")]
    public virtual ICollection<SecretQuestion> SecretQuestions { get; } = new List<SecretQuestion>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityActivityUserAccountsHead> SecurityActivityUserAccountsHeads { get; } = new List<SecurityActivityUserAccountsHead>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityActivityUserBgpm> SecurityActivityUserBgpms { get; } = new List<SecurityActivityUserBgpm>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityActivityUserBuyerBe> SecurityActivityUserBuyerBes { get; } = new List<SecurityActivityUserBuyerBe>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityActivityUserProductGroup> SecurityActivityUserProductGroups { get; } = new List<SecurityActivityUserProductGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityReportLevel> SecurityReportLevels { get; } = new List<SecurityReportLevel>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityReportUser> SecurityReportUsers { get; } = new List<SecurityReportUser>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityUserDetailLocation> SecurityUserDetailLocations { get; } = new List<SecurityUserDetailLocation>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityUserDetail> SecurityUserDetails { get; } = new List<SecurityUserDetail>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityUserMacaddress> SecurityUserMacaddresses { get; } = new List<SecurityUserMacaddress>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityUserOtpassword> SecurityUserOtpasswords { get; } = new List<SecurityUserOtpassword>();

    [InverseProperty("Company")]
    public virtual ICollection<SecurityUser> SecurityUsers { get; } = new List<SecurityUser>();

    [InverseProperty("Company")]
    public virtual ICollection<ServiceCall> ServiceCalls { get; } = new List<ServiceCall>();

    [InverseProperty("Company")]
    public virtual ICollection<ServiceUpgradeDowngrade> ServiceUpgradeDowngrades { get; } = new List<ServiceUpgradeDowngrade>();

    [InverseProperty("Company")]
    public virtual ICollection<Size> Sizes { get; } = new List<Size>();

    [InverseProperty("Company")]
    public virtual ICollection<Sla> Slas { get; } = new List<Sla>();

    [InverseProperty("Company")]
    public virtual ICollection<StockAdjustment> StockAdjustments { get; } = new List<StockAdjustment>();

    [InverseProperty("Company")]
    public virtual ICollection<StockInTransitNo> StockInTransitNos { get; } = new List<StockInTransitNo>();

    [InverseProperty("Company")]
    public virtual ICollection<StockInTransit> StockInTransits { get; } = new List<StockInTransit>();

    [InverseProperty("Company")]
    public virtual ICollection<StockTransferInvoiceNo> StockTransferInvoiceNos { get; } = new List<StockTransferInvoiceNo>();

    [InverseProperty("Company")]
    public virtual ICollection<StockTransferInvoice> StockTransferInvoices { get; } = new List<StockTransferInvoice>();

    [InverseProperty("Company")]
    public virtual ICollection<StockTransferReceiveNo> StockTransferReceiveNos { get; } = new List<StockTransferReceiveNo>();

    [InverseProperty("Company")]
    public virtual ICollection<StockTransferReceive> StockTransferReceives { get; } = new List<StockTransferReceive>();

    [InverseProperty("Company")]
    public virtual ICollection<StockTransfer> StockTransfers { get; } = new List<StockTransfer>();

    [InverseProperty("Company")]
    public virtual ICollection<SubGroup> SubGroups { get; } = new List<SubGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<SubsidiaryAccount> SubsidiaryAccounts { get; } = new List<SubsidiaryAccount>();

    [InverseProperty("AsCompany")]
    public virtual ICollection<Supplier> SupplierAsCompanies { get; } = new List<Supplier>();

    [InverseProperty("Company")]
    public virtual ICollection<Supplier> SupplierCompanies { get; } = new List<Supplier>();

    [InverseProperty("Company")]
    public virtual ICollection<SupplierGroup> SupplierGroups { get; } = new List<SupplierGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<SupplierMonthlyBalance> SupplierMonthlyBalances { get; } = new List<SupplierMonthlyBalance>();

    [InverseProperty("Company")]
    public virtual ICollection<SupportTicketPriorty> SupportTicketPriorties { get; } = new List<SupportTicketPriorty>();

    [InverseProperty("Company")]
    public virtual ICollection<SupportTicketStatus> SupportTicketStatuses { get; } = new List<SupportTicketStatus>();

    [InverseProperty("Company")]
    public virtual ICollection<SupportTicketType> SupportTicketTypes { get; } = new List<SupportTicketType>();

    [InverseProperty("Company")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();

    [InverseProperty("Company")]
    public virtual ICollection<SurveyNo> SurveyNos { get; } = new List<SurveyNo>();

    [InverseProperty("Company")]
    public virtual ICollection<TargetBuyerProduct> TargetBuyerProducts { get; } = new List<TargetBuyerProduct>();

    [InverseProperty("Company")]
    public virtual ICollection<TargetBuyer> TargetBuyers { get; } = new List<TargetBuyer>();

    [InverseProperty("Company")]
    public virtual ICollection<TargetSpbuyerProduct> TargetSpbuyerProducts { get; } = new List<TargetSpbuyerProduct>();

    [InverseProperty("Company")]
    public virtual ICollection<TargetSpproduct> TargetSpproducts { get; } = new List<TargetSpproduct>();

    [InverseProperty("Company")]
    public virtual ICollection<TargetSp> TargetSps { get; } = new List<TargetSp>();

    [InverseProperty("Company")]
    public virtual ICollection<TaskDocaccess> TaskDocaccesses { get; } = new List<TaskDocaccess>();

    [InverseProperty("Company")]
    public virtual ICollection<TaskEmail> TaskEmails { get; } = new List<TaskEmail>();

    [InverseProperty("Company")]
    public virtual ICollection<TaskNotification> TaskNotifications { get; } = new List<TaskNotification>();

    [InverseProperty("Company")]
    public virtual ICollection<TaskViewingOption> TaskViewingOptions { get; } = new List<TaskViewingOption>();

    [InverseProperty("Company")]
    public virtual ICollection<TaxPriceConfiguration> TaxPriceConfigurations { get; } = new List<TaxPriceConfiguration>();

    [InverseProperty("Company")]
    public virtual ICollection<TaxendingBalance> TaxendingBalances { get; } = new List<TaxendingBalance>();

    [InverseProperty("Company")]
    public virtual ICollection<TaxtreasurySubmission> TaxtreasurySubmissions { get; } = new List<TaxtreasurySubmission>();

    [InverseProperty("Company")]
    public virtual ICollection<TemplateInformation> TemplateInformations { get; } = new List<TemplateInformation>();

    [InverseProperty("Company")]
    public virtual ICollection<ThinksToDo> ThinksToDos { get; } = new List<ThinksToDo>();

    [InverseProperty("Company")]
    public virtual ICollection<Tower> Towers { get; } = new List<Tower>();

    [InverseProperty("Company")]
    public virtual ICollection<TransactionAging> TransactionAgings { get; } = new List<TransactionAging>();

    [InverseProperty("Company")]
    public virtual ICollection<TransferOrder> TransferOrders { get; } = new List<TransferOrder>();

    [InverseProperty("Company")]
    public virtual ICollection<TransferStock> TransferStocks { get; } = new List<TransferStock>();

    [InverseProperty("Company")]
    public virtual ICollection<UnitType> UnitTypes { get; } = new List<UnitType>();

    [InverseProperty("Company")]
    public virtual ICollection<VataitopeningBalance> VataitopeningBalances { get; } = new List<VataitopeningBalance>();

    [InverseProperty("Company")]
    public virtual ICollection<VattaxAdjustment> VattaxAdjustments { get; } = new List<VattaxAdjustment>();

    [InverseProperty("Company")]
    public virtual ICollection<VehicleChargeType> VehicleChargeTypes { get; } = new List<VehicleChargeType>();

    [InverseProperty("Company")]
    public virtual ICollection<VehicleFuelRate> VehicleFuelRates { get; } = new List<VehicleFuelRate>();

    [InverseProperty("Company")]
    public virtual ICollection<VehicleGroup> VehicleGroups { get; } = new List<VehicleGroup>();

    [InverseProperty("Company")]
    public virtual ICollection<VehicleInformation> VehicleInformations { get; } = new List<VehicleInformation>();

    [InverseProperty("Company")]
    public virtual ICollection<VehicleMovement> VehicleMovements { get; } = new List<VehicleMovement>();

    [InverseProperty("Company")]
    public virtual ICollection<VehicleType> VehicleTypes { get; } = new List<VehicleType>();

    [InverseProperty("Company")]
    public virtual ICollection<VisitConvence> VisitConvences { get; } = new List<VisitConvence>();

    [InverseProperty("Company")]
    public virtual ICollection<VisitPlanExecution> VisitPlanExecutions { get; } = new List<VisitPlanExecution>();

    [InverseProperty("Company")]
    public virtual ICollection<Voucher> Vouchers { get; } = new List<Voucher>();

    [InverseProperty("Company")]
    public virtual ICollection<WeeklyHoliday> WeeklyHolidays { get; } = new List<WeeklyHoliday>();

    [InverseProperty("Company")]
    public virtual ICollection<YearEndClosing> YearEndClosings { get; } = new List<YearEndClosing>();

    [InverseProperty("Company")]
    public virtual ICollection<YearlyHoliday> YearlyHolidays { get; } = new List<YearlyHoliday>();
}
