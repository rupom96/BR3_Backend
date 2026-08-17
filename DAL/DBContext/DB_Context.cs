using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.DBContext;

public partial class DB_Context : DbContext
{
	//public DB_Context()
	//{
	//}

	//public DB_Context()
	//{
	//}

	public DB_Context(DbContextOptions<DB_Context> options):base(options){}

	//public  async Task<int>? SaveChanges()
	//{
	//	return await base.SaveChangesAsync();
	//}
	//public virtual DbSet<AccGroup> AccGroups { get; set; }

	//public virtual DbSet<AccSubGroup> AccSubGroups { get; set; }

	//public virtual DbSet<Account> Accounts { get; set; }

	//public virtual DbSet<AccountsAnalysisGroup> AccountsAnalysisGroups { get; set; }

	//public virtual DbSet<AccountsAnalysisHead> AccountsAnalysisHeads { get; set; }

	//public virtual DbSet<AccountsAnalysisHeadAssign> AccountsAnalysisHeadAssigns { get; set; }

	//public virtual DbSet<AccountsAnalysisTransaction> AccountsAnalysisTransactions { get; set; }

	//public virtual DbSet<AccountsBudget> AccountsBudgets { get; set; }

	//public virtual DbSet<AccountsBudgetDetail> AccountsBudgetDetails { get; set; }

	//public virtual DbSet<AccountsUserSecurity> AccountsUserSecurities { get; set; }

	//public virtual DbSet<Adjustment> Adjustments { get; set; }

	//public virtual DbSet<AdjustmentNo> AdjustmentNos { get; set; }

	//public virtual DbSet<AdjustmentRequisition> AdjustmentRequisitions { get; set; }

	//public virtual DbSet<AdjustmentRequisitionDetail> AdjustmentRequisitionDetails { get; set; }

	//public virtual DbSet<AhArea> AhAreas { get; set; }

	//public virtual DbSet<AhDistrict> AhDistricts { get; set; }

	//public virtual DbSet<AhDivision> AhDivisions { get; set; }

	//public virtual DbSet<AhLandMark> AhLandMarks { get; set; }

	//public virtual DbSet<AhSubDistrict> AhSubDistricts { get; set; }

	//public virtual DbSet<Alert> Alerts { get; set; }

	//public virtual DbSet<AllAttachment> AllAttachments { get; set; }

	//public virtual DbSet<AllCompany> AllCompanies { get; set; }

	//public virtual DbSet<Amc> Amcs { get; set; }

	//public virtual DbSet<AppFixedValue> AppFixedValues { get; set; }

	//public virtual DbSet<Area> Areas { get; set; }

	//public virtual DbSet<AspstateTempApplication> AspstateTempApplications { get; set; }

	//public virtual DbSet<AspstateTempSession> AspstateTempSessions { get; set; }

	//public virtual DbSet<AssetDepreciation> AssetDepreciations { get; set; }

	//public virtual DbSet<AssetDisposal> AssetDisposals { get; set; }

	//public virtual DbSet<AssetGroup> AssetGroups { get; set; }

	//public virtual DbSet<AssetStatusChange> AssetStatusChanges { get; set; }

	//public virtual DbSet<AttachmentFile> AttachmentFiles { get; set; }

	//public virtual DbSet<BadStock> BadStocks { get; set; }

	//public virtual DbSet<BadStockDetail> BadStockDetails { get; set; }

	//public virtual DbSet<BadstockAdjustment> BadstockAdjustments { get; set; }

	//public virtual DbSet<BadstockAdjustmentDetail> BadstockAdjustmentDetails { get; set; }

	//public virtual DbSet<BadstockAdjustmentDetailSerial> BadstockAdjustmentDetailSerials { get; set; }

	//public virtual DbSet<Bank> Banks { get; set; }

	//public virtual DbSet<BankAccountType> BankAccountTypes { get; set; }

	//public virtual DbSet<BankExpense> BankExpenses { get; set; }

	//public virtual DbSet<Bearer> Bearers { get; set; }

	public DbSet<BiznessEvent> BiznessEvents { get; set; }

	//public virtual DbSet<BiznessEventAction> BiznessEventActions { get; set; }

	//public virtual DbSet<BiznessEventActionRole> BiznessEventActionRoles { get; set; }

	//public virtual DbSet<BiznessEventActionUser> BiznessEventActionUsers { get; set; }

	//public virtual DbSet<BiznessEventDetail> BiznessEventDetails { get; set; }

	//public virtual DbSet<BiznessEventDetailSubEvent> BiznessEventDetailSubEvents { get; set; }

	public virtual DbSet<BiznessEventNoTag> BiznessEventNoTags { get; set; }

	public virtual DbSet<BiznessEventType> BiznessEventTypes { get; set; }

	public virtual DbSet<BiznessEventTypeDetail> BiznessEventTypeDetails { get; set; }

	//public virtual DbSet<BookingSold> BookingSolds { get; set; }

	//public virtual DbSet<Brand> Brands { get; set; }

	//public virtual DbSet<Brfeature> Brfeatures { get; set; }

	//public virtual DbSet<BusinessType> BusinessTypes { get; set; }

	//public virtual DbSet<Buyer> Buyers { get; set; }

	//public virtual DbSet<BuyerAdditional> BuyerAdditionals { get; set; }

	//public virtual DbSet<BuyerAgreementCredit> BuyerAgreementCredits { get; set; }

	//public virtual DbSet<BuyerAttachment> BuyerAttachments { get; set; }

	//public virtual DbSet<BuyerBooking> BuyerBookings { get; set; }

	//public virtual DbSet<BuyerBookingDetail> BuyerBookingDetails { get; set; }

	//public virtual DbSet<BuyerBusiness> BuyerBusinesses { get; set; }

	//public virtual DbSet<BuyerCredential> BuyerCredentials { get; set; }

	//public virtual DbSet<BuyerCreditCard> BuyerCreditCards { get; set; }

	//public virtual DbSet<BuyerCreditManagementPg> BuyerCreditManagementPgs { get; set; }

	//public virtual DbSet<BuyerDepartment> BuyerDepartments { get; set; }

	//public virtual DbSet<BuyerDesignation> BuyerDesignations { get; set; }

	//public virtual DbSet<BuyerFinancial> BuyerFinancials { get; set; }

	//public virtual DbSet<BuyerFinancialDetail> BuyerFinancialDetails { get; set; }

	//public virtual DbSet<BuyerGrading> BuyerGradings { get; set; }

	//public virtual DbSet<BuyerGroup> BuyerGroups { get; set; }

	//public virtual DbSet<BuyerIntroducerNote> BuyerIntroducerNotes { get; set; }

	//public virtual DbSet<BuyerLedgerGroup> BuyerLedgerGroups { get; set; }

	//public virtual DbSet<BuyerLedgerGroupAssign> BuyerLedgerGroupAssigns { get; set; }

	//public virtual DbSet<BuyerMedicalRequest> BuyerMedicalRequests { get; set; }

	//public virtual DbSet<BuyerMonthlyBalance> BuyerMonthlyBalances { get; set; }

	//public virtual DbSet<BuyerOverDueInterestLog> BuyerOverDueInterestLogs { get; set; }

	//public virtual DbSet<BuyerOverDueInterestLogDetail> BuyerOverDueInterestLogDetails { get; set; }

	//public virtual DbSet<BuyerPaymentTerm> BuyerPaymentTerms { get; set; }

	//public virtual DbSet<BuyerPersonal> BuyerPersonals { get; set; }

	//public virtual DbSet<BuyerSection> BuyerSections { get; set; }

	//public virtual DbSet<BuyerSubGroup> BuyerSubGroups { get; set; }

	//public virtual DbSet<BuyerType> BuyerTypes { get; set; }

	//public virtual DbSet<BuyerUnverified> BuyerUnverifieds { get; set; }

	//public virtual DbSet<Campaign> Campaigns { get; set; }

	//public virtual DbSet<CampaignDetail> CampaignDetails { get; set; }

	//public virtual DbSet<CampaignMedium> CampaignMedia { get; set; }

	//public virtual DbSet<CampaignProduct> CampaignProducts { get; set; }

	//public virtual DbSet<CampaignType> CampaignTypes { get; set; }

	//public virtual DbSet<CampaignTypeDetail> CampaignTypeDetails { get; set; }

	//public virtual DbSet<Capacity> Capacities { get; set; }

	//public virtual DbSet<Caption> Captions { get; set; }

	//public virtual DbSet<CardEmideduction> CardEmideductions { get; set; }

	//public virtual DbSet<CashAndBankIdentification> CashAndBankIdentifications { get; set; }

	//public virtual DbSet<CashFlowCategorySetup> CashFlowCategorySetups { get; set; }

	//public virtual DbSet<Category> Categories { get; set; }

	//public virtual DbSet<ChallanOrder> ChallanOrders { get; set; }

	//public virtual DbSet<ChallanOrderDetail> ChallanOrderDetails { get; set; }

	//public virtual DbSet<ChallanOrderDetailSerial> ChallanOrderDetailSerials { get; set; }

	//public virtual DbSet<ChallanReturn> ChallanReturns { get; set; }

	//public virtual DbSet<ChallanReturnDetail> ChallanReturnDetails { get; set; }

	//public virtual DbSet<ChallanReturnDetailSerial> ChallanReturnDetailSerials { get; set; }

	//public virtual DbSet<ChallanStock> ChallanStocks { get; set; }

	//public virtual DbSet<ChallanStockDetail> ChallanStockDetails { get; set; }

	//public virtual DbSet<ChargeType> ChargeTypes { get; set; }

	//public virtual DbSet<ChequeAwb> ChequeAwbs { get; set; }

	//public virtual DbSet<ChequeAwbpayment> ChequeAwbpayments { get; set; }

	//public virtual DbSet<ChequeBook> ChequeBooks { get; set; }

	//public virtual DbSet<ChequeBookDetail> ChequeBookDetails { get; set; }

	//public virtual DbSet<ChequeDetail> ChequeDetails { get; set; }

	//public virtual DbSet<ChequeDetailPayment> ChequeDetailPayments { get; set; }

	//public virtual DbSet<ChequeHistory> ChequeHistories { get; set; }

	//public virtual DbSet<ChequePrintHistory> ChequePrintHistories { get; set; }

	//public virtual DbSet<Collection> Collections { get; set; }

	//public virtual DbSet<CollectionBuyer> CollectionBuyers { get; set; }

	//public virtual DbSet<CollectionHire> CollectionHires { get; set; }

	//public virtual DbSet<CollectionIndent> CollectionIndents { get; set; }

	//public virtual DbSet<CollectionInvoice> CollectionInvoices { get; set; }

	//public virtual DbSet<CollectionNo> CollectionNos { get; set; }

	//public virtual DbSet<CollectionTax> CollectionTaxes { get; set; }

	//public virtual DbSet<Color> Colors { get; set; }

	//public virtual DbSet<ComComNotificationLog> ComComNotificationLogs { get; set; }

	//public virtual DbSet<ComComProcess> ComComProcesses { get; set; }

	//public virtual DbSet<ComComProcessDetail> ComComProcessDetails { get; set; }

	//public virtual DbSet<ComComVariableField> ComComVariableFields { get; set; }

	//public virtual DbSet<ComNotificationType> ComNotificationTypes { get; set; }

	//public virtual DbSet<ComNotificationTypeDetail> ComNotificationTypeDetails { get; set; }

	//public virtual DbSet<ComTemplateMain> ComTemplateMains { get; set; }

	//public virtual DbSet<ComTemplateTag> ComTemplateTags { get; set; }

	public virtual DbSet<Company> Companys { get; set; }

	//public virtual DbSet<CompanyWeb> CompanyWebs { get; set; }

	//public virtual DbSet<ComplainReceived> ComplainReceiveds { get; set; }

	//public virtual DbSet<ComplainReceivedDetail> ComplainReceivedDetails { get; set; }

	//public virtual DbSet<ComplainReceivedDetailProblem> ComplainReceivedDetailProblems { get; set; }

	//public virtual DbSet<ConditionalCreditDay> ConditionalCreditDays { get; set; }

	//public virtual DbSet<ConditionalCreditLimitRequisition> ConditionalCreditLimitRequisitions { get; set; }

	//public virtual DbSet<ConditionalCreditLimitRequisitionDetail> ConditionalCreditLimitRequisitionDetails { get; set; }

	//public virtual DbSet<ConditionalLimit> ConditionalLimits { get; set; }

	//public virtual DbSet<ConnectivityType> ConnectivityTypes { get; set; }

	//public virtual DbSet<ContraAccount> ContraAccounts { get; set; }

	//public virtual DbSet<Control> Controls { get; set; }

	//public virtual DbSet<ControlAccount> ControlAccounts { get; set; }

	//public virtual DbSet<Conversion> Conversions { get; set; }

	//public virtual DbSet<ConversionBatch> ConversionBatches { get; set; }

	//public virtual DbSet<ConversionBatchDetail> ConversionBatchDetails { get; set; }

	//public virtual DbSet<ConversionDetail> ConversionDetails { get; set; }

	//public virtual DbSet<ConversionDetailSerial> ConversionDetailSerials { get; set; }

	//public virtual DbSet<CorpQuotation> CorpQuotations { get; set; }

	//public virtual DbSet<CorpQuotationAttachment> CorpQuotationAttachments { get; set; }

	//public virtual DbSet<CorpQuotationDetail> CorpQuotationDetails { get; set; }

	//public virtual DbSet<CorpQuotationDetailRevision> CorpQuotationDetailRevisions { get; set; }

	//public virtual DbSet<CorpQuotationRevision> CorpQuotationRevisions { get; set; }

	//public virtual DbSet<CorpQuotationTax> CorpQuotationTaxes { get; set; }

	//public virtual DbSet<CorpQuotationTaxRevision> CorpQuotationTaxRevisions { get; set; }

	//public virtual DbSet<CostSheet> CostSheets { get; set; }

	//public virtual DbSet<CostSheetBc> CostSheetBcs { get; set; }

	//public virtual DbSet<CostSheetBlcltr> CostSheetBlcltrs { get; set; }

	//public virtual DbSet<CostSheetCnf> CostSheetCnfs { get; set; }

	//public virtual DbSet<CostSheetDuty> CostSheetDuties { get; set; }

	//public virtual DbSet<CostSheetFreight> CostSheetFreights { get; set; }

	//public virtual DbSet<CostSheetIn> CostSheetIns { get; set; }

	//public virtual DbSet<CostSheetLimdetail> CostSheetLimdetails { get; set; }

	//public virtual DbSet<CostSheetPsisg> CostSheetPsisgs { get; set; }

	//public virtual DbSet<Country> Countries { get; set; }

	//public virtual DbSet<CreditCollectionMonitoring> CreditCollectionMonitorings { get; set; }

	//public virtual DbSet<CreditManagementLog> CreditManagementLogs { get; set; }

	//public virtual DbSet<CreditNote> CreditNotes { get; set; }

	//public virtual DbSet<CreditNoteDetail> CreditNoteDetails { get; set; }

	//public virtual DbSet<CreditNoteDetailSerial> CreditNoteDetailSerials { get; set; }

	//public virtual DbSet<CreditNoteRequisition> CreditNoteRequisitions { get; set; }

	//public virtual DbSet<CreditNoteRequistionDetail> CreditNoteRequistionDetails { get; set; }

	//public virtual DbSet<CrmBuyerCommunication> CrmBuyerCommunications { get; set; }

	//public virtual DbSet<CrmBuyerStatus> CrmBuyerStatuses { get; set; }

	//public virtual DbSet<CrmBuyerSurveyDetail> CrmBuyerSurveyDetails { get; set; }

	//public virtual DbSet<CrmBuyerSurveyDetailProduct> CrmBuyerSurveyDetailProducts { get; set; }

	//public virtual DbSet<CrmBuyerSurveyDetailProductTemplate> CrmBuyerSurveyDetailProductTemplates { get; set; }

	//public virtual DbSet<CrmCommunicationType> CrmCommunicationTypes { get; set; }

	//public virtual DbSet<CrmInstallationStatus> CrmInstallationStatuses { get; set; }

	//public virtual DbSet<CrmLeadForward> CrmLeadForwards { get; set; }

	//public virtual DbSet<CrmSource> CrmSources { get; set; }

	//public virtual DbSet<Cssheet> Cssheets { get; set; }

	//public virtual DbSet<CssheetDetail> CssheetDetails { get; set; }

	//public virtual DbSet<CurrencyRate> CurrencyRates { get; set; }

	//public virtual DbSet<CurrentStock> CurrentStocks { get; set; }

	//public virtual DbSet<CurrentStockDetail> CurrentStockDetails { get; set; }

	//public virtual DbSet<CustomDuty> CustomDuties { get; set; }

	//public virtual DbSet<CustomerDelivery> CustomerDeliveries { get; set; }

	//public virtual DbSet<CustomerDeliveryDetail> CustomerDeliveryDetails { get; set; }

	//public virtual DbSet<CustomerDemandOrder> CustomerDemandOrders { get; set; }

	//public virtual DbSet<CustomerDemandOrderDetail> CustomerDemandOrderDetails { get; set; }

	//public virtual DbSet<CustomerDemandOrderHire> CustomerDemandOrderHires { get; set; }

	//public virtual DbSet<CustomerDemandOrderHirePaymentSchedule> CustomerDemandOrderHirePaymentSchedules { get; set; }

	//public virtual DbSet<CustomerInsurance> CustomerInsurances { get; set; }

	//public virtual DbSet<CustomerInsuranceHistory> CustomerInsuranceHistories { get; set; }

	//public virtual DbSet<CustomerStatus> CustomerStatuses { get; set; }

	//public virtual DbSet<CustomerStatusReason> CustomerStatusReasons { get; set; }

	//public virtual DbSet<DailyLedger> DailyLedgers { get; set; }

	//public virtual DbSet<DataForSync> DataForSyncs { get; set; }

	//public virtual DbSet<DebitNote> DebitNotes { get; set; }

	//public virtual DbSet<DebitNoteDetail> DebitNoteDetails { get; set; }

	//public virtual DbSet<DebitNoteDetailSerial> DebitNoteDetailSerials { get; set; }

	//public virtual DbSet<DefaultSupportUser> DefaultSupportUsers { get; set; }

	//public virtual DbSet<DeliveryFromProductionFloor> DeliveryFromProductionFloors { get; set; }

	//public virtual DbSet<DeliveryFromProductionFloorDetail> DeliveryFromProductionFloorDetails { get; set; }

	//public virtual DbSet<DeliveryOrder> DeliveryOrders { get; set; }

	//public virtual DbSet<DeliveryOrderDetail> DeliveryOrderDetails { get; set; }

	//public virtual DbSet<DeliveryOrderDetailSerial> DeliveryOrderDetailSerials { get; set; }

	//public virtual DbSet<Department> Departments { get; set; }

	//public virtual DbSet<DepreciationPolicy> DepreciationPolicies { get; set; }

	//public virtual DbSet<Designation> Designations { get; set; }

	//public virtual DbSet<DevelopmentTool> DevelopmentTools { get; set; }

	//public virtual DbSet<Discount> Discounts { get; set; }

	//public virtual DbSet<DiscountAllAuthority> DiscountAllAuthorities { get; set; }

	//public virtual DbSet<DiscountDetail> DiscountDetails { get; set; }

	//public virtual DbSet<DiscountProductGroupBuyer> DiscountProductGroupBuyers { get; set; }

	//public virtual DbSet<DiscountType> DiscountTypes { get; set; }

	//public virtual DbSet<DiscountTypeDetail> DiscountTypeDetails { get; set; }

	//public virtual DbSet<DiscountUser> DiscountUsers { get; set; }

	//public virtual DbSet<DistributorAndAccountsHeadAssignHistory> DistributorAndAccountsHeadAssignHistories { get; set; }

	//public virtual DbSet<District> Districts { get; set; }

	//public virtual DbSet<Division> Divisions { get; set; }

	//public virtual DbSet<Employee> Employees { get; set; }

	//public virtual DbSet<EmployeeAllAuthority> EmployeeAllAuthorities { get; set; }

	//public virtual DbSet<EmployeeAssignToDistributor> EmployeeAssignToDistributors { get; set; }

	//public virtual DbSet<EmployeeEmployeeAssign> EmployeeEmployeeAssigns { get; set; }

	//public virtual DbSet<EmployeeGeneratedSalary> EmployeeGeneratedSalaries { get; set; }

	//public virtual DbSet<EmployeeGeneratedSalaryDetail> EmployeeGeneratedSalaryDetails { get; set; }

	//public virtual DbSet<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPayments { get; set; }

	//public virtual DbSet<EmployeeLocationAssign> EmployeeLocationAssigns { get; set; }

	//public virtual DbSet<EventLedger> EventLedgers { get; set; }

	//public virtual DbSet<EventLedgerDetail> EventLedgerDetails { get; set; }

	//public virtual DbSet<EventTask> EventTasks { get; set; }

	//public virtual DbSet<EventTaskListMonitoring> EventTaskListMonitorings { get; set; }

	//public virtual DbSet<EventTaskListMonitoringDetail> EventTaskListMonitoringDetails { get; set; }

	//public virtual DbSet<ExportLc> ExportLcs { get; set; }

	//public virtual DbSet<ExportLcdetail> ExportLcdetails { get; set; }

	//public virtual DbSet<Fdrsetup> Fdrsetups { get; set; }

	//public virtual DbSet<Feature> Features { get; set; }

	//public virtual DbSet<FeatureDetail> FeatureDetails { get; set; }

	//public virtual DbSet<FeatureLoadingOption> FeatureLoadingOptions { get; set; }

	//public virtual DbSet<FeatureValue> FeatureValues { get; set; }

	//public virtual DbSet<FinancialActivity> FinancialActivities { get; set; }

	//public virtual DbSet<FinancialSubActivity> FinancialSubActivities { get; set; }

	//public virtual DbSet<FixedAccountsId> FixedAccountsIds { get; set; }

	//public virtual DbSet<FixedAsset> FixedAssets { get; set; }

	//public virtual DbSet<FixedTaskTemplate> FixedTaskTemplates { get; set; }

	//public virtual DbSet<FixedTaskTemplateDocaccess> FixedTaskTemplateDocaccesses { get; set; }

	//public virtual DbSet<FixedTaskTemplateEmail> FixedTaskTemplateEmails { get; set; }

	//public virtual DbSet<FixedTaskTemplateNotification> FixedTaskTemplateNotifications { get; set; }

	//public virtual DbSet<FixedTaskTemplateResource> FixedTaskTemplateResources { get; set; }

	//public virtual DbSet<FixedTaskTemplateTask> FixedTaskTemplateTasks { get; set; }

	//public virtual DbSet<FixedTaskTemplateTaskPredesessor> FixedTaskTemplateTaskPredesessors { get; set; }

	//public virtual DbSet<FixedTaskTemplateViewingOption> FixedTaskTemplateViewingOptions { get; set; }

	//public virtual DbSet<FixedValueType> FixedValueTypes { get; set; }

	//public virtual DbSet<FormSetting> FormSettings { get; set; }

	//public virtual DbSet<FormSettingDetail> FormSettingDetails { get; set; }

	//public virtual DbSet<GreetingsMessage> GreetingsMessages { get; set; }

	//public virtual DbSet<Grn> Grns { get; set; }

	//public virtual DbSet<Grndetail> Grndetails { get; set; }

	//public virtual DbSet<GrndetailSerial> GrndetailSerials { get; set; }

	//public virtual DbSet<GroupChangesLog> GroupChangesLogs { get; set; }

	//public virtual DbSet<HelpTextFile> HelpTextFiles { get; set; }

	//public virtual DbSet<HelpVideoFile> HelpVideoFiles { get; set; }

	//public virtual DbSet<ImportIn> ImportIns { get; set; }

	//public virtual DbSet<ImportInDetail> ImportInDetails { get; set; }

	//public virtual DbSet<ImportInDetailSerial> ImportInDetailSerials { get; set; }

	//public virtual DbSet<ImportMonitoring> ImportMonitorings { get; set; }

	//public virtual DbSet<IndentDetailDistributor> IndentDetailDistributors { get; set; }

	//public virtual DbSet<IndentDetailLpurchaseInDistributor> IndentDetailLpurchaseInDistributors { get; set; }

	//public virtual DbSet<IndentDetailSalesOrderDistributor> IndentDetailSalesOrderDistributors { get; set; }

	//public virtual DbSet<IndentDistributor> IndentDistributors { get; set; }

	//public virtual DbSet<IndentNo> IndentNos { get; set; }

	//public virtual DbSet<InvoiceNo> InvoiceNos { get; set; }

	//public virtual DbSet<InvoiceTemplate> InvoiceTemplates { get; set; }

	//public virtual DbSet<Language> Languages { get; set; }

	//public virtual DbSet<Lcinterest> Lcinterests { get; set; }

	//public virtual DbSet<LedgerCombinedStock> LedgerCombinedStocks { get; set; }

	//public virtual DbSet<Level> Levels { get; set; }

	//public virtual DbSet<Limstock> Limstocks { get; set; }

	public virtual DbSet<Location> Locations { get; set; }

	//public virtual DbSet<LpurchaseIn> LpurchaseIns { get; set; }

	//public virtual DbSet<LpurchaseInAdditional> LpurchaseInAdditionals { get; set; }

	//public virtual DbSet<LpurchaseInDetail> LpurchaseInDetails { get; set; }

	//public virtual DbSet<LpurchaseInDetailAdditionalCost> LpurchaseInDetailAdditionalCosts { get; set; }

	//public virtual DbSet<LpurchaseInDetailSerial> LpurchaseInDetailSerials { get; set; }

	//public virtual DbSet<LpurchaseInDetailTax> LpurchaseInDetailTaxes { get; set; }

	//public virtual DbSet<LpurchaseInNo> LpurchaseInNos { get; set; }

	//public virtual DbSet<Misscorecard> Misscorecards { get; set; }

	//public virtual DbSet<Misscorecarddetail> Misscorecarddetails { get; set; }

	//public virtual DbSet<MisscorecarddetailOld> MisscorecarddetailOlds { get; set; }

	//public virtual DbSet<Misscorecarditem> Misscorecarditems { get; set; }

	//public virtual DbSet<Misscorecarduser> Misscorecardusers { get; set; }

	//public virtual DbSet<MisuserPermission> MisuserPermissions { get; set; }

	//public virtual DbSet<MobileBanner> MobileBanners { get; set; }

	//public virtual DbSet<MobileCustomerGroupPointsLevel> MobileCustomerGroupPointsLevels { get; set; }

	//public virtual DbSet<MobileDberrorLog> MobileDberrorLogs { get; set; }

	//public virtual DbSet<MobileMyList> MobileMyLists { get; set; }

	//public virtual DbSet<MobileNotification> MobileNotifications { get; set; }

	//public virtual DbSet<MobileSalesOrderReview> MobileSalesOrderReviews { get; set; }

	//public virtual DbSet<MobileSendInvite> MobileSendInvites { get; set; }

	//public virtual DbSet<MobileWallet> MobileWallets { get; set; }

	//public virtual DbSet<MobileWalletCommission> MobileWalletCommissions { get; set; }

	//public virtual DbSet<MobileWalletLocationWiseOb> MobileWalletLocationWiseObs { get; set; }

	//public virtual DbSet<MobileWalletTransaction> MobileWalletTransactions { get; set; }

	//public virtual DbSet<MultiLanguageCaption> MultiLanguageCaptions { get; set; }

	//public virtual DbSet<MultiLevelApproval> MultiLevelApprovals { get; set; }

	//public virtual DbSet<MultiLevelApprovalConfig> MultiLevelApprovalConfigs { get; set; }

	//public virtual DbSet<MultiLevelApprovalConfigDetail> MultiLevelApprovalConfigDetails { get; set; }

	//public virtual DbSet<MultiLevelApprovalMatrix> MultiLevelApprovalMatrices { get; set; }

	//public virtual DbSet<MultiLevelApprovalMatrixInitiator> MultiLevelApprovalMatrixInitiators { get; set; }

	//public virtual DbSet<MultiLevelApprovalMatrixProductGroup> MultiLevelApprovalMatrixProductGroups { get; set; }

	//public virtual DbSet<MultipleVoucherMatching> MultipleVoucherMatchings { get; set; }

	//public virtual DbSet<Notification> Notifications { get; set; }

	//public virtual DbSet<NotificationConfiguration> NotificationConfigurations { get; set; }

	//public virtual DbSet<NotificationLog> NotificationLogs { get; set; }

	//public virtual DbSet<NotificationMode> NotificationModes { get; set; }

	//public virtual DbSet<NotificationReceiver> NotificationReceivers { get; set; }

	//public virtual DbSet<NotificationSchedule> NotificationSchedules { get; set; }

	//public virtual DbSet<OmsConfiguration> OmsConfigurations { get; set; }

	//public virtual DbSet<OpeningProductSerial> OpeningProductSerials { get; set; }

	//public virtual DbSet<Payment> Payments { get; set; }

	//public virtual DbSet<PaymentAttachment> PaymentAttachments { get; set; }

	//public virtual DbSet<PaymentIndent> PaymentIndents { get; set; }

	//public virtual DbSet<PaymentMode> PaymentModes { get; set; }

	//public virtual DbSet<PaymentPurchase> PaymentPurchases { get; set; }

	//public virtual DbSet<PaymentRequisition> PaymentRequisitions { get; set; }

	//public virtual DbSet<PaymentRequisitionDetail> PaymentRequisitionDetails { get; set; }

	//public virtual DbSet<PaymentTax> PaymentTaxes { get; set; }

	//public virtual DbSet<PaymentTerm> PaymentTerms { get; set; }

	//public virtual DbSet<PdtBatch> PdtBatches { get; set; }

	//public virtual DbSet<PdtBatchDetail> PdtBatchDetails { get; set; }

	//public virtual DbSet<PdtJobOrder> PdtJobOrders { get; set; }

	//public virtual DbSet<PdtJobOrderDetail> PdtJobOrderDetails { get; set; }

	//public virtual DbSet<PdtProductionRatioInputMaterialDetailTax> PdtProductionRatioInputMaterialDetailTaxes { get; set; }

	//public virtual DbSet<PermanentJourneyPlanner> PermanentJourneyPlanners { get; set; }

	//public virtual DbSet<Pinvoice> Pinvoices { get; set; }

	//public virtual DbSet<PinvoiceDetail> PinvoiceDetails { get; set; }

	//public virtual DbSet<PinvoiceDetailDuty> PinvoiceDetailDuties { get; set; }

	//public virtual DbSet<PinvoiceExport> PinvoiceExports { get; set; }

	//public virtual DbSet<PinvoiceExportAdditional> PinvoiceExportAdditionals { get; set; }

	//public virtual DbSet<PinvoiceExportDetail> PinvoiceExportDetails { get; set; }

	//public virtual DbSet<Point> Points { get; set; }

	//public virtual DbSet<Pop> Pops { get; set; }

	//public virtual DbSet<PortInformation> PortInformations { get; set; }

	//public virtual DbSet<PostedTransaction> PostedTransactions { get; set; }

	//public virtual DbSet<PpmBenefit> PpmBenefits { get; set; }

	//public virtual DbSet<PpmBenefitFreeProduct> PpmBenefitFreeProducts { get; set; }

	//public virtual DbSet<PpmBenefitIncurred> PpmBenefitIncurreds { get; set; }

	//public virtual DbSet<PpmBenefitIncurredDetail> PpmBenefitIncurredDetails { get; set; }

	//public virtual DbSet<PpmBenefitInvoiceRange> PpmBenefitInvoiceRanges { get; set; }

	//public virtual DbSet<PpmBenefitLocation> PpmBenefitLocations { get; set; }

	//public virtual DbSet<PpmBenefitProductDiscount> PpmBenefitProductDiscounts { get; set; }

	//public virtual DbSet<PpmBenefitQuantityRange> PpmBenefitQuantityRanges { get; set; }

	//public virtual DbSet<PpmBenefitType> PpmBenefitTypes { get; set; }

	//public virtual DbSet<PpmPackage> PpmPackages { get; set; }

	//public virtual DbSet<PpmPackageDetailBuyerArea> PpmPackageDetailBuyerAreas { get; set; }

	//public virtual DbSet<PpmPackageDetailBuyerGroupGrade> PpmPackageDetailBuyerGroupGrades { get; set; }

	//public virtual DbSet<PpmPackageDetailSalesType> PpmPackageDetailSalesTypes { get; set; }

	//public virtual DbSet<PpmPdtComb1> PpmPdtComb1s { get; set; }

	//public virtual DbSet<PpmPdtComb2> PpmPdtComb2s { get; set; }

	//public virtual DbSet<PpmPdtComb3> PpmPdtComb3s { get; set; }

	//public virtual DbSet<PpmPdtComb4> PpmPdtComb4s { get; set; }

	//public virtual DbSet<PpmPdtComb6> PpmPdtComb6s { get; set; }

	//public virtual DbSet<PpmProcessLog> PpmProcessLogs { get; set; }

	//public virtual DbSet<PpmProcessLogDetail> PpmProcessLogDetails { get; set; }

	//public virtual DbSet<PreImportIn> PreImportIns { get; set; }

	//public virtual DbSet<PreImportInDetail> PreImportInDetails { get; set; }

	//public virtual DbSet<Price> Prices { get; set; }

	//public virtual DbSet<PriceAllAuthority> PriceAllAuthorities { get; set; }

	//public virtual DbSet<PriceDetail> PriceDetails { get; set; }

	//public virtual DbSet<PriceProductBuyer> PriceProductBuyers { get; set; }

	//public virtual DbSet<PriceProductGroupBuyer> PriceProductGroupBuyers { get; set; }

	//public virtual DbSet<PriceType> PriceTypes { get; set; }

	//public virtual DbSet<PriceTypeDetail> PriceTypeDetails { get; set; }

	//public virtual DbSet<PriceUser> PriceUsers { get; set; }

	//public virtual DbSet<PrintTracking> PrintTrackings { get; set; }

	//public virtual DbSet<Problem> Problems { get; set; }

	//public virtual DbSet<ProcurementRequisition> ProcurementRequisitions { get; set; }

	//public virtual DbSet<ProcurementRequisitionDetail> ProcurementRequisitionDetails { get; set; }

	//public virtual DbSet<Product> Products { get; set; }

	//public virtual DbSet<ProductAccount> ProductAccounts { get; set; }

	//public virtual DbSet<ProductAdditional> ProductAdditionals { get; set; }

	//public virtual DbSet<ProductAttachment> ProductAttachments { get; set; }

	//public virtual DbSet<ProductBonu> ProductBonus { get; set; }

	//public virtual DbSet<ProductCategoryAttachment> ProductCategoryAttachments { get; set; }

	//public virtual DbSet<ProductCharge> ProductCharges { get; set; }

	//public virtual DbSet<ProductDimension> ProductDimensions { get; set; }

	//public virtual DbSet<ProductForecastAverageSale> ProductForecastAverageSales { get; set; }

	//public virtual DbSet<ProductForecastDetail> ProductForecastDetails { get; set; }

	//public virtual DbSet<ProductForecastImport> ProductForecastImports { get; set; }

	//public virtual DbSet<ProductForecastMaster> ProductForecastMasters { get; set; }

	//public virtual DbSet<ProductForecastShipment> ProductForecastShipments { get; set; }

	//public virtual DbSet<ProductGroup> ProductGroups { get; set; }

	//public virtual DbSet<ProductGroupAttachment> ProductGroupAttachments { get; set; }

	//public virtual DbSet<ProductGroupTax> ProductGroupTaxes { get; set; }

	//public virtual DbSet<ProductName> ProductNames { get; set; }

	//public virtual DbSet<ProductRelatedProduct> ProductRelatedProducts { get; set; }

	//public virtual DbSet<ProductReview> ProductReviews { get; set; }

	//public virtual DbSet<ProductSparePart> ProductSpareParts { get; set; }

	//public virtual DbSet<ProductStockControl> ProductStockControls { get; set; }

	//public virtual DbSet<ProductTax> ProductTaxes { get; set; }

	//public virtual DbSet<ProductTaxVm> ProductTaxVms { get; set; }

	//public virtual DbSet<ProductTaxVmHscode> ProductTaxVmHscodes { get; set; }

	//public virtual DbSet<ProductTheftProtection> ProductTheftProtections { get; set; }

	//public virtual DbSet<ProductWarranty> ProductWarranties { get; set; }

	//public virtual DbSet<ProductionMonitoring> ProductionMonitorings { get; set; }

	//public virtual DbSet<Profession> Professions { get; set; }

	//public virtual DbSet<Project> Projects { get; set; }

	//public virtual DbSet<ProjectCostPhase> ProjectCostPhases { get; set; }

	//public virtual DbSet<ProjectCostPhaseSetup> ProjectCostPhaseSetups { get; set; }

	//public virtual DbSet<ProjectGroup> ProjectGroups { get; set; }

	//public virtual DbSet<ProjectInventory> ProjectInventories { get; set; }

	//public virtual DbSet<ProjectInventoryExe> ProjectInventoryExes { get; set; }

	//public virtual DbSet<ProjectResourceExe> ProjectResourceExes { get; set; }

	//public virtual DbSet<ProjectRole> ProjectRoles { get; set; }

	//public virtual DbSet<ProjectTask> ProjectTasks { get; set; }

	//public virtual DbSet<ProjectTaskExe> ProjectTaskExes { get; set; }

	//public virtual DbSet<ProjectTaskExeAttachment> ProjectTaskExeAttachments { get; set; }

	//public virtual DbSet<ProjectTaskOh> ProjectTaskOhs { get; set; }

	//public virtual DbSet<ProjectTaskOhexe> ProjectTaskOhexes { get; set; }

	//public virtual DbSet<ProjectTaskPredesessor> ProjectTaskPredesessors { get; set; }

	//public virtual DbSet<ProjectTaskResource> ProjectTaskResources { get; set; }

	//public virtual DbSet<ProjectUser> ProjectUsers { get; set; }

	//public virtual DbSet<PurchaseAdditionalCost> PurchaseAdditionalCosts { get; set; }

	//public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

	//public virtual DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

	//public virtual DbSet<PurchaseOrderDetailTax> PurchaseOrderDetailTaxes { get; set; }

	//public virtual DbSet<PurchaseReturn> PurchaseReturns { get; set; }

	//public virtual DbSet<PurchaseReturnDetail> PurchaseReturnDetails { get; set; }

	//public virtual DbSet<PurchaseReturnDetailSerial> PurchaseReturnDetailSerials { get; set; }

	//public virtual DbSet<PurchaseReturnDetailTax> PurchaseReturnDetailTaxes { get; set; }

	//public virtual DbSet<Quotation> Quotations { get; set; }

	//public virtual DbSet<QuotationDetail> QuotationDetails { get; set; }

	//public virtual DbSet<Reason> Reasons { get; set; }

	//public virtual DbSet<ReceiveFromProductionFloor> ReceiveFromProductionFloors { get; set; }

	//public virtual DbSet<ReceiveFromProductionFloorDetail> ReceiveFromProductionFloorDetails { get; set; }

	//public virtual DbSet<ReceiveFromStore> ReceiveFromStores { get; set; }

	//public virtual DbSet<ReceiveFromStoreDetail> ReceiveFromStoreDetails { get; set; }

	//public virtual DbSet<RechargeManagement> RechargeManagements { get; set; }

	//public virtual DbSet<Region> Regions { get; set; }

	//public virtual DbSet<RegionMaster> RegionMasters { get; set; }

	//public virtual DbSet<ReplacedProductIn> ReplacedProductIns { get; set; }

	//public virtual DbSet<ReplacedProductInDetail> ReplacedProductInDetails { get; set; }

	//public virtual DbSet<ReplacementOut> ReplacementOuts { get; set; }

	//public virtual DbSet<ReplacementOutDetail> ReplacementOutDetails { get; set; }

	//public virtual DbSet<ReplacementOutDetailProblem> ReplacementOutDetailProblems { get; set; }

	//public virtual DbSet<ReportMaster> ReportMasters { get; set; }

	//public virtual DbSet<ReportMasterDetail> ReportMasterDetails { get; set; }

	//public virtual DbSet<ReportNameTrack> ReportNameTracks { get; set; }

	//public virtual DbSet<Rmaadjustment> Rmaadjustments { get; set; }

	//public virtual DbSet<Rmastock> Rmastocks { get; set; }

	//public virtual DbSet<RmastockAdjustment> RmastockAdjustments { get; set; }

	//public virtual DbSet<RmastockAdjustmentDetail> RmastockAdjustmentDetails { get; set; }

	//public virtual DbSet<RmastockAdjustmentDetailSerial> RmastockAdjustmentDetailSerials { get; set; }

	//public virtual DbSet<Rmatransfer> Rmatransfers { get; set; }

	//public virtual DbSet<RmatransferDetail> RmatransferDetails { get; set; }

	//public virtual DbSet<RmatransferDetailSerial> RmatransferDetailSerials { get; set; }

	//public virtual DbSet<RmatransferReceive> RmatransferReceives { get; set; }

	//public virtual DbSet<SalaryAllowance> SalaryAllowances { get; set; }

	//public virtual DbSet<SalesCharge> SalesCharges { get; set; }

	//public virtual DbSet<SalesDeliveryPlan> SalesDeliveryPlans { get; set; }

	//public virtual DbSet<SalesDetail> SalesDetails { get; set; }

	//public virtual DbSet<SalesDetailAdditionalInformation> SalesDetailAdditionalInformations { get; set; }

	//public virtual DbSet<SalesDetailCollection> SalesDetailCollections { get; set; }

	//public virtual DbSet<SalesInvoice> SalesInvoices { get; set; }

	//public virtual DbSet<SalesInvoiceDetail> SalesInvoiceDetails { get; set; }

	//public virtual DbSet<SalesOrder> SalesOrders { get; set; }

	//public virtual DbSet<SalesOrderAttachment> SalesOrderAttachments { get; set; }

	//public virtual DbSet<SalesOrderCharge> SalesOrderCharges { get; set; }

	//public virtual DbSet<SalesOrderDelivery> SalesOrderDeliveries { get; set; }

	//public virtual DbSet<SalesOrderDetail> SalesOrderDetails { get; set; }

	//public virtual DbSet<SalesOrderDetailBonu> SalesOrderDetailBonus { get; set; }

	//public virtual DbSet<SalesOrderDetailTax> SalesOrderDetailTaxes { get; set; }

	//public virtual DbSet<SalesOrderDownTime> SalesOrderDownTimes { get; set; }

	//public virtual DbSet<SalesOrderExchange> SalesOrderExchanges { get; set; }

	//public virtual DbSet<SalesOrderHire> SalesOrderHires { get; set; }

	//public virtual DbSet<SalesOrderHirePaymentSchedule> SalesOrderHirePaymentSchedules { get; set; }

	//public virtual DbSet<SalesOrderIsp> SalesOrderIsps { get; set; }

	//public virtual DbSet<SalesOrderNo> SalesOrderNos { get; set; }

	//public virtual DbSet<SalesOrderOrderMonitoring> SalesOrderOrderMonitorings { get; set; }

	//public virtual DbSet<SalesOrderPo> SalesOrderPos { get; set; }

	//public virtual DbSet<SalesOrderProposedPaymentTerm> SalesOrderProposedPaymentTerms { get; set; }

	//public virtual DbSet<SalesReturn> SalesReturns { get; set; }

	//public virtual DbSet<SalesReturnDetail> SalesReturnDetails { get; set; }

	//public virtual DbSet<SalesReturnDetailSerial> SalesReturnDetailSerials { get; set; }

	//public virtual DbSet<SalesReturnDetailTax> SalesReturnDetailTaxes { get; set; }

	//public virtual DbSet<SalesTeam> SalesTeams { get; set; }

	//public virtual DbSet<SecretQuestion> SecretQuestions { get; set; }

	//public virtual DbSet<SecurityAction> SecurityActions { get; set; }

	//public virtual DbSet<SecurityActivityUserAccountsHead> SecurityActivityUserAccountsHeads { get; set; }

	//public virtual DbSet<SecurityActivityUserBgpm> SecurityActivityUserBgpms { get; set; }

	//public virtual DbSet<SecurityActivityUserBuyerBe> SecurityActivityUserBuyerBes { get; set; }

	//public virtual DbSet<SecurityActivityUserProductGroup> SecurityActivityUserProductGroups { get; set; }

	//public virtual DbSet<SecurityMenu> SecurityMenus { get; set; }

	//public virtual DbSet<SecurityMenuAudit> SecurityMenuAudits { get; set; }

	//public virtual DbSet<SecurityMenuBiznessEvent> SecurityMenuBiznessEvents { get; set; }

	//public virtual DbSet<SecurityMenuVersion> SecurityMenuVersions { get; set; }

	//public virtual DbSet<SecurityMenuVersionExecuted> SecurityMenuVersionExecuteds { get; set; }

	//public virtual DbSet<SecurityModule> SecurityModules { get; set; }

	//public virtual DbSet<SecurityReport> SecurityReports { get; set; }

	//public virtual DbSet<SecurityReportLevel> SecurityReportLevels { get; set; }

	//public virtual DbSet<SecurityReportModule> SecurityReportModules { get; set; }

	//public virtual DbSet<SecurityReportUser> SecurityReportUsers { get; set; }

	public virtual DbSet<SecurityUser> SecurityUsers { get; set; }

	//public virtual DbSet<SecurityUserAttachment> SecurityUserAttachments { get; set; }

	//public virtual DbSet<SecurityUserDetail> SecurityUserDetails { get; set; }

	//public virtual DbSet<SecurityUserDetailLocation> SecurityUserDetailLocations { get; set; }

	//public virtual DbSet<SecurityUserMacaddress> SecurityUserMacaddresses { get; set; }

	//public virtual DbSet<SecurityUserOtpassword> SecurityUserOtpasswords { get; set; }

	//public virtual DbSet<ServiceCall> ServiceCalls { get; set; }

	//public virtual DbSet<ServiceUpgradeDowngrade> ServiceUpgradeDowngrades { get; set; }

	//public virtual DbSet<Size> Sizes { get; set; }

	//public virtual DbSet<Sla> Slas { get; set; }

	//public virtual DbSet<Sladay> Sladays { get; set; }

	//public virtual DbSet<SpareAddOn> SpareAddOns { get; set; }

	//public virtual DbSet<StockAdjustment> StockAdjustments { get; set; }

	//public virtual DbSet<StockAdjustmentDetail> StockAdjustmentDetails { get; set; }

	//public virtual DbSet<StockAdjustmentDetailSerial> StockAdjustmentDetailSerials { get; set; }

	//public virtual DbSet<StockInTransit> StockInTransits { get; set; }

	//public virtual DbSet<StockInTransitDetail> StockInTransitDetails { get; set; }

	//public virtual DbSet<StockInTransitNo> StockInTransitNos { get; set; }

	//public virtual DbSet<StockInTransitSerial> StockInTransitSerials { get; set; }

	//public virtual DbSet<StockTransfer> StockTransfers { get; set; }

	//public virtual DbSet<StockTransferDetail> StockTransferDetails { get; set; }

	//public virtual DbSet<StockTransferDetailTax> StockTransferDetailTaxes { get; set; }

	//public virtual DbSet<StockTransferInvoice> StockTransferInvoices { get; set; }

	//public virtual DbSet<StockTransferInvoiceDetail> StockTransferInvoiceDetails { get; set; }

	//public virtual DbSet<StockTransferInvoiceDetailSerial> StockTransferInvoiceDetailSerials { get; set; }

	//public virtual DbSet<StockTransferInvoiceNo> StockTransferInvoiceNos { get; set; }

	//public virtual DbSet<StockTransferReceive> StockTransferReceives { get; set; }

	//public virtual DbSet<StockTransferReceiveDetail> StockTransferReceiveDetails { get; set; }

	//public virtual DbSet<StockTransferReceiveNo> StockTransferReceiveNos { get; set; }

	//public virtual DbSet<StockTransferReceiveSerial> StockTransferReceiveSerials { get; set; }

	//public virtual DbSet<StockTransit> StockTransits { get; set; }

	//public virtual DbSet<SubGroup> SubGroups { get; set; }

	//public virtual DbSet<SubsidiaryAccount> SubsidiaryAccounts { get; set; }

	//public virtual DbSet<Supplier> Suppliers { get; set; }

	//public virtual DbSet<SupplierGroup> SupplierGroups { get; set; }

	//public virtual DbSet<SupplierMonthlyBalance> SupplierMonthlyBalances { get; set; }

	//public virtual DbSet<SupportTicketAttachment> SupportTicketAttachments { get; set; }

	//public virtual DbSet<SupportTicketComment> SupportTicketComments { get; set; }

	//public virtual DbSet<SupportTicketPriorty> SupportTicketPriorties { get; set; }

	//public virtual DbSet<SupportTicketStatus> SupportTicketStatuses { get; set; }

	//public virtual DbSet<SupportTicketSubject> SupportTicketSubjects { get; set; }

	//public virtual DbSet<SupportTicketType> SupportTicketTypes { get; set; }

	//public virtual DbSet<SupportTicketing> SupportTicketings { get; set; }

	//public virtual DbSet<SupportTicketingChangeLog> SupportTicketingChangeLogs { get; set; }

	//public virtual DbSet<SurveyNo> SurveyNos { get; set; }

	//public virtual DbSet<TargetBuyer> TargetBuyers { get; set; }

	//public virtual DbSet<TargetBuyerProduct> TargetBuyerProducts { get; set; }

	//public virtual DbSet<TargetSp> TargetSps { get; set; }

	//public virtual DbSet<TargetSpbuyerProduct> TargetSpbuyerProducts { get; set; }

	//public virtual DbSet<TargetSpproduct> TargetSpproducts { get; set; }

	//public virtual DbSet<TaskDocaccess> TaskDocaccesses { get; set; }

	//public virtual DbSet<TaskEmail> TaskEmails { get; set; }

	//public virtual DbSet<TaskNotification> TaskNotifications { get; set; }

	//public virtual DbSet<TaskViewingOption> TaskViewingOptions { get; set; }

	//public virtual DbSet<Tax> Taxes { get; set; }

	//public virtual DbSet<TaxPriceConfiguration> TaxPriceConfigurations { get; set; }

	//public virtual DbSet<TaxendingBalance> TaxendingBalances { get; set; }

	//public virtual DbSet<TaxincreaseDecreaseTransaction> TaxincreaseDecreaseTransactions { get; set; }

	//public virtual DbSet<TaxincreaseDecreaseType> TaxincreaseDecreaseTypes { get; set; }

	//public virtual DbSet<TaxtreasurySubmission> TaxtreasurySubmissions { get; set; }

	//public virtual DbSet<Team> Teams { get; set; }

	//public virtual DbSet<TempAccountsLedgerOrActualLedger> TempAccountsLedgerOrActualLedgers { get; set; }

	//public virtual DbSet<TempAllStockAccount> TempAllStockAccounts { get; set; }

	//public virtual DbSet<TempBackDatedCombinedStockDetail> TempBackDatedCombinedStockDetails { get; set; }

	//public virtual DbSet<TempBackDatedCombinedStockSummery> TempBackDatedCombinedStockSummeries { get; set; }

	//public virtual DbSet<TempBalanceSheetReport> TempBalanceSheetReports { get; set; }

	//public virtual DbSet<TempCorpVatTaxLedger> TempCorpVatTaxLedgers { get; set; }

	//public virtual DbSet<TempCostSheetCreatePreImportInNotCreated> TempCostSheetCreatePreImportInNotCreateds { get; set; }

	//public virtual DbSet<TempCqdcollection> TempCqdcollections { get; set; }

	//public virtual DbSet<TempCqhistory> TempCqhistories { get; set; }

	//public virtual DbSet<TempCreditList> TempCreditLists { get; set; }

	//public virtual DbSet<TempCreditListForDashBoard> TempCreditListForDashBoards { get; set; }

	//public virtual DbSet<TempCreditListInstant> TempCreditListInstants { get; set; }

	//public virtual DbSet<TempCreditRealizationMatrixLeft> TempCreditRealizationMatrixLefts { get; set; }

	//public virtual DbSet<TempCreditRealizationMatrixRight> TempCreditRealizationMatrixRights { get; set; }

	//public virtual DbSet<TempDistributionHierarchyWiseAndProductWiseOrderAnalysisReport> TempDistributionHierarchyWiseAndProductWiseOrderAnalysisReports { get; set; }

	//public virtual DbSet<TempFdrsummaryReport> TempFdrsummaryReports { get; set; }

	//public virtual DbSet<TempFinishGoodStockReport> TempFinishGoodStockReports { get; set; }

	//public virtual DbSet<TempImportedGoodsInspectionAndReceiveReport> TempImportedGoodsInspectionAndReceiveReports { get; set; }

	//public virtual DbSet<TempLcwiseProfitability> TempLcwiseProfitabilities { get; set; }

	//public virtual DbSet<TempLimStockReport> TempLimStockReports { get; set; }

	//public virtual DbSet<TempLimstockLedger> TempLimstockLedgers { get; set; }

	//public virtual DbSet<TempLimstockLedgerDetail> TempLimstockLedgerDetails { get; set; }

	//public virtual DbSet<TempLocationWiseInvoiceSummury> TempLocationWiseInvoiceSummuries { get; set; }

	//public virtual DbSet<TempLocationWiseSalesIncreaseDecreaseReport> TempLocationWiseSalesIncreaseDecreaseReports { get; set; }

	//public virtual DbSet<TempLocationWiseStockWithCost> TempLocationWiseStockWithCosts { get; set; }

	//public virtual DbSet<TempLocationWiseStockWithCostAndDate> TempLocationWiseStockWithCostAndDates { get; set; }

	//public virtual DbSet<TempMarketSalesCoverage> TempMarketSalesCoverages { get; set; }

	//public virtual DbSet<TempMyLocationAndSalesmanWiseTargetVsAchievement> TempMyLocationAndSalesmanWiseTargetVsAchievements { get; set; }

	//public virtual DbSet<TempNetSale> TempNetSales { get; set; }

	//public virtual DbSet<TempOrderReconciliationReport> TempOrderReconciliationReports { get; set; }

	//public virtual DbSet<TempPartyLedger> TempPartyLedgers { get; set; }

	//public virtual DbSet<TempPartyLedgerAllTransection> TempPartyLedgerAllTransections { get; set; }

	//public virtual DbSet<TempPosSalesManCommission> TempPosSalesManCommissions { get; set; }

	//public virtual DbSet<TempPosSalesManCommissionDetail> TempPosSalesManCommissionDetails { get; set; }

	//public virtual DbSet<TempPoscomissionReport> TempPoscomissionReports { get; set; }

	//public virtual DbSet<TempPoslifting> TempPosliftings { get; set; }

	//public virtual DbSet<TempPossalesGrowthReportMain> TempPossalesGrowthReportMains { get; set; }

	//public virtual DbSet<TempPossalesGrowthReportSub> TempPossalesGrowthReportSubs { get; set; }

	//public virtual DbSet<TempPreImportInWithStockValuation> TempPreImportInWithStockValuations { get; set; }

	//public virtual DbSet<TempPriceListReportModel> TempPriceListReportModels { get; set; }

	//public virtual DbSet<TempProductStatusStatement> TempProductStatusStatements { get; set; }

	//public virtual DbSet<TempProductWiseInvoiceSummury> TempProductWiseInvoiceSummuries { get; set; }

	//public virtual DbSet<TempRechargeManagement> TempRechargeManagements { get; set; }

	//public virtual DbSet<TempRmastockAgingReport> TempRmastockAgingReports { get; set; }

	//public virtual DbSet<TempRmastockLedger> TempRmastockLedgers { get; set; }

	//public virtual DbSet<TempRmastockLedgerDetail> TempRmastockLedgerDetails { get; set; }

	//public virtual DbSet<TempRmastockWithAvgCostAndReference> TempRmastockWithAvgCostAndReferences { get; set; }

	//public virtual DbSet<TempRptConversionSummaryReport> TempRptConversionSummaryReports { get; set; }

	//public virtual DbSet<TempRptImportStatusAgainstLc> TempRptImportStatusAgainstLcs { get; set; }

	//public virtual DbSet<TempRptProductWiseDetailsAverageSale> TempRptProductWiseDetailsAverageSales { get; set; }

	//public virtual DbSet<TempSalaryAdjustment> TempSalaryAdjustments { get; set; }

	//public virtual DbSet<TempSalesAnalysisReportProductVsparty> TempSalesAnalysisReportProductVsparties { get; set; }

	//public virtual DbSet<TempSalesManComissionReport> TempSalesManComissionReports { get; set; }

	//public virtual DbSet<TempSalesOrderWiseSalesSummuryReport> TempSalesOrderWiseSalesSummuryReports { get; set; }

	//public virtual DbSet<TempSalesPersonWiseCustomerPurchaseReportMain> TempSalesPersonWiseCustomerPurchaseReportMains { get; set; }

	//public virtual DbSet<TempSalesPersonWiseCustomerPurchaseReportSub> TempSalesPersonWiseCustomerPurchaseReportSubs { get; set; }

	//public virtual DbSet<TempStockLedger> TempStockLedgers { get; set; }

	//public virtual DbSet<TempStockLedgerDetail> TempStockLedgerDetails { get; set; }

	//public virtual DbSet<TempStockLedgerReportDeliveryWise> TempStockLedgerReportDeliveryWises { get; set; }

	//public virtual DbSet<TempStockWithAvgCostAndReference> TempStockWithAvgCostAndReferences { get; set; }

	//public virtual DbSet<TempStockWithAvgCostCrossTab> TempStockWithAvgCostCrossTabs { get; set; }

	//public virtual DbSet<TempTableForSalesCoverageSalesReport> TempTableForSalesCoverageSalesReports { get; set; }

	//public virtual DbSet<TempTableForSalesCoverageTargetAchivement> TempTableForSalesCoverageTargetAchivements { get; set; }

	//public virtual DbSet<TempTableForStockWithPriceListReport> TempTableForStockWithPriceListReports { get; set; }

	//public virtual DbSet<TempTrialBalance> TempTrialBalances { get; set; }

	//public virtual DbSet<TempYearWiseSalesComparisonReportSub> TempYearWiseSalesComparisonReportSubs { get; set; }

	//public virtual DbSet<Template> Templates { get; set; }

	//public virtual DbSet<TemplateInformation> TemplateInformations { get; set; }

	//public virtual DbSet<ThinksToDo> ThinksToDos { get; set; }

	//public virtual DbSet<TicketAssign> TicketAssigns { get; set; }

	//public virtual DbSet<TmpCreditAgingReport> TmpCreditAgingReports { get; set; }

	//public virtual DbSet<TmpCurrentStockPosition> TmpCurrentStockPositions { get; set; }

	//public virtual DbSet<TmpNetSalesReport> TmpNetSalesReports { get; set; }

	//public virtual DbSet<TmpPendingDeliveryReport> TmpPendingDeliveryReports { get; set; }

	//public virtual DbSet<TmpSalesActivity> TmpSalesActivities { get; set; }

	//public virtual DbSet<TmpSelfCompany> TmpSelfCompanies { get; set; }

	//public virtual DbSet<TmpTrialBalance> TmpTrialBalances { get; set; }

	//public virtual DbSet<TmpVoucherGeneration> TmpVoucherGenerations { get; set; }

	//public virtual DbSet<TmpVoucherGenerationAudit> TmpVoucherGenerationAudits { get; set; }

	//public virtual DbSet<TmpVoucherGenerationLog> TmpVoucherGenerationLogs { get; set; }

	//public virtual DbSet<Tower> Towers { get; set; }

	//public virtual DbSet<TransactionAging> TransactionAgings { get; set; }

	//public virtual DbSet<TransactionAgingDetail> TransactionAgingDetails { get; set; }

	//public virtual DbSet<TransferOrder> TransferOrders { get; set; }

	//public virtual DbSet<TransferOrderDetail> TransferOrderDetails { get; set; }

	//public virtual DbSet<TransferOrderDetailSerial> TransferOrderDetailSerials { get; set; }

	//public virtual DbSet<TransferStock> TransferStocks { get; set; }

	//public virtual DbSet<TransferStockDetail> TransferStockDetails { get; set; }

	//public virtual DbSet<UnitType> UnitTypes { get; set; }

	//public virtual DbSet<UserEntryExit> UserEntryExits { get; set; }

	//public virtual DbSet<VProductAmtServiceAmt> VProductAmtServiceAmts { get; set; }

	//public virtual DbSet<VataitopeningBalance> VataitopeningBalances { get; set; }

	//public virtual DbSet<VattaxAdjustment> VattaxAdjustments { get; set; }

	//public virtual DbSet<VehicleChargeType> VehicleChargeTypes { get; set; }

	//public virtual DbSet<VehicleExpense> VehicleExpenses { get; set; }

	//public virtual DbSet<VehicleFareChart> VehicleFareCharts { get; set; }

	//public virtual DbSet<VehicleFuelConsumption> VehicleFuelConsumptions { get; set; }

	//public virtual DbSet<VehicleFuelRate> VehicleFuelRates { get; set; }

	//public virtual DbSet<VehicleGroup> VehicleGroups { get; set; }

	//public virtual DbSet<VehicleInformation> VehicleInformations { get; set; }

	//public virtual DbSet<VehicleInformationAttachment> VehicleInformationAttachments { get; set; }

	//public virtual DbSet<VehicleMovement> VehicleMovements { get; set; }

	//public virtual DbSet<VehicleMovementDetail> VehicleMovementDetails { get; set; }

	//public virtual DbSet<VehicleMovementDetailOverHead> VehicleMovementDetailOverHeads { get; set; }

	//public virtual DbSet<VehicleRenewableCharge> VehicleRenewableCharges { get; set; }

	//public virtual DbSet<VehicleType> VehicleTypes { get; set; }

	//public virtual DbSet<VisitConvence> VisitConvences { get; set; }

	//public virtual DbSet<VisitConvenceDetail> VisitConvenceDetails { get; set; }

	//public virtual DbSet<VisitExecutionDetail> VisitExecutionDetails { get; set; }

	//public virtual DbSet<VisitPlanExecution> VisitPlanExecutions { get; set; }

	public virtual DbSet<Voucher> Vouchers { get; set; }

	//public virtual DbSet<VoucherConfigBackground> VoucherConfigBackgrounds { get; set; }

	//public virtual DbSet<VoucherConfigBackgroundDetail> VoucherConfigBackgroundDetails { get; set; }

	public virtual DbSet<VoucherDetail> VoucherDetails { get; set; }

	//public virtual DbSet<VoucherDetailCheque> VoucherDetailCheques { get; set; }

	//public virtual DbSet<VoucherMatching> VoucherMatchings { get; set; }

	//public virtual DbSet<VoucherMatchingDetail> VoucherMatchingDetails { get; set; }

	//public virtual DbSet<VoucherMatchingTag> VoucherMatchingTags { get; set; }

	public virtual DbSet<VoucherNo> VoucherNos { get; set; }

	//public virtual DbSet<VwChequePrintHistoryLastPrinted> VwChequePrintHistoryLastPrinteds { get; set; }

	//public virtual DbSet<VwChequePrintHistoryLastPrintedId> VwChequePrintHistoryLastPrintedIds { get; set; }

	//public virtual DbSet<VwImportInDetailSerial> VwImportInDetailSerials { get; set; }

	//public virtual DbSet<VwInvoiceReportMrcamountForMatchingStartingDate> VwInvoiceReportMrcamountForMatchingStartingDates { get; set; }

	//public virtual DbSet<VwInvoiceReportMrcamountForUnMatchingStartingDate> VwInvoiceReportMrcamountForUnMatchingStartingDates { get; set; }

	//public virtual DbSet<VwLpurchaseInDetailSerial> VwLpurchaseInDetailSerials { get; set; }

	//public virtual DbSet<VwTaxAmountBySalesOrderDetail> VwTaxAmountBySalesOrderDetails { get; set; }

	//public virtual DbSet<WeeklyHoliday> WeeklyHolidays { get; set; }

	//public virtual DbSet<YearEndClosing> YearEndClosings { get; set; }

	//public virtual DbSet<YearlyHoliday> YearlyHolidays { get; set; }

	//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
	//        => optionsBuilder.UseSqlServer("Server=localhost;User Id=sa;Password=123;Database=village;Trusted_Connection=True;Command Timeout=7200;encrypt=false");

	//    protected override void OnModelCreating(ModelBuilder modelBuilder)
	//    {
	//        modelBuilder.Entity<AccGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.AccGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AccGroup_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AccGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AccGroup_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AccGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AccGroup_Location");
	//        });

	//        modelBuilder.Entity<AccSubGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.AccGroup).WithMany(p => p.AccSubGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AccSubGroup_AccGroup");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AccSubGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AccSubGroup_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AccSubGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AccSubGroup_Location");
	//        });

	//        modelBuilder.Entity<Account>(entity =>
	//        {
	//            entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

	//            entity.HasOne(d => d.AccGroup).WithMany(p => p.Accounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AccGroup");

	//            entity.HasOne(d => d.AccSubGroup).WithMany(p => p.Accounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AccSubGroup");

	//            entity.HasOne(d => d.CashFlowCat).WithMany(p => p.Accounts).HasConstraintName("FK__Accounts__CashFl__49BB6BC4");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Accounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_Company");

	//            entity.HasOne(d => d.ControlAccount).WithMany(p => p.Accounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_ControlAccount");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Accounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Accounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_Location");

	//            entity.HasOne(d => d.SubsidiaryAccount).WithMany(p => p.Accounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_SubsidiaryAccount");
	//        });

	//        modelBuilder.Entity<AccountsAnalysisGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.AccountsAnalysisGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisGroup_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AccountsAnalysisGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisGroup_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AccountsAnalysisGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisGroup_Location");
	//        });

	//        modelBuilder.Entity<AccountsAnalysisHead>(entity =>
	//        {
	//            entity.HasOne(d => d.AnalysisGroup).WithMany(p => p.AccountsAnalysisHeads)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisHead_Accounts_AnalysisGroup");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AccountsAnalysisHeads)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisHead_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AccountsAnalysisHeads)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisHead_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AccountsAnalysisHeads)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisHead_Location");
	//        });

	//        modelBuilder.Entity<AccountsAnalysisHeadAssign>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.AccountsAnalysisHeadAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisHeadAssign_Accounts");

	//            entity.HasOne(d => d.AnalysisHead).WithMany(p => p.AccountsAnalysisHeadAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisHeadAssign_Accounts_AnalysisHead");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AccountsAnalysisHeadAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisHeadAssign_SecurityUser");
	//        });

	//        modelBuilder.Entity<AccountsAnalysisTransaction>(entity =>
	//        {
	//            entity.Property(e => e.AccountAnalysisTransationId).ValueGeneratedNever();

	//            entity.HasOne(d => d.AnalysisHead).WithMany(p => p.AccountsAnalysisTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisTransaction_Accounts_AnalysisHead");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AccountsAnalysisTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisTransaction_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AccountsAnalysisTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisTransaction_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AccountsAnalysisTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisTransaction_Location");

	//            entity.HasOne(d => d.VoucherDetail).WithMany(p => p.AccountsAnalysisTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_AnalysisTransaction_VoucherDetail");
	//        });

	//        modelBuilder.Entity<AccountsBudget>(entity =>
	//        {
	//            entity.HasKey(e => e.BudgetId).HasName("PK__Accounts__E38E7924FE644EE7");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AccountsBudgets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AccountsB__Compa__12A04104");
	//        });

	//        modelBuilder.Entity<AccountsBudgetDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.BudgetDetailId).HasName("PK__Accounts__84F8B69BB3D5B24B");

	//            entity.Property(e => e.BudgetAmount).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.AccountHead).WithMany(p => p.AccountsBudgetDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AccountsB__Accou__1670D1E8");

	//            entity.HasOne(d => d.Budget).WithMany(p => p.AccountsBudgetDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AccountsB__Budge__157CADAF");
	//        });

	//        modelBuilder.Entity<AccountsUserSecurity>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.AccountsUserSecurities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_UserSecurity_Accounts");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AccountsUserSecurities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_UserSecurity_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AccountsUserSecurityEnteredByNavigations).HasConstraintName("FK_Accounts_UserSecurity_SecurityUser1");

	//            entity.HasOne(d => d.SecurityUser).WithMany(p => p.AccountsUserSecuritySecurityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Accounts_UserSecurity_SecurityUser");
	//        });

	//        modelBuilder.Entity<Adjustment>(entity =>
	//        {
	//            entity.ToTable("Adjustment", tb => tb.HasTrigger("TR_AUTO_SETTLEMENT_When_Adjustment_Approved"));

	//            entity.HasOne(d => d.AdjustmentRequisitionDetail).WithMany(p => p.Adjustments).HasConstraintName("FK_Adjustment_AdjustmentRequisitionDetail");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.AdjustmentApprovedByNavigations).HasConstraintName("FK_Adjustment_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.Adjustments).HasConstraintName("FK_Adjustment_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.AdjustmentCancelledByNavigations).HasConstraintName("FK_Adjustment_SecurityUser");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.Adjustments).HasConstraintName("FK_Adjustment_CollectionId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Adjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Adjustment_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.Adjustments).HasConstraintName("FK_Adjustment_Employee");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AdjustmentEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Adjustment_SecurityUser2");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Adjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Adjustment_Location");

	//            entity.HasOne(d => d.Reference).WithMany(p => p.Adjustments).HasConstraintName("FK_Adjustment_AllCompany");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.Adjustments).HasConstraintName("FK_Adjustment_Supplier");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.Adjustments).HasConstraintName("FK_Adjustment_Voucher");
	//        });

	//        modelBuilder.Entity<AdjustmentNo>(entity =>
	//        {
	//            entity.Property(e => e.Year).IsFixedLength();

	//            entity.HasOne(d => d.Company).WithMany(p => p.AdjustmentNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AdjustmentNo_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AdjustmentNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AdjustmentNo_Location");
	//        });

	//        modelBuilder.Entity<AdjustmentRequisition>(entity =>
	//        {
	//            entity.Property(e => e.AdjustmentRequisitionId).ValueGeneratedNever();

	//            entity.HasOne(d => d.AdjustmentRequisitionFromNavigation).WithMany(p => p.AdjustmentRequisitionAdjustmentRequisitionFromNavigations).HasConstraintName("FK_AdjustmentRequisition_Company1");

	//            entity.HasOne(d => d.AdjustmentRequisitionToNavigation).WithMany(p => p.AdjustmentRequisitionAdjustmentRequisitionToNavigations).HasConstraintName("FK_AdjustmentRequisition_Company2");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.AdjustmentRequisitionApprovedByNavigations).HasConstraintName("FK_AdjustmentRequisition_SecurityUser");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.AdjustmentRequisitions).HasConstraintName("FK_AdjustmentRequisition_BiznessEventType");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.AdjustmentRequisitions).HasConstraintName("FK_AdjustmentRequisition_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.AdjustmentRequisitionCancelledByNavigations).HasConstraintName("FK_AdjustmentRequisition_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AdjustmentRequisitionCompanies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AdjustmentRequisition_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AdjustmentRequisitionEntryByNavigations).HasConstraintName("FK_AdjustmentRequisition_SecurityUser2");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AdjustmentRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AdjustmentRequisition_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.AdjustmentRequisitions).HasConstraintName("FK_AdjustmentRequisition_Project");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.AdjustmentRequisitions).HasConstraintName("FK_AdjustmentRequisition_Supplier");
	//        });

	//        modelBuilder.Entity<AdjustmentRequisitionDetail>(entity =>
	//        {
	//            entity.Property(e => e.AdjustmentRequisitionDetailId).ValueGeneratedNever();

	//            entity.HasOne(d => d.AdjustmentRequisition).WithMany(p => p.AdjustmentRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AdjustmentRequisitionDetail_AdjustmentRequisition");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.AdjustmentRequisitionDetails).HasConstraintName("FK_AdjustmentRequisitionDetail_BiznessEventType");
	//        });

	//        modelBuilder.Entity<AhArea>(entity =>
	//        {
	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AhAreas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_Area_SecurityUser");

	//            entity.HasOne(d => d.SubDistrict).WithMany(p => p.AhAreas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_Area_Ah_SubDistrict");
	//        });

	//        modelBuilder.Entity<AhDistrict>(entity =>
	//        {
	//            entity.HasOne(d => d.AhDivision).WithMany(p => p.AhDistricts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_District_Ah_Division");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AhDistricts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_District_SecurityUser");
	//        });

	//        modelBuilder.Entity<AhDivision>(entity =>
	//        {
	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AhDivisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_Division_SecurityUser");
	//        });

	//        modelBuilder.Entity<AhLandMark>(entity =>
	//        {
	//            entity.HasOne(d => d.AhArea).WithMany(p => p.AhLandMarks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_LandMark_Ah_Area");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AhLandMarks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_LandMark_SecurityUser");
	//        });

	//        modelBuilder.Entity<AhSubDistrict>(entity =>
	//        {
	//            entity.HasOne(d => d.AhDistrict).WithMany(p => p.AhSubDistricts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_SubDistrict_Ah_District");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AhSubDistricts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Ah_SubDistrict_SecurityUser");
	//        });

	//        modelBuilder.Entity<Alert>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Alerts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Alert_Company");

	//            entity.HasOne(d => d.User).WithMany(p => p.Alerts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Alert_SecurityUser");
	//        });

	//        modelBuilder.Entity<AllAttachment>(entity =>
	//        {
	//            entity.HasOne(d => d.AttachedByNavigation).WithMany(p => p.AllAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AllAttachment_SecurityUser");
	//        });

	//        modelBuilder.Entity<AllCompany>(entity =>
	//        {
	//            entity.HasKey(e => e.AllCompanyId).HasName("PK_Importer");

	//            entity.Property(e => e.Type).HasComment("Importer=IMP,CNF=CNF,Freight=FRT,PSI=PSI,Agent=AGT,Insurance=INS,Carrier=CRR");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AllCompanyCompanies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AllCompany_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.AllCompanies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AllCompany_Country");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.AllCompanies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AllCompany_SecurityUser");

	//            entity.HasOne(d => d.SisterConcernNavigation).WithMany(p => p.AllCompanySisterConcernNavigations).HasConstraintName("FK_AllCompany_Company1");
	//        });

	//        modelBuilder.Entity<Amc>(entity =>
	//        {
	//            entity.HasKey(e => e.Amcid).HasName("PK__AMC__B51F6ECFB5429916");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.AmcApprovedByNavigations).HasConstraintName("FK__AMC__ApprovedBy__4D36F6ED");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.AmcCancelledByNavigations).HasConstraintName("FK__AMC__CancelledBy__4C42D2B4");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AmcEntryByNavigations).HasConstraintName("FK__AMC__EntryBy__4B4EAE7B");

	//            entity.HasOne(d => d.FixedAsset).WithMany(p => p.Amcs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AMC__FixedAssetI__4E2B1B26");

	//            entity.HasOne(d => d.Vendor).WithMany(p => p.Amcs).HasConstraintName("FK__AMC__VendorId__4A5A8A42");
	//        });

	//        modelBuilder.Entity<AppFixedValue>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AppFixedValues)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AppFixedValue_SecurityUser");
	//        });

	//        modelBuilder.Entity<Area>(entity =>
	//        {
	//            entity.HasKey(e => e.AreaId).HasName("PK_Upazilla");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Areas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Area_Company");

	//            entity.HasOne(d => d.District).WithMany(p => p.Areas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Area_District");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Areas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Area_SecurityUser");

	//            entity.HasOne(d => d.InchargeNavigation).WithMany(p => p.Areas).HasConstraintName("FK_Area_Employee");
	//        });

	//        modelBuilder.Entity<AspstateTempApplication>(entity =>
	//        {
	//            entity.HasKey(e => e.AppId).HasName("PK__ASPState__8E2CF7F93C54ED00");

	//            entity.Property(e => e.AppId).ValueGeneratedNever();
	//            entity.Property(e => e.AppName).IsFixedLength();
	//        });

	//        modelBuilder.Entity<AspstateTempSession>(entity =>
	//        {
	//            entity.HasKey(e => e.SessionId).HasName("PK__ASPState__C9F492901352D76D");

	//            entity.Property(e => e.Created).HasDefaultValueSql("(getutcdate())");
	//        });

	//        modelBuilder.Entity<AssetDepreciation>(entity =>
	//        {
	//            entity.HasKey(e => e.AssetDepreciationId).HasName("PK__AssetDep__B5910C4D0C6A55A4");

	//            entity.Property(e => e.BookValue).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.DepreciatedAmount).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.EntryDate).HasDefaultValueSql("(getdate())");
	//            entity.Property(e => e.Rate).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.Asset).WithMany(p => p.AssetDepreciations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AssetDepr__Asset__3C967AD0");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AssetDepreciations).HasConstraintName("FK__AssetDepr__Compa__7F8D6C90");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AssetDepreciations).HasConstraintName("FK__AssetDepr__Entry__7DA5241E");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.AssetDepreciations).HasConstraintName("FK__AssetDepr__Vouch__7CB0FFE5");
	//        });

	//        modelBuilder.Entity<AssetDisposal>(entity =>
	//        {
	//            entity.HasKey(e => e.AssetDisposalId).HasName("PK__AssetDis__CD1CF34E73AF5582");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.AssetDisposalApprovedByNavigations).HasConstraintName("FK_AssetDisposal_ApprovedBy");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.AssetDisposalCancelledByNavigations).HasConstraintName("FK_AssetDisposal_CancelledBy");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AssetDisposals).HasConstraintName("FK_AssetDisposal_CompanyId");

	//            entity.HasOne(d => d.FixedAsset).WithMany(p => p.AssetDisposals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AssetDisposal_FixedAssetId");

	//            entity.HasOne(d => d.Location).WithMany(p => p.AssetDisposals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_AssetDisposal_LocationId");

	//            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.AssetDisposalRequestedByNavigations).HasConstraintName("FK_AssetDisposal_RequestedBy");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.AssetDisposals).HasConstraintName("FK_AssetDisposal_VoucherId");
	//        });

	//        modelBuilder.Entity<AssetGroup>(entity =>
	//        {
	//            entity.HasKey(e => e.AssetGroupId).HasName("PK__AssetGro__AA79209D0DA919C5");

	//            entity.HasOne(d => d.Company).WithMany(p => p.AssetGroups).HasConstraintName("FK__AssetGrou__Compa__28F99677");
	//        });

	//        modelBuilder.Entity<AssetStatusChange>(entity =>
	//        {
	//            entity.HasKey(e => e.AssetStatusChangeId).HasName("PK__AssetSta__B6993F0E9F95F316");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.AssetStatusChangeApprovedByNavigations).HasConstraintName("FK__AssetStat__Appro__3B1846B2");

	//            entity.HasOne(d => d.AssetEvent).WithMany(p => p.AssetStatusChangeAssetEvents).HasConstraintName("FK__AssetStat__Asset__36539195");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.AssetStatusChangeCancelledByNavigations).HasConstraintName("FK__AssetStat__Cance__3C0C6AEB");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.AssetStatusChangeEntryByNavigations).HasConstraintName("FK__AssetStat__Entry__392FFE40");

	//            entity.HasOne(d => d.FixedAsset).WithMany(p => p.AssetStatusChanges).HasConstraintName("FK__AssetStat__Fixed__3747B5CE");

	//            entity.HasOne(d => d.PreviousDepartmentNavigation).WithMany(p => p.AssetStatusChangePreviousDepartmentNavigations).HasConstraintName("FK__AssetStat__Previ__41C54441");

	//            entity.HasOne(d => d.PreviousLocationNavigation).WithMany(p => p.AssetStatusChangePreviousLocationNavigations).HasConstraintName("FK__AssetStat__Previ__40D12008");

	//            entity.HasOne(d => d.PreviousStatusNavigation).WithMany(p => p.AssetStatusChangePreviousStatusNavigations).HasConstraintName("FK__AssetStat__Previ__3D008F24");

	//            entity.HasOne(d => d.PreviousUserNavigation).WithMany(p => p.AssetStatusChangePreviousUserNavigations).HasConstraintName("FK__AssetStat__Previ__3EE8D796");

	//            entity.HasOne(d => d.Project).WithMany(p => p.AssetStatusChanges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AssetStat__Proje__383BDA07");

	//            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.AssetStatusChangeRequestedByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AssetStat__Reque__3A242279");

	//            entity.HasOne(d => d.RequiredDepartmentNavigation).WithMany(p => p.AssetStatusChangeRequiredDepartmentNavigations).HasConstraintName("FK__AssetStat__Requi__11E126F5");

	//            entity.HasOne(d => d.RequiredLocationNavigation).WithMany(p => p.AssetStatusChangeRequiredLocationNavigations).HasConstraintName("FK__AssetStat__Requi__12D54B2E");

	//            entity.HasOne(d => d.RequiredStatusNavigation).WithMany(p => p.AssetStatusChangeRequiredStatusNavigations).HasConstraintName("FK__AssetStat__Requi__3DF4B35D");

	//            entity.HasOne(d => d.RequiredUserNavigation).WithMany(p => p.AssetStatusChangeRequiredUserNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__AssetStat__Requi__3FDCFBCF");
	//        });

	//        modelBuilder.Entity<AttachmentFile>(entity =>
	//        {
	//            entity.HasKey(e => e.AttachmentFilesId).HasName("PK__Attachme__C31C3D88BA67C94C");
	//        });

	//        modelBuilder.Entity<BadStock>(entity =>
	//        {
	//            entity.Property(e => e.BadStockId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.BadStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStock_BiznessEventType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BadStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStock_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BadStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStock_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BadStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStock_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.BadStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStock_Product");

	//            entity.HasOne(d => d.Project).WithMany(p => p.BadStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStock_Project");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.BadStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStock_UnitType");
	//        });

	//        modelBuilder.Entity<BadStockDetail>(entity =>
	//        {
	//            entity.Property(e => e.BadStockDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.BadStock).WithMany(p => p.BadStockDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BadStockDetail_BadStock");
	//        });

	//        modelBuilder.Entity<BadstockAdjustment>(entity =>
	//        {
	//            entity.Property(e => e.BadstockAdjustmentId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.BadstockAdjustmentApprovedByNavigations).HasConstraintName("FK_BADStockAdjustment_SecurityUser");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.BadstockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustment_BiznessEventType");

	//            entity.HasOne(d => d.CancelByNavigation).WithMany(p => p.BadstockAdjustmentCancelByNavigations).HasConstraintName("FK_BADStockAdjustment_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BadstockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustment_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BadstockAdjustmentEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustment_SecurityUser2");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BadstockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustment_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.BadstockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustment_Project");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.BadstockAdjustments).HasConstraintName("FK_BADStockAdjustment_Voucher");
	//        });

	//        modelBuilder.Entity<BadstockAdjustmentDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.BadstockAdjustmentDetailId).HasName("PK_StockAdjustmentBADDetail");

	//            entity.Property(e => e.BadstockAdjustmentDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.BadstockAdjustment).WithMany(p => p.BadstockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustmentDetail_BADStockAdjustment");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BadstockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustmentDetail_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.BadstockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustmentDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.BadstockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustmentDetail_UnitType");
	//        });

	//        modelBuilder.Entity<BadstockAdjustmentDetailSerial>(entity =>
	//        {
	//            entity.HasKey(e => e.BadstockAdjustmentDetailSerialId).HasName("PK_StockAdjustmentBADDetailSerial");

	//            entity.Property(e => e.BadstockAdjustmentDetailSerialId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.BadstockAdjustmentDetail).WithMany(p => p.BadstockAdjustmentDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BADStockAdjustmentDetailSerial_BADStockAdjustmentDetail");
	//        });

	//        modelBuilder.Entity<Bank>(entity =>
	//        {
	//            entity.Property(e => e.Address2).IsFixedLength();

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.BankAccounts).HasConstraintName("FK_Bank_Accounts3");

	//            entity.HasOne(d => d.AsBank).WithMany(p => p.InverseAsBank).HasConstraintName("FK_Bank_Bank1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Banks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Bank_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.Banks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Bank_Country");

	//            entity.HasOne(d => d.DutyAccountNavigation).WithMany(p => p.BankDutyAccountNavigations).HasConstraintName("FK_Bank_Accounts2");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Banks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Bank_SecurityUser");

	//            entity.HasOne(d => d.LcaccountNavigation).WithMany(p => p.BankLcaccountNavigations).HasConstraintName("FK_Bank_Accounts");

	//            entity.HasOne(d => d.LtraccountNavigation).WithMany(p => p.BankLtraccountNavigations).HasConstraintName("FK_Bank_Accounts1");

	//            entity.HasOne(d => d.PrincipalBank).WithMany(p => p.InversePrincipalBank).HasConstraintName("FK_Bank_Bank");
	//        });

	//        modelBuilder.Entity<BankAccountType>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.BankAccountTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BankAccountType_Company");
	//        });

	//        modelBuilder.Entity<BankExpense>(entity =>
	//        {
	//            entity.HasOne(d => d.Bank).WithMany(p => p.BankExpenses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BankExpense_Bank");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BankExpenses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BankExpense_Company");
	//        });

	//        modelBuilder.Entity<Bearer>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Bearers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Bearer_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.Bearers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Bearer_Country");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Bearers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Bearer_SecurityUser");
	//        });

	//        modelBuilder.Entity<BiznessEventAction>(entity =>
	//        {
	//            entity.Property(e => e.BiznessEventActionId).ValueGeneratedNever();
	//        });

	//        modelBuilder.Entity<BiznessEventActionRole>(entity =>
	//        {
	//            entity.HasKey(e => e.BiznessEventActionRoleId).HasName("PK_BiznessEventActionRole");

	//            entity.Property(e => e.BiznessEventActionRoleId).ValueGeneratedNever();

	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.BiznessEventActionRoles).HasConstraintName("FK_BiznessEvent_ActionRole_BiznessEvent");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BiznessEventActionRoles)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEvent_ActionRole_Company");

	//            entity.HasOne(d => d.Department).WithMany(p => p.BiznessEventActionRoles).HasConstraintName("FK_BiznessEvent_ActionRole_Department");

	//            entity.HasOne(d => d.Level).WithMany(p => p.BiznessEventActionRoles).HasConstraintName("FK_BiznessEvent_ActionRole_Level");
	//        });

	//        modelBuilder.Entity<BiznessEventActionUser>(entity =>
	//        {
	//            entity.HasKey(e => e.BiznessEventActionUserId).HasName("PK_BiznessEventActionUser");

	//            entity.Property(e => e.BiznessEventActionUserId).ValueGeneratedNever();

	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.BiznessEventActionUsers).HasConstraintName("FK_BiznessEvent_ActionUser_BiznessEvent");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BiznessEventActionUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEvent_ActionUser_Company");

	//            entity.HasOne(d => d.User).WithMany(p => p.BiznessEventActionUsers).HasConstraintName("FK_BiznessEvent_ActionUser_SecurityUser");
	//        });

	//        modelBuilder.Entity<BiznessEventDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.BiznessEventDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventDetail_BiznessEvent");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BiznessEventDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventDetail_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.BiznessEventDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventDetail_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BiznessEventDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventDetail_Location");

	//            entity.HasOne(d => d.VoucherMatching).WithMany(p => p.BiznessEventDetails).HasConstraintName("FK_BiznessEventDetail_VoucherMatching");
	//        });

	//        modelBuilder.Entity<BiznessEventDetailSubEvent>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.BiznessEventDetailSubEvents).HasConstraintName("FK_BiznessEventDetailSubEvent_BiznessEvent");

	//            entity.HasOne(d => d.VoucherMatching).WithMany(p => p.BiznessEventDetailSubEvents).HasConstraintName("FK_BiznessEventDetailSubEvent_VoucherMatching");
	//        });

	//        modelBuilder.Entity<BiznessEventType>(entity =>
	//        {
	//            entity.HasKey(e => e.BiznessEventTypeId).HasName("PK_StockType");
	//        });

	//        modelBuilder.Entity<BiznessEventTypeDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.BiznessEventTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeDetail_BiznessEvent");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.BiznessEventTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeDetail_BiznessEventType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BiznessEventTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeDetail_Company");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.BiznessEventTypeDetails).HasConstraintName("FK_BiznessEventTypeDetail_DiscountType");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.BiznessEventTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeDetail_SecurityUser");

	//            entity.HasOne(d => d.Godown).WithMany(p => p.BiznessEventTypeDetailGodowns).HasConstraintName("FK_BiznessEventTypeDetail_Location");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BiznessEventTypeDetailLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeDetail_Location1");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.BiznessEventTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeDetail_PaymentMode");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.BiznessEventTypeDetails).HasConstraintName("FK_BiznessEventTypeDetail_PriceType");

	//            entity.HasOne(d => d.VoucherMatching).WithMany(p => p.BiznessEventTypeDetails).HasConstraintName("FK_BiznessEventTypeDetail_VoucherMatching");
	//        });

	//        modelBuilder.Entity<BookingSold>(entity =>
	//        {
	//            entity.HasOne(d => d.BuyerBooking).WithMany(p => p.BookingSolds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BookingSold_BuyerBooking");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BookingSolds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BookingSold_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BookingSolds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BookingSold_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.BookingSolds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BookingSold_Product");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.BookingSolds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BookingSold_SalesOrder");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.BookingSolds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BookingSold_BookingSold");
	//        });

	//        modelBuilder.Entity<Brand>(entity =>
	//        {
	//            entity.HasKey(e => e.BrandId).HasName("PK_Brand_1");

	//            entity.HasOne(d => d.BrandManager).WithMany(p => p.Brands).HasConstraintName("FK_Brand_Employee");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Brands)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Brand_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Brands)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Brand_SecurityUser");
	//        });

	//        modelBuilder.Entity<Brfeature>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Brfeatures).HasConstraintName("FK_BRFeature_Company");
	//        });

	//        modelBuilder.Entity<BusinessType>(entity =>
	//        {
	//            entity.HasKey(e => e.BusinessTypeId).HasName("PK__Business__1D43DEC01ECDA03B");
	//        });

	//        modelBuilder.Entity<Buyer>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerId).HasName("PK_Buyer_1");

	//            entity.HasOne(d => d.AhLandMark).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_Ah_LandMark");

	//            entity.HasOne(d => d.Area).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_Upazilla");

	//            entity.HasOne(d => d.AsCompany).WithMany(p => p.BuyerAsCompanies).HasConstraintName("FK_Buyer_Company1");

	//            entity.HasOne(d => d.BuyerSubGroup).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_BuyerSubGroupId");

	//            entity.HasOne(d => d.BuyerType).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_BuyerTypeId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerCompanies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.BuyerEmployees)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_SecurityUser");

	//            entity.HasOne(d => d.Follower).WithMany(p => p.BuyerFollowers).HasConstraintName("FK_Buyer_SecurityUser1");

	//            entity.HasOne(d => d.Group).WithMany(p => p.Buyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_BuyerGroup1");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Buyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Location");

	//            entity.HasOne(d => d.Profession).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_Profession");

	//            entity.HasOne(d => d.SalesTeam).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_SalesTeam");

	//            entity.HasOne(d => d.Source).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_CRM_Source");

	//            entity.HasOne(d => d.Status).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_CRM_BuyerStatus");

	//            entity.HasOne(d => d.Supervisor).WithMany(p => p.BuyerSupervisors).HasConstraintName("FK_Buyer_SupervisorId");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.Buyers).HasConstraintName("FK_Buyer_Supplier");
	//        });

	//        modelBuilder.Entity<BuyerAdditional>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerAdditionalId).HasName("PK__Buyer_Ad__C602FDADE0580E26");

	//            entity.HasOne(d => d.BuyerDepartment).WithMany(p => p.BuyerAdditionals).HasConstraintName("FK_Buyer_Additional_BuyerDepartmentId");

	//            entity.HasOne(d => d.BuyerDesignation).WithMany(p => p.BuyerAdditionals).HasConstraintName("FK_Buyer_Additional_BuyerDesignationId");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerAdditionals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Additional_BuyerId");

	//            entity.HasOne(d => d.BuyerSection).WithMany(p => p.BuyerAdditionals).HasConstraintName("FK_Buyer_Additional_BuyerSectionId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerAdditionals).HasConstraintName("FK_Buyer_Additional_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerAdditionals).HasConstraintName("FK_Buyer_Additional_EntryBy");
	//        });

	//        modelBuilder.Entity<BuyerAgreementCredit>(entity =>
	//        {
	//            entity.HasOne(d => d.Bank).WithMany(p => p.BuyerAgreementCredits).HasConstraintName("FK_Buyer_AgreementCredit_Bank");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerAgreementCredits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_AgreementCredit_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerAgreementCredits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_AgreementCredit_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerAttachment>(entity =>
	//        {
	//            entity.Property(e => e.AttachementDetail).HasComment("Detail of Attachement type; for example Logo Image, Banner Image");
	//            entity.Property(e => e.AttachmentType).HasComment("Image,Doc,Link");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Attachment_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Attachment_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerBooking>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerBookingId).HasName("PK_BuyerBooking_1");

	//            entity.HasOne(d => d.ApproveByNavigation).WithMany(p => p.BuyerBookingApproveByNavigations).HasConstraintName("FK_BuyerBooking_SecurityUser1");

	//            entity.HasOne(d => d.BookedbyNavigation).WithMany(p => p.BuyerBookingBookedbyNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerBooking_SecurityUser");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerBookings).HasConstraintName("FK_BuyerBooking_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerBookings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerBooking_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BuyerBookings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerBooking_Location");

	//            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.BuyerBookings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerBooking_Employee");
	//        });

	//        modelBuilder.Entity<BuyerBookingDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerBookingDetailId).HasName("PK_BuyerBookingDetail_1");

	//            entity.HasOne(d => d.BuyerBooking).WithMany(p => p.BuyerBookingDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerBookingDetail_BuyerBooking");

	//            entity.HasOne(d => d.Product).WithMany(p => p.BuyerBookingDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerBookingDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.BuyerBookingDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerBookingDetail_UnitType");
	//        });

	//        modelBuilder.Entity<BuyerBusiness>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerBusinesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Business_Buyer");

	//            entity.HasOne(d => d.Country).WithMany(p => p.BuyerBusinesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Business_Country");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerBusinesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Business_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerCredential>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithOne(p => p.BuyerCredential).HasConstraintName("FK_Buyer_Credentials_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerCredentials).HasConstraintName("FK_Buyer_Credentials_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerCreditCard>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerCreditCards)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_CreditCard_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerCreditCards)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_CreditCard_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerCreditManagementPg>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerCreditManagementPgid).HasName("PK_Buyer_CreditManagement");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerCreditManagementPgs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_CreditManagementPG_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerCreditManagementPgs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_CreditManagementPG_Company");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.BuyerCreditManagementPgs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_CreditManagementPG_ProductGroup");
	//        });

	//        modelBuilder.Entity<BuyerDepartment>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerDepartmentId).HasName("PK__BuyerDep__9B0126F2E46ED99A");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerDepartments).HasConstraintName("FK_BuyerDepartment_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerDepartments).HasConstraintName("FK_BuyerDepartment_EntryBy");
	//        });

	//        modelBuilder.Entity<BuyerDesignation>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerDesignationId).HasName("PK__BuyerDes__644D509801FD4A82");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerDesignations).HasConstraintName("FK_BuyerDesignation_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerDesignations).HasConstraintName("FK_BuyerDesignation_EntryBy");
	//        });

	//        modelBuilder.Entity<BuyerFinancial>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerFinancialId).HasName("PK_Buyer__Financial");

	//            entity.ToTable("Buyer_Financial", tb => tb.HasTrigger("TR_AUTO_SETTLEMENT_When_OpeningBalance"));

	//            entity.HasOne(d => d.AccountTypeNavigation).WithMany(p => p.BuyerFinancials).HasConstraintName("FK_Buyer_Financial_BankAccountType");

	//            entity.HasOne(d => d.Buyer).WithOne(p => p.BuyerFinancial)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Financial_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerFinancials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Financial_SecurityUser");

	//            entity.HasOne(d => d.RegularBank).WithMany(p => p.BuyerFinancials).HasConstraintName("FK_Buyer_Financial_Bank");
	//        });

	//        modelBuilder.Entity<BuyerFinancialDetail>(entity =>
	//        {
	//            entity.Property(e => e.BuyerFinancialDetailId).ValueGeneratedNever();
	//        });

	//        modelBuilder.Entity<BuyerGrading>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerGradings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerGrading_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerGradings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerGrading_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerGroup>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerGroupId).HasName("PK_BuyerGroup_1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerGroup_Company");
	//        });

	//        modelBuilder.Entity<BuyerIntroducerNote>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerIntroducerNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_IntroducerNote_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerIntroducerNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_IntroducerNote_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerLedgerGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerLedgerGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerLedgerGroup_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerLedgerGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerLedgerGroup_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerLedgerGroupAssign>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerLedgerGroupAssignId).HasName("PK_BuyerledgerGroupAssign");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerLedgerGroupAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerLedgerGroupAssign_Buyer");

	//            entity.HasOne(d => d.BuyerLedgerGroup).WithMany(p => p.BuyerLedgerGroupAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerLedgerGroupAssign_BuyerLedgerGroup");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerLedgerGroupAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerLedgerGroupAssign_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerLedgerGroupAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerLedgerGroupAssign_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerMedicalRequest>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerMedicalRequestId).HasName("PK__BuyerMed__EC1A7A743DE2BECA");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerMedicalRequests)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerMedicalRequest_BuyerId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerMedicalRequests)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerMedicalRequest_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerMedicalRequestEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerMedicalRequest_EntryBy");

	//            entity.HasOne(d => d.FirstApprovedByNavigation).WithMany(p => p.BuyerMedicalRequestFirstApprovedByNavigations).HasConstraintName("FK_BuyerMedicalRequest_FirstApprovedBy");

	//            entity.HasOne(d => d.SecondApprovedByNavigation).WithMany(p => p.BuyerMedicalRequestSecondApprovedByNavigations).HasConstraintName("FK_BuyerMedicalRequest_SecondApprovedBy");

	//            entity.HasOne(d => d.ThirdApprovedByNavigation).WithMany(p => p.BuyerMedicalRequestThirdApprovedByNavigations).HasConstraintName("FK_BuyerMedicalRequest_ThirdApprovedBy");
	//        });

	//        modelBuilder.Entity<BuyerMonthlyBalance>(entity =>
	//        {
	//            entity.Property(e => e.BuyerMonthlyBalanceId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerMonthlyBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerMonthlyBalance_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerMonthlyBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerMonthlyBalance_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerMonthlyBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerMonthlyBalance_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerOverDueInterestLog>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerOverDueInterestLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerOverDueInterestLog_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerOverDueInterestLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerOverDueInterestLog_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerOverDueInterestLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerOverDueInterestLog_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerOverDueInterestLogDetail>(entity =>
	//        {
	//            entity.Property(e => e.BuyerOverDueIntLogDetailId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerOverDueInterestLogDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerOverDueInterestLogDetail_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerOverDueInterestLogDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerOverDueInterestLogDetail_Company");
	//        });

	//        modelBuilder.Entity<BuyerPersonal>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerPersonals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Personal_Buyer");

	//            entity.HasOne(d => d.Country).WithMany(p => p.BuyerPersonals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Personal_Country");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerPersonals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Buyer_Personal_SecurityUser");
	//        });

	//        modelBuilder.Entity<BuyerSection>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerSectionId).HasName("PK__BuyerSec__5F6AAAD1EA875EA5");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerSections).HasConstraintName("FK_BuyerSection_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerSections).HasConstraintName("FK_BuyerSection_EntryBy");
	//        });

	//        modelBuilder.Entity<BuyerSubGroup>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerSubGroupId).HasName("PK__BuyerSub__7B626A3BF3651ADF");

	//            entity.HasOne(d => d.BuyerGroup).WithMany(p => p.BuyerSubGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerSubGroup_BuyerGroupId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerSubGroups).HasConstraintName("FK_BuyerSubGroup_CompanyId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.BuyerSubGroups).HasConstraintName("FK_BuyerSubGroup_EnteredBy");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BuyerSubGroups).HasConstraintName("FK_BuyerSubGroup_LocationId");
	//        });

	//        modelBuilder.Entity<BuyerType>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerTypeId).HasName("PK__BuyerTyp__2D14324779194A1A");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerTypes).HasConstraintName("FK_BuyerType_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.BuyerTypes).HasConstraintName("FK_BuyerType_EntryBy");
	//        });

	//        modelBuilder.Entity<BuyerUnverified>(entity =>
	//        {
	//            entity.HasKey(e => e.BuyerUnverifiedId).HasName("PK__Buyer_Un__E750EB2DDC83C3E5");

	//            entity.Property(e => e.DateOfEntry).HasDefaultValueSql("(getdate())");

	//            entity.HasOne(d => d.Company).WithMany(p => p.BuyerUnverifieds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Buyer_Unv__Compa__7470BF9F");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.BuyerUnverifieds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Buyer_Unv__Enter__774D2C4A");

	//            entity.HasOne(d => d.Location).WithMany(p => p.BuyerUnverifieds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Buyer_Unv__Locat__7564E3D8");

	//            entity.HasOne(d => d.Team).WithMany(p => p.BuyerUnverifieds).HasConstraintName("FK_Team_TeamId");
	//        });

	//        modelBuilder.Entity<Campaign>(entity =>
	//        {
	//            entity.HasKey(e => e.CampaignId).HasName("PK__Campaign__3F5E8A998D716122");

	//            entity.HasOne(d => d.CampaignType).WithMany(p => p.Campaigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Campaign__Campai__259319E7");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Campaigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Campaign__Compan__26873E20");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Campaigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Campaign__Locati__277B6259");
	//        });

	//        modelBuilder.Entity<CampaignDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.CampaignDetailId).HasName("PK__Campaign__0867685957565950");

	//            entity.HasOne(d => d.Campaign).WithMany(p => p.CampaignDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignD__Campa__2D343BAF");

	//            entity.HasOne(d => d.Department).WithMany(p => p.CampaignDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignD__Depar__2E285FE8");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.CampaignDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignD__Emplo__2F1C8421");
	//        });

	//        modelBuilder.Entity<CampaignMedium>(entity =>
	//        {
	//            entity.HasKey(e => e.CampaignMediumId).HasName("PK__Campaign__3DD1BC2C7DFE305D");

	//            entity.HasOne(d => d.Campaign).WithMany(p => p.CampaignMedia)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignM__Campa__2A57CF04");
	//        });

	//        modelBuilder.Entity<CampaignProduct>(entity =>
	//        {
	//            entity.HasKey(e => e.CampaignProductId).HasName("PK__Campaign__EC4771C44CD6C3CE");

	//            entity.HasOne(d => d.Campaign).WithMany(p => p.CampaignProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignP__Campa__31F8F0CC");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CampaignProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignP__Produ__32ED1505");
	//        });

	//        modelBuilder.Entity<CampaignType>(entity =>
	//        {
	//            entity.HasKey(e => e.CampaignTypeId).HasName("PK__Campaign__68FE27B0CCD37FAE");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CampaignTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignT__Compa__1DF1F81F");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CampaignTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignT__Locat__1EE61C58");
	//        });

	//        modelBuilder.Entity<CampaignTypeDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.CampaignTypeDetailId).HasName("PK__Campaign__B71AD9E146934ECB");

	//            entity.HasOne(d => d.BuyerGroup).WithMany(p => p.CampaignTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignT__Buyer__22B6AD3C");

	//            entity.HasOne(d => d.CampaignType).WithMany(p => p.CampaignTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CampaignT__Campa__21C28903");
	//        });

	//        modelBuilder.Entity<Capacity>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Capacities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Capacity_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Capacities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Capacity_SecurityUser");
	//        });

	//        modelBuilder.Entity<Caption>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Captions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Caption_Company");

	//            entity.HasOne(d => d.Control).WithMany(p => p.Captions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Caption_Control");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Captions).HasConstraintName("FK_Caption_SecurityUser");

	//            entity.HasOne(d => d.Language).WithMany(p => p.Captions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Caption_Language");
	//        });

	//        modelBuilder.Entity<CashAndBankIdentification>(entity =>
	//        {
	//            entity.Property(e => e.IdentificationType).HasComment("Cash/Bank");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CashAndBankIdentifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CashAndBankIdentification_Company");

	//            entity.HasOne(d => d.ControlAccount).WithMany(p => p.CashAndBankIdentifications).HasConstraintName("FK_CashAndBankIdentification_ControlAccount");

	//            entity.HasOne(d => d.SubsidiaryAccount).WithMany(p => p.CashAndBankIdentifications).HasConstraintName("FK_CashAndBankIdentification_SubsidiaryAccount");
	//        });

	//        modelBuilder.Entity<CashFlowCategorySetup>(entity =>
	//        {
	//            entity.HasKey(e => e.CashFlowCatId).HasName("PK__CashFlow__184EB088429D4EBB");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CashFlowCategorySetups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CashFlowC__Compa__47D32352");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CashFlowCategorySetups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CashFlowC__Entry__46DEFF19");
	//        });

	//        modelBuilder.Entity<Category>(entity =>
	//        {
	//            entity.HasOne(d => d.CategoryManager).WithMany(p => p.Categories).HasConstraintName("FK_Category_Employee");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Categories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Category_Company");

	//            entity.HasOne(d => d.Group).WithMany(p => p.Categories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Category_Category");
	//        });

	//        modelBuilder.Entity<ChallanOrder>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ChallanOrderApprovedByNavigations).HasConstraintName("FK_ChallanOrder_SecurityUser1");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.ChallanOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrder_BiznessEventType");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ChallanOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrder_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ChallanOrderCancelledByNavigations).HasConstraintName("FK_ChallanOrder_SecurityUser2");

	//            entity.HasOne(d => d.ChallanOrderByNavigation).WithMany(p => p.ChallanOrderChallanOrderByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrder_SecurityUser");

	//            entity.HasOne(d => d.ChallanRequestedByNavigation).WithMany(p => p.ChallanOrderChallanRequestedByNavigations).HasConstraintName("FK_ChallanOrder_Employee");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ChallanOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrder_Company");

	//            entity.HasOne(d => d.DeliveryPersonNavigation).WithMany(p => p.ChallanOrderDeliveryPersonNavigations).HasConstraintName("FK_ChallanOrder_Employee1");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.ChallanOrderEmployees).HasConstraintName("FK__ChallanOr__Emplo__7A5EA31F");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ChallanOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrder_Location");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.ChallanOrders).HasConstraintName("FK_ChallanOrder_PaymentModeId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.ChallanOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrder_Project");

	//            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.ChallanOrderReceivedByNavigations).HasConstraintName("FK__ChallanOr__Recei__26081B33");

	//            entity.HasOne(d => d.SalesPerson).WithMany(p => p.ChallanOrderSalesPeople).HasConstraintName("FK_ChallanOrder_SalesPersonId");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.ChallanOrders).HasConstraintName("FK_ChallanOrder_Voucher");
	//        });

	//        modelBuilder.Entity<ChallanOrderDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanOrder).WithMany(p => p.ChallanOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrderDetail_ChallanOrder");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ChallanOrderDetails).HasConstraintName("FK__ChallanOr__Locat__1A766CF6");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ChallanOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrderDetail_Product");

	//            entity.HasOne(d => d.SalesDeliveryPlan).WithMany(p => p.ChallanOrderDetails).HasConstraintName("FK_ChallanOrderDetail_SalesDeliveryPlanId");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.ChallanOrderDetails).HasConstraintName("FK_ChallanOrderDetail_SalesOrderDetail");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ChallanOrderDetails).HasConstraintName("FK_ChallanOrderDetail_UnitType");
	//        });

	//        modelBuilder.Entity<ChallanOrderDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanOrderDetail).WithMany(p => p.ChallanOrderDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrderDetailSerial_ChallanOrderDetail");

	//            entity.HasOne(d => d.ChallanOrder).WithMany(p => p.ChallanOrderDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanOrderDetailSerial_ChallanOrder");
	//        });

	//        modelBuilder.Entity<ChallanReturn>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ChallanReturnApprovedByNavigations).HasConstraintName("FK_ChallanReturn_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ChallanReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturn_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ChallanReturnCancelledByNavigations).HasConstraintName("FK_ChallanReturn_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ChallanReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturn_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ChallanReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturn_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.ChallanReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturn_Project");

	//            entity.HasOne(d => d.ReceiveByNavigation).WithMany(p => p.ChallanReturnReceiveByNavigations).HasConstraintName("FK_ChallanReturn_ReceiveBy");

	//            entity.HasOne(d => d.ReturnByNavigation).WithMany(p => p.ChallanReturnReturnByNavigations).HasConstraintName("FK_ChallanReturn_ReturnBy");

	//            entity.HasOne(d => d.User).WithMany(p => p.ChallanReturnUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturn_SecurityUser");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.ChallanReturns).HasConstraintName("FK_ChallanReturn_Voucher");
	//        });

	//        modelBuilder.Entity<ChallanReturnDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanReturn).WithMany(p => p.ChallanReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturnDetail_ChallanReturn");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ChallanReturnDetails).HasConstraintName("FK__ChallanRe__Locat__3BA25697");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ChallanReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturnDetail_Product");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.ChallanReturnDetails).HasConstraintName("FK_ChallanReturnDetail_SalesOrderDetail");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ChallanReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturnDetail_UnitType");
	//        });

	//        modelBuilder.Entity<ChallanReturnDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanReturnDetail).WithMany(p => p.ChallanReturnDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturnDetailSerial_ChallanReturnDetail");

	//            entity.HasOne(d => d.ChallanReturn).WithMany(p => p.ChallanReturnDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanReturnDetailSerial_ChallanReturn");
	//        });

	//        modelBuilder.Entity<ChallanStock>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanOrderDetail).WithMany(p => p.ChallanStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanStock_ChallanOrderDetail");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ChallanStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanStock_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ChallanStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanStock_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ChallanStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanStock_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ChallanStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanStock_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ChallanStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanStock_UnitType");
	//        });

	//        modelBuilder.Entity<ChallanStockDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanStock).WithMany(p => p.ChallanStockDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChallanStockDetail_ChallanStock");
	//        });

	//        modelBuilder.Entity<ChargeType>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.ChargeTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChargeType_Accounts");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ChargeTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChargeType_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ChargeTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChargeType_SecurityUser");
	//        });

	//        modelBuilder.Entity<ChequeAwb>(entity =>
	//        {
	//            entity.HasOne(d => d.Bank).WithMany(p => p.ChequeAwbs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWB_Bank");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ChequeAwbs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWB_Buyer");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.ChequeAwbs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWB_Collection");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ChequeAwbs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWB_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ChequeAwbs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWB_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ChequeAwbs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWB_Location");
	//        });

	//        modelBuilder.Entity<ChequeAwbpayment>(entity =>
	//        {
	//            entity.HasOne(d => d.Bank).WithMany(p => p.ChequeAwbpayments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWBPayment_Bank");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ChequeAwbpayments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWBPayment_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ChequeAwbpayments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWBPayment_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ChequeAwbpayments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWBPayment_Location");

	//            entity.HasOne(d => d.Payment).WithMany(p => p.ChequeAwbpayments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWBPayment_Payment");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.ChequeAwbpayments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeAWBPayment_Supplier");
	//        });

	//        modelBuilder.Entity<ChequeBook>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ChequeBookApprovedByNavigations).HasConstraintName("FK_ChequeBook_SecurityUser1");

	//            entity.HasOne(d => d.Bank).WithMany(p => p.ChequeBooks).HasConstraintName("FK_ChequeBook_Bank");

	//            entity.HasOne(d => d.EnterdByNavigation).WithMany(p => p.ChequeBookEnterdByNavigations).HasConstraintName("FK_ChequeBook_SecurityUser");
	//        });

	//        modelBuilder.Entity<ChequeBookDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.ChequeBook).WithMany(p => p.ChequeBookDetails).HasConstraintName("FK_ChequeBookDetail_ChequeBook");
	//        });

	//        modelBuilder.Entity<ChequeDetail>(entity =>
	//        {
	//            entity.Property(e => e.ChequeDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Bank).WithMany(p => p.ChequeDetailBanks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeDetail_Bank");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.ChequeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeDetail_Collection");

	//            entity.HasOne(d => d.Emi).WithMany(p => p.ChequeDetails).HasConstraintName("FK_ChequeDetail_CardEMIDeduction");

	//            entity.HasOne(d => d.PosmachineBank).WithMany(p => p.ChequeDetailPosmachineBanks).HasConstraintName("FK_ChequeDetail_POSMachineBank");

	//            entity.HasOne(d => d.SendBank).WithMany(p => p.ChequeDetailSendBanks).HasConstraintName("FK_ChequeDetail_Bank1");
	//        });

	//        modelBuilder.Entity<ChequeDetailPayment>(entity =>
	//        {
	//            entity.HasOne(d => d.Bank).WithMany(p => p.ChequeDetailPaymentBanks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeDetailPayment_Bank");

	//            entity.HasOne(d => d.Payment).WithMany(p => p.ChequeDetailPayments).HasConstraintName("FK_ChequeDetailPayment_Payment");

	//            entity.HasOne(d => d.SendBank).WithMany(p => p.ChequeDetailPaymentSendBanks).HasConstraintName("FK_ChequeDetailPayment_Bank1");
	//        });

	//        modelBuilder.Entity<ChequeHistory>(entity =>
	//        {
	//            entity.Property(e => e.ChequeType).HasComment("C=Collection, P=Payment");

	//            entity.HasOne(d => d.Bank).WithMany(p => p.ChequeHistoryBanks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeHistory_Bank");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.ChequeHistories).HasConstraintName("FK_ChequeHistory_Collection");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ChequeHistories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequeHistory_SecurityUser");

	//            entity.HasOne(d => d.Paymeny).WithMany(p => p.ChequeHistories).HasConstraintName("FK_ChequeHistory_Payment");

	//            entity.HasOne(d => d.SendBank).WithMany(p => p.ChequeHistorySendBanks).HasConstraintName("FK_ChequeHistory_Bank1");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.ChequeHistories).HasConstraintName("FK_ChequeHistory_Voucher");
	//        });

	//        modelBuilder.Entity<ChequePrintHistory>(entity =>
	//        {
	//            entity.HasKey(e => e.ChequePrintHistoryId).HasName("PK__ChequePr__5A065FE06292E859");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ChequePrintHistories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ChequePrintHistory_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ChequePrintHistories).HasConstraintName("FK_ChequePrintHistory_SecurityUser");
	//        });

	//        modelBuilder.Entity<Collection>(entity =>
	//        {
	//            entity.ToTable("Collection", tb => tb.HasTrigger("TR_AUTO_SETTLEMENT_When_Collection_Approved"));

	//            entity.Property(e => e.CollectionId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.PreviousOutstanding).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CollectionApprovedByNavigations).HasConstraintName("FK_Collection_SecurityUser");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.Collections)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.CollectionCancelledByNavigations).HasConstraintName("FK_Collection_SecurityUser3");

	//            entity.HasOne(d => d.CollectedByNavigation).WithMany(p => p.Collections).HasConstraintName("FK_Collection_Employee");

	//            entity.HasOne(d => d.CollectionMode).WithMany(p => p.Collections)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_PaymentMode");

	//            entity.HasOne(d => d.CollectionType).WithMany(p => p.Collections)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_BiznessEventType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Collections)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Company");

	//            entity.HasOne(d => d.DepositedBank).WithMany(p => p.Collections).HasConstraintName("FK_Collection_Bank");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CollectionEntryByNavigations).HasConstraintName("FK_Collection_SecurityUser4");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Collections)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.Collections).HasConstraintName("FK_Collection_Project");

	//            entity.HasOne(d => d.ServiceCall).WithMany(p => p.Collections).HasConstraintName("FK_Collection_Service_Call");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.Collections).HasConstraintName("FK_Collection_Voucher");
	//        });

	//        modelBuilder.Entity<CollectionBuyer>(entity =>
	//        {
	//            entity.HasKey(e => e.CollectionBuyerId).HasName("PK__Collecti__CB35B8F30EF1EB57");

	//            entity.Property(e => e.Amount).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CollectionBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Collectio__Buyer__25B31578");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.CollectionBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Collectio__Colle__24BEF13F");
	//        });

	//        modelBuilder.Entity<CollectionHire>(entity =>
	//        {
	//            entity.HasKey(e => e.CollectionHireId).HasName("PK_Collection_Hire_1");

	//            entity.Property(e => e.CollectionId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.CollectionHires)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Hire_Collection");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.CollectionHires)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Hire_SalesOrder");
	//        });

	//        modelBuilder.Entity<CollectionIndent>(entity =>
	//        {
	//            entity.Property(e => e.CollectionIndentId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Collection).WithMany(p => p.CollectionIndents)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Indent_Collection");

	//            entity.HasOne(d => d.Indent).WithMany(p => p.CollectionIndents)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Indent_Indent_Distributor");
	//        });

	//        modelBuilder.Entity<CollectionInvoice>(entity =>
	//        {
	//            entity.HasKey(e => e.CollectionInvoiceId).HasName("PK_CollectionInvoice");

	//            entity.Property(e => e.CollectionInvoiceId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.CollectionInvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Collection_Invoice_Collection");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.CollectionInvoices).HasConstraintName("FK_Collection_Invoice_SalesOrder");
	//        });

	//        modelBuilder.Entity<CollectionNo>(entity =>
	//        {
	//            entity.Property(e => e.Year).IsFixedLength();

	//            entity.HasOne(d => d.Company).WithMany(p => p.CollectionNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CollectionNo_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CollectionNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CollectionNo_Location");
	//        });

	//        modelBuilder.Entity<CollectionTax>(entity =>
	//        {
	//            entity.HasKey(e => e.CollectionTaxId).HasName("PK__Collecti__A9BD7FDDD19C53E4");

	//            entity.HasOne(d => d.Collection).WithMany(p => p.CollectionTaxes).HasConstraintName("FK__Collectio__Colle__066F7449");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.CollectionTaxes).HasConstraintName("FK__Collectio__TaxId__07639882");
	//        });

	//        modelBuilder.Entity<Color>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Colors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Color_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Colors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Color_SecurityUser");
	//        });

	//        modelBuilder.Entity<ComComNotificationLog>(entity =>
	//        {
	//            entity.Property(e => e.Settlled).HasDefaultValueSql("((0))");
	//        });

	//        modelBuilder.Entity<ComComProcessDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Not).WithMany(p => p.InverseNot).HasConstraintName("FK_Com_ComProcessDetail_Com_ComProcessDetail");
	//        });

	//        modelBuilder.Entity<ComNotificationTypeDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.NotificationType).WithMany(p => p.ComNotificationTypeDetails).HasConstraintName("FK_Com_NotificationTypeDetail_Com_NotificationType");
	//        });

	//        modelBuilder.Entity<ComTemplateMain>(entity =>
	//        {
	//            entity.HasKey(e => e.Id).HasName("PK_COM_Template");
	//        });

	//        modelBuilder.Entity<Company>(entity =>
	//        {
	//            entity.HasOne(d => d.BusinessType).WithMany(p => p.Companies).HasConstraintName("FK_Company_BusinessType");

	//            entity.HasOne(d => d.Country).WithMany(p => p.Companies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Company_Country");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Companies).HasConstraintName("FK_Company_SecurityUser");

	//            entity.HasOne(d => d.FinancialSubActivity).WithMany(p => p.Companies).HasConstraintName("FK__Company__Financi__40E6F9F8");

	//            entity.HasOne(d => d.Language).WithMany(p => p.Companies).HasConstraintName("FK_Company_Language");

	//            entity.HasOne(d => d.ParentCompany).WithMany(p => p.InverseParentCompany).HasConstraintName("FK_Company_Company");
	//        });

	//        modelBuilder.Entity<CompanyWeb>(entity =>
	//        {
	//            entity.HasKey(e => e.CompanyWebId).HasName("PK__Company___ACC66CF2D58A6AAC");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_BiznessEventTypeId");

	//            entity.HasOne(d => d.BuyerGroup).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_BuyerGroupId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CompanyWebs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Company_Web_CompanyId");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_DiscountTypeId");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_EmployeeId");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_LocationId");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_PriceTypeId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_ProjectId");

	//            entity.HasOne(d => d.SecurityUser).WithMany(p => p.CompanyWebs).HasConstraintName("FK_Company_Web_SecurityUserId");
	//        });

	//        modelBuilder.Entity<ComplainReceived>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ComplainReceivedApprovedByNavigations).HasConstraintName("FK_ComplainReceived_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ComplainReceiveds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceived_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ComplainReceivedCancelledByNavigations).HasConstraintName("FK_ComplainReceived_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ComplainReceiveds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceived_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ComplainReceiveds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceived_Location");

	//            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.ComplainReceivedReceivedByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceived_SecurityUser");
	//        });

	//        modelBuilder.Entity<ComplainReceivedDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ComplainReceivedDetails).HasConstraintName("FK_ComplainReceivedDetail_Buyer");

	//            entity.HasOne(d => d.ComplainReceived).WithMany(p => p.ComplainReceivedDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceivedDetail_ComplainReceived");

	//            entity.HasOne(d => d.PreviousDelivery).WithMany(p => p.ComplainReceivedDetails).HasConstraintName("FK_ComplainReceivedDetail_CustomerDelivery");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ComplainReceivedDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceivedDetail_Product");

	//            entity.HasOne(d => d.TestingByNavigation).WithMany(p => p.ComplainReceivedDetails).HasConstraintName("FK_ComplainReceivedDetail_SecurityUser");
	//        });

	//        modelBuilder.Entity<ComplainReceivedDetailProblem>(entity =>
	//        {
	//            entity.HasOne(d => d.ComplainReceivedDetail).WithMany(p => p.ComplainReceivedDetailProblems)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceivedDetailProblem_ComplainReceivedDetail");

	//            entity.HasOne(d => d.ComplainReceived).WithMany(p => p.ComplainReceivedDetailProblems)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceivedDetailProblem_ComplainReceived");

	//            entity.HasOne(d => d.Problem).WithMany(p => p.ComplainReceivedDetailProblems)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ComplainReceivedDetailProblem_Problem");
	//        });

	//        modelBuilder.Entity<ConditionalCreditDay>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ConditionalCreditDays)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditDays_Buyer");

	//            entity.HasOne(d => d.CreditDaysChangedByNavigation).WithMany(p => p.ConditionalCreditDays)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditDays_SecurityUser");

	//            entity.HasOne(d => d.ProposedByNavigation).WithMany(p => p.ConditionalCreditDays).HasConstraintName("FK_ConditionalCreditDays_Employee");
	//        });

	//        modelBuilder.Entity<ConditionalCreditLimitRequisition>(entity =>
	//        {
	//            entity.HasKey(e => e.ConditionalCreditLimitRequisitionId).HasName("PK__Conditio__D533DF472C82107B");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ConditionalCreditLimitRequisitionApprovedByNavigations).HasConstraintName("FK_ConditionalCreditLimitRequisition_ApprovedBy");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ConditionalCreditLimitRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditLimitRequisition_CompanyId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ConditionalCreditLimitRequisitionEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditLimitRequisition_EnteredBy");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ConditionalCreditLimitRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditLimitRequisition_LocationId");

	//            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.ConditionalCreditLimitRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditLimitRequisition_RequestedBy");
	//        });

	//        modelBuilder.Entity<ConditionalCreditLimitRequisitionDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.ConditionalCreditLimitRequisitionDetailId).HasName("PK__Conditio__E3582D0FBAC447A4");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ConditionalCreditLimitRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditLimitRequisitionDetail_BuyerId");

	//            entity.HasOne(d => d.ConditionalCreditLimitRequisition).WithMany(p => p.ConditionalCreditLimitRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditLimitRequisitionDetail_ConditionalCreditLimitRequisitionId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ConditionalCreditLimitRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalCreditLimitRequisitionDetail_EnteredBy");

	//            entity.HasOne(d => d.LinkedSalesOrderNavigation).WithMany(p => p.ConditionalCreditLimitRequisitionDetails).HasConstraintName("FK_ConditionalCreditLimitRequisitionDetail_LinkedSalesOrder");
	//        });

	//        modelBuilder.Entity<ConditionalLimit>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ConditionalLimits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalLimit_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ConditionalLimits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalLimit_Company");

	//            entity.HasOne(d => d.LimitChangedByNavigation).WithMany(p => p.ConditionalLimits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConditionalLimit_SecurityUser");

	//            entity.HasOne(d => d.LimitRequestedByNavigation).WithMany(p => p.ConditionalLimits).HasConstraintName("FK_ConditionalLimit_Employee");
	//        });

	//        modelBuilder.Entity<ConnectivityType>(entity =>
	//        {
	//            entity.HasKey(e => e.ConnectivityTypeId).HasName("PK__Connecti__948E6891D510B7C4");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ConnectivityTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Connectiv__Compa__18F838D8");
	//        });

	//        modelBuilder.Entity<ContraAccount>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.ContraAccountAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ContraAccounts_Accounts");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ContraAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ContraAccounts_Company");

	//            entity.HasOne(d => d.Contra).WithMany(p => p.ContraAccountContras)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ContraAccounts_Accounts1");
	//        });

	//        modelBuilder.Entity<ControlAccount>(entity =>
	//        {
	//            entity.HasOne(d => d.AccGroup).WithMany(p => p.ControlAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ControlAccount_AccGroup");

	//            entity.HasOne(d => d.AccSubGroup).WithMany(p => p.ControlAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ControlAccount_AccSubGroup");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ControlAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ControlAccount_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ControlAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ControlAccount_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ControlAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ControlAccount_Location");
	//        });

	//        modelBuilder.Entity<Conversion>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ConversionApprovedByNavigations).HasConstraintName("FK_Conversion_SecurityUser");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ConversionCancelledByNavigations).HasConstraintName("FK_Conversion_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Conversions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Conversion_Company");

	//            entity.HasOne(d => d.ConversionBatch).WithMany(p => p.Conversions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Conversion_ConversionBatch");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Conversions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Conversion_Location");

	//            entity.HasOne(d => d.PreparedByNavigation).WithMany(p => p.ConversionPreparedByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Conversion_SecurityUser1");
	//        });

	//        modelBuilder.Entity<ConversionBatch>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ConversionBatches)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionBatch_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ConversionBatches)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionBatch_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ConversionBatches)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionBatch_Location");
	//        });

	//        modelBuilder.Entity<ConversionBatchDetail>(entity =>
	//        {
	//            entity.Property(e => e.ConversionProductType).HasComment("From=F, To=T and Wastage=W");

	//            entity.HasOne(d => d.ConversionBatch).WithMany(p => p.ConversionBatchDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionBatchDetail_ConversionBatch");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ConversionBatchDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionBatchDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ConversionBatchDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionBatchDetail_UnitType");
	//        });

	//        modelBuilder.Entity<ConversionDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Conversion).WithMany(p => p.ConversionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionDetail_Conversion");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ConversionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ConversionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionDetail_UnitType");
	//        });

	//        modelBuilder.Entity<ConversionDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.ConversionDetail).WithMany(p => p.ConversionDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionDetailSerial_ConversionDetail");

	//            entity.HasOne(d => d.Conversion).WithMany(p => p.ConversionDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ConversionDetailSerial_Conversion");
	//        });

	//        modelBuilder.Entity<CorpQuotation>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CorpQuotationApprovedByNavigations).HasConstraintName("FK_CorpQuotation_SecurityUser1");

	//            entity.HasOne(d => d.BankGuranteeBank).WithMany(p => p.CorpQuotations).HasConstraintName("FK_CorpQuotation_Bank");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CorpQuotations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.CorpQuotationCancelledByNavigations).HasConstraintName("FK_CorpQuotation_SecurityUser3");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CorpQuotations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CorpQuotationEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CorpQuotations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Location");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.CorpQuotations).HasConstraintName("FK_CorpQuotation_PaymentMode");

	//            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.CorpQuotationRequestedByNavigations).HasConstraintName("FK_CorpQuotation_Employee");

	//            entity.HasOne(d => d.SampleProvidedByNavigation).WithMany(p => p.CorpQuotationSampleProvidedByNavigations).HasConstraintName("FK_CorpQuotation_SecurityUser2");

	//            entity.HasOne(d => d.SampleRequestedByNavigation).WithMany(p => p.CorpQuotationSampleRequestedByNavigations).HasConstraintName("FK_CorpQuotation_Employee1");
	//        });

	//        modelBuilder.Entity<CorpQuotationAttachment>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CorpQuotationAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Attachment_SecurityUser");
	//        });

	//        modelBuilder.Entity<CorpQuotationDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.CorpQuotation).WithMany(p => p.CorpQuotationDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotationDetail_CorpQuotation");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CorpQuotationDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotationDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.CorpQuotationDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotationDetail_UnitType");
	//        });

	//        modelBuilder.Entity<CorpQuotationDetailRevision>(entity =>
	//        {
	//            entity.HasOne(d => d.Product).WithMany(p => p.CorpQuotationDetailRevisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotationDetail_Revision_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.CorpQuotationDetailRevisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotationDetail_Revision_UnitType");
	//        });

	//        modelBuilder.Entity<CorpQuotationRevision>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CorpQuotationRevisionApprovedByNavigations).HasConstraintName("FK_CorpQuotation_Revision_SecurityUser1");

	//            entity.HasOne(d => d.BankGuranteeBank).WithMany(p => p.CorpQuotationRevisions).HasConstraintName("FK_CorpQuotation_Revision_Bank");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CorpQuotationRevisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Revision_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.CorpQuotationRevisionCancelledByNavigations).HasConstraintName("FK_CorpQuotation_Revision_SecurityUser3");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CorpQuotationRevisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Revision_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CorpQuotationRevisionEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Revision_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CorpQuotationRevisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Revision_Location");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.CorpQuotationRevisions).HasConstraintName("FK_CorpQuotation_Revision_PaymentMode");

	//            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.CorpQuotationRevisionRequestedByNavigations).HasConstraintName("FK_CorpQuotation_Revision_Employee");

	//            entity.HasOne(d => d.SampleProvidedByNavigation).WithMany(p => p.CorpQuotationRevisionSampleProvidedByNavigations).HasConstraintName("FK_CorpQuotation_Revision_SecurityUser2");

	//            entity.HasOne(d => d.SampleRequestedByNavigation).WithMany(p => p.CorpQuotationRevisionSampleRequestedByNavigations).HasConstraintName("FK_CorpQuotation_Revision_Employee1");
	//        });

	//        modelBuilder.Entity<CorpQuotationTax>(entity =>
	//        {
	//            entity.HasOne(d => d.CorpQuotation).WithMany(p => p.CorpQuotationTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Tax_CorpQuotation");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.CorpQuotationTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_Tax_Tax");
	//        });

	//        modelBuilder.Entity<CorpQuotationTaxRevision>(entity =>
	//        {
	//            entity.HasOne(d => d.CorpQuotationRevision).WithMany(p => p.CorpQuotationTaxRevisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_TaxRevision_CorpQuotation_Revision");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.CorpQuotationTaxRevisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CorpQuotation_TaxRevision_Tax");
	//        });

	//        modelBuilder.Entity<CostSheet>(entity =>
	//        {
	//            entity.Property(e => e.Ltrinterest).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.OtherExpenses).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CostSheetApprovedByNavigations).HasConstraintName("FK_CostSheet_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.CostSheetCancelledByNavigations).HasConstraintName("FK_CostSheet_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CostSheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CostSheetEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_SecurityUser");

	//            entity.HasOne(d => d.ImporterBank).WithMany(p => p.CostSheetImporterBanks).HasConstraintName("FK_CostSheet_Bank1");

	//            entity.HasOne(d => d.Importer).WithMany(p => p.CostSheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_AllCompany");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CostSheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Location");

	//            entity.HasOne(d => d.Pinvoice).WithMany(p => p.CostSheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_PInvoice");

	//            entity.HasOne(d => d.SupplierBank).WithMany(p => p.CostSheetSupplierBanks).HasConstraintName("FK_CostSheet_Bank");
	//        });

	//        modelBuilder.Entity<CostSheetBc>(entity =>
	//        {
	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetBcs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_BC_CostSheet");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CostSheetBcs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_BC_SecurityUser");

	//            entity.HasOne(d => d.PayableAccountNavigation).WithMany(p => p.CostSheetBcs).HasConstraintName("FK_CostSheet_BC_Accounts");
	//        });

	//        modelBuilder.Entity<CostSheetBlcltr>(entity =>
	//        {
	//            entity.HasOne(d => d.Blcvoucher).WithMany(p => p.CostSheetBlcltrBlcvouchers).HasConstraintName("FK_CostSheet_BLCLTR_Voucher");

	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetBlcltrs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_BLCLTR_CostSheet");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CostSheetBlcltrs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_BLCLTR_SecurityUser");

	//            entity.HasOne(d => d.TropeningVoucher).WithMany(p => p.CostSheetBlcltrTropeningVouchers).HasConstraintName("FK_CostSheet_BLCLTR_Voucher2");
	//        });

	//        modelBuilder.Entity<CostSheetCnf>(entity =>
	//        {
	//            entity.HasOne(d => d.Cnfaccount).WithMany(p => p.CostSheetCnfs).HasConstraintName("FK_CostSheet_CNF_Accounts");

	//            entity.HasOne(d => d.Cnfagent).WithMany(p => p.CostSheetCnfs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_CNF_AllCompany");

	//            entity.HasOne(d => d.CnfpaymentVoucher).WithMany(p => p.CostSheetCnfs).HasConstraintName("FK_CostSheet_CNF_Voucher");

	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetCnfs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_CNF_CostSheet");
	//        });

	//        modelBuilder.Entity<CostSheetDuty>(entity =>
	//        {
	//            entity.HasKey(e => e.CostSheetDutyId).HasName("PK_CostSheet_Others");

	//            entity.Property(e => e.Cd).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetDuties)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Duty_CostSheet");

	//            entity.HasOne(d => d.DutyPaymentVoucher).WithMany(p => p.CostSheetDuties).HasConstraintName("FK_CostSheet_Duty_Voucher");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CostSheetDuties)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Duty_SecurityUser");
	//        });

	//        modelBuilder.Entity<CostSheetFreight>(entity =>
	//        {
	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetFreights)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Freight_CostSheet");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CostSheetFreights)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Freight_SecurityUser");

	//            entity.HasOne(d => d.FreightAccount).WithMany(p => p.CostSheetFreights).HasConstraintName("FK_CostSheet_Freight_Accounts");

	//            entity.HasOne(d => d.FreightCompany).WithMany(p => p.CostSheetFreights)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Freight_AllCompany");

	//            entity.HasOne(d => d.FreightPaymentVoucher).WithMany(p => p.CostSheetFreights).HasConstraintName("FK_CostSheet_Freight_Voucher");
	//        });

	//        modelBuilder.Entity<CostSheetIn>(entity =>
	//        {
	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Ins_CostSheet");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CostSheetIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Ins_SecurityUser");

	//            entity.HasOne(d => d.InsuranceAdvanceVoucher).WithMany(p => p.CostSheetIns).HasConstraintName("FK_CostSheet_Ins_Voucher");

	//            entity.HasOne(d => d.InsuranceComapny).WithMany(p => p.CostSheetIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_Ins_AllCompany");

	//            entity.HasOne(d => d.PayableAccountNavigation).WithMany(p => p.CostSheetIns).HasConstraintName("FK_CostSheet_Ins_Accounts");
	//        });

	//        modelBuilder.Entity<CostSheetLimdetail>(entity =>
	//        {
	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetLimdetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_LIMDetail_CostSheet");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CostSheetLimdetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_LIMDetail_SecurityUser");

	//            entity.HasOne(d => d.PaymentVoucher).WithMany(p => p.CostSheetLimdetails).HasConstraintName("FK_CostSheet_LIMDetail_Voucher");
	//        });

	//        modelBuilder.Entity<CostSheetPsisg>(entity =>
	//        {
	//            entity.HasOne(d => d.CostSheet).WithMany(p => p.CostSheetPsisgs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_PSISG_CostSheet");

	//            entity.HasOne(d => d.Psicompany).WithMany(p => p.CostSheetPsisgs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CostSheet_PSISG_AllCompany");

	//            entity.HasOne(d => d.Sgaccount).WithMany(p => p.CostSheetPsisgs).HasConstraintName("FK_CostSheet_PSISG_Accounts");

	//            entity.HasOne(d => d.SgpaymentVoucher).WithMany(p => p.CostSheetPsisgs).HasConstraintName("FK_CostSheet_PSISG_Voucher");
	//        });

	//        modelBuilder.Entity<Country>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Countries).HasConstraintName("FK_Country_SecurityUser");
	//        });

	//        modelBuilder.Entity<CreditCollectionMonitoring>(entity =>
	//        {
	//            entity.HasKey(e => e.CreditCollectionMonitoringId).HasName("PK__CreditCo__DADD2B3CF1407C1D");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CreditCollectionMonitorings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditCollectionMonitoring_BuyerId");

	//            entity.HasOne(d => d.ClosedByNavigation).WithMany(p => p.CreditCollectionMonitoringClosedByNavigations).HasConstraintName("FK_CreditCollectionMonitoring_ClosedBy");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CreditCollectionMonitorings).HasConstraintName("FK_CreditCollectionMonitoring_CompanyId");

	//            entity.HasOne(d => d.ConditionalCreditLimitRequisitionDetail).WithMany(p => p.CreditCollectionMonitorings).HasConstraintName("FK_CreditCollectionMonitoring_ConditionalCreditLimitRequisitionDetailId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CreditCollectionMonitoringEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditCollectionMonitoring_EnteredBy");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.CreditCollectionMonitorings).HasConstraintName("FK_CreditCollectionMonitoring_PaymentModeId");

	//            entity.HasOne(d => d.ResponsibleEmployee).WithMany(p => p.CreditCollectionMonitorings).HasConstraintName("FK_CreditCollectionMonitoring_ResponsibleEmployeeId");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.CreditCollectionMonitorings).HasConstraintName("FK_CreditCollectionMonitoring_SalesOrderId");
	//        });

	//        modelBuilder.Entity<CreditManagementLog>(entity =>
	//        {
	//            entity.Property(e => e.CreditManagementLogId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CreditManagementLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditManagementLog_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CreditManagementLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditManagementLog_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CreditManagementLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditManagementLog_SecurityUser");
	//        });

	//        modelBuilder.Entity<CreditNote>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CreditNoteApprovedByNavigations).HasConstraintName("FK_CreditNote_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CreditNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNote_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.CreditNoteCancelledByNavigations).HasConstraintName("FK_CreditNote_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CreditNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNote_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CreditNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNote_Location");

	//            entity.HasOne(d => d.User).WithMany(p => p.CreditNoteUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNote_SecurityUser");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.CreditNotes).HasConstraintName("FK_CreditNote_Voucher");
	//        });

	//        modelBuilder.Entity<CreditNoteDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.CreditNote).WithMany(p => p.CreditNoteDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteDetail_CreditNote");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CreditNoteDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.CreditNoteDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteDetail_UnitType");
	//        });

	//        modelBuilder.Entity<CreditNoteDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.CreditNoteDetail).WithMany(p => p.CreditNoteDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteDetailSerial_CreditNoteDetail");

	//            entity.HasOne(d => d.CreditNote).WithMany(p => p.CreditNoteDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteDetailSerial_CreditNote");
	//        });

	//        modelBuilder.Entity<CreditNoteRequisition>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CreditNoteRequisitionApprovedByNavigations).HasConstraintName("FK_CreditNoteRequisition_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CreditNoteRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteRequisition_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CreditNoteRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteRequisition_Location");

	//            entity.HasOne(d => d.RequisitionRequestedByNavigation).WithMany(p => p.CreditNoteRequisitions).HasConstraintName("FK_CreditNoteRequisition_Employee1");

	//            entity.HasOne(d => d.RequsitionByNavigation).WithMany(p => p.CreditNoteRequisitionRequsitionByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteRequisition_SecurityUser");
	//        });

	//        modelBuilder.Entity<CreditNoteRequistionDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.CreditNoteRequistion).WithMany(p => p.CreditNoteRequistionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteRequistionDetail_CreditNoteRequisition");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CreditNoteRequistionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CreditNoteRequistionDetail_Product");
	//        });

	//        modelBuilder.Entity<CrmBuyerCommunication>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CrmBuyerCommunicationApprovedByNavigations).HasConstraintName("FK_CRM_BuyerCommunication_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CrmBuyerCommunications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerCommunication_Buyer");

	//            entity.HasOne(d => d.CommunicationType).WithMany(p => p.CrmBuyerCommunicationCommunicationTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerCommunication_CRM_CommunicationType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CrmBuyerCommunications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerCommunication_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CrmBuyerCommunicationEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerCommunication_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CrmBuyerCommunications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerCommunication_Location");

	//            entity.HasOne(d => d.NextCommunicationType).WithMany(p => p.CrmBuyerCommunicationNextCommunicationTypes).HasConstraintName("FK_CRM_BuyerCommunication_CRM_CommunicationType1");

	//            entity.HasOne(d => d.Status).WithMany(p => p.CrmBuyerCommunications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerCommunication_CRM_BuyerStatus");
	//        });

	//        modelBuilder.Entity<CrmBuyerStatus>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.CrmBuyerStatuses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerStatus_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CrmBuyerStatuses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_BuyerStatus_SecurityUser");
	//        });

	//        modelBuilder.Entity<CrmBuyerSurveyDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.CrmBuyerSurveyDetailId).HasName("PK__CRM_Buye__480CD88E60C3F08D");

	//            entity.Property(e => e.EntryDate).HasDefaultValueSql("(getdate())");
	//            entity.Property(e => e.Mrcamount).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.Otcamount).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.AssignedEngineerNavigation).WithMany(p => p.CrmBuyerSurveyDetailAssignedEngineerNavigations).HasConstraintName("FK__CRM_Buyer__Assig__4DA10B41");

	//            entity.HasOne(d => d.BillCollector).WithMany(p => p.CrmBuyerSurveyDetailBillCollectors).HasConstraintName("FK__CRM_Buyer__BillC__23FFD730");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CrmBuyerSurveyDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CRM_Buyer__Buyer__49D07A5D");

	//            entity.HasOne(d => d.ConnectedPop).WithMany(p => p.CrmBuyerSurveyDetailConnectedPops).HasConstraintName("FK__CRM_Buyer__Conne__424F5426");

	//            entity.HasOne(d => d.ConnectivityTypeNavigation).WithMany(p => p.CrmBuyerSurveyDetails).HasConstraintName("FK_CRM_BuyerSurveyDetail_ConnectivityType");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.CrmBuyerSurveyDetailEmployees)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CRM_Buyer__Emplo__4AC49E96");

	//            entity.HasOne(d => d.Pop).WithMany(p => p.CrmBuyerSurveyDetailPops).HasConstraintName("FK__CRM_Buyer__PopId__4E952F7A");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CrmBuyerSurveyDetailProducts).HasConstraintName("FK__CRM_Buyer__Produ__4BB8C2CF");

	//            entity.HasOne(d => d.RadioTypeNavigation).WithMany(p => p.CrmBuyerSurveyDetailRadioTypeNavigations).HasConstraintName("FK__CRM_Buyer__Radio__24F3FB69");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.CrmBuyerSurveyDetails).HasConstraintName("FK__CRM_Buyer__Sales__4CACE708");

	//            entity.HasOne(d => d.Status).WithMany(p => p.CrmBuyerSurveyDetails).HasConstraintName("FK__CRM_Buyer__Statu__47140943");
	//        });

	//        modelBuilder.Entity<CrmBuyerSurveyDetailProduct>(entity =>
	//        {
	//            entity.HasKey(e => e.CrmBuyerSurveyDetailProductId).HasName("PK__CRM_Buye__D1F06C98CD8211D8");

	//            entity.Property(e => e.AmountPaid).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.NegotiatedCost).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.Quantity).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.TotalCost).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.UnitPrice).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.CrmBuyerSurveyDetail).WithMany(p => p.CrmBuyerSurveyDetailProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CRM_Buyer__CRM_B__5359E497");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CrmBuyerSurveyDetailProductsNavigation)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CRM_Buyer__Produ__544E08D0");
	//        });

	//        modelBuilder.Entity<CrmBuyerSurveyDetailProductTemplate>(entity =>
	//        {
	//            entity.HasKey(e => e.CrmsurveyTemplateId).HasName("PK__CRM_Buye__6F326268A56F75FE");

	//            entity.Property(e => e.TemplateName).HasDefaultValueSql("('')");

	//            entity.HasOne(d => d.ConnectivityType).WithMany(p => p.CrmBuyerSurveyDetailProductTemplates)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CRM_Buyer__Conne__1BD4A583");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CrmBuyerSurveyDetailProductTemplates)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CRM_Buyer__Produ__1CC8C9BC");
	//        });

	//        modelBuilder.Entity<CrmCommunicationType>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.CrmCommunicationTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_CommunicationType_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CrmCommunicationTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_CommunicationType_SecurityUser");
	//        });

	//        modelBuilder.Entity<CrmInstallationStatus>(entity =>
	//        {
	//            entity.HasKey(e => e.InstallationStatusId).HasName("PK__CRM_Inst__CFF8F229346FBFED");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CrmInstallationStatuses).HasConstraintName("FK__CRM_Insta__Compa__045221AD");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CrmInstallationStatuses).HasConstraintName("FK__CRM_Insta__Entry__054645E6");
	//        });

	//        modelBuilder.Entity<CrmLeadForward>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CrmLeadForwards)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_LeadForward_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CrmLeadForwards)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_LeadForward_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CrmLeadForwardEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_LeadForward_SecurityUser2");

	//            entity.HasOne(d => d.ForwardFromNavigation).WithMany(p => p.CrmLeadForwardForwardFromNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_LeadForward_SecurityUser");

	//            entity.HasOne(d => d.ForwardToNavigation).WithMany(p => p.CrmLeadForwardForwardToNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_LeadForward_SecurityUser1");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CrmLeadForwards)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_LeadForward_Location");
	//        });

	//        modelBuilder.Entity<CrmSource>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.CrmSources)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_Source_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.CrmSources)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CRM_Source_SecurityUser");
	//        });

	//        modelBuilder.Entity<Cssheet>(entity =>
	//        {
	//            entity.HasKey(e => e.Csid).HasName("PK__CSSheet__F5F0197B59D201C8");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Cssheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CSSheet__Company__14688DE5");

	//            entity.HasOne(d => d.CscreatedByNavigation).WithMany(p => p.Cssheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CSSheet__CSCreat__137469AC");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Cssheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CSSheet__EntryBy__1650D657");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Cssheets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CSSheet__Locatio__155CB21E");
	//        });

	//        modelBuilder.Entity<CssheetDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.CssheetDetailId).HasName("PK__CSSheetD__01884123BF2D14CD");

	//            entity.HasOne(d => d.Cs).WithMany(p => p.CssheetDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CSSheetDet__CSId__192D4302");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CssheetDetails).HasConstraintName("FK__CSSheetDe__Produ__1B158B74");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.CssheetDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__CSSheetDe__Suppl__1A21673B");
	//        });

	//        modelBuilder.Entity<CurrencyRate>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.CurrencyRates)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrencyRate_Company");
	//        });

	//        modelBuilder.Entity<CurrentStock>(entity =>
	//        {
	//            entity.ToTable("CurrentStock", tb => tb.HasTrigger("T_Current Stock_Log_UPDATE"));

	//            entity.Property(e => e.CurrentStocktId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.StockInType).HasComment("Purchase=P,Import=I,SalesReturn=R,Adjustment=A,Transfer=T");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CurrentStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrentStock_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CurrentStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrentStock_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CurrentStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrentStock_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CurrentStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrentStock_Product");

	//            entity.HasOne(d => d.Project).WithMany(p => p.CurrentStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrentStock_Project");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.CurrentStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrentStock_UnitType");
	//        });

	//        modelBuilder.Entity<CurrentStockDetail>(entity =>
	//        {
	//            entity.Property(e => e.CurrentStockDetailtId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.CurrentStock).WithMany(p => p.CurrentStockDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CurrentStockDetail_CurrentStock");
	//        });

	//        modelBuilder.Entity<CustomDuty>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.CustomDuties)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomDuty_Company");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.CustomDuties)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomDuty_ProductGroup");
	//        });

	//        modelBuilder.Entity<CustomerDelivery>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CustomerDeliveryApprovedByNavigations).HasConstraintName("FK_CustomerDelivery_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CustomerDeliveries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDelivery_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.CustomerDeliveryCancelledByNavigations).HasConstraintName("FK_CustomerDelivery_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CustomerDeliveries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDelivery_Company");

	//            entity.HasOne(d => d.DeliveryByNavigation).WithMany(p => p.CustomerDeliveryDeliveryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDelivery_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CustomerDeliveries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDelivery_Location");
	//        });

	//        modelBuilder.Entity<CustomerDeliveryDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CustomerDeliveryDetails).HasConstraintName("FK_CustomerDeliveryDetail_Buyer");

	//            entity.HasOne(d => d.Complain).WithMany(p => p.CustomerDeliveryDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDeliveryDetail_ComplainReceived");

	//            entity.HasOne(d => d.CustomerDelivery).WithMany(p => p.CustomerDeliveryDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDeliveryDetail_CustomerDelivery");

	//            entity.HasOne(d => d.NewProduct).WithMany(p => p.CustomerDeliveryDetailNewProducts).HasConstraintName("FK_CustomerDeliveryDetail_Product1");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CustomerDeliveryDetailProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDeliveryDetail_Product");
	//        });

	//        modelBuilder.Entity<CustomerDemandOrder>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.CustomerDemandOrderApprovedByNavigations).HasConstraintName("FK_CustomerDemandOrder_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CustomerDemandOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrder_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.CustomerDemandOrderCancelledByNavigations).HasConstraintName("FK_CustomerDemandOrder_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CustomerDemandOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrder_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.CustomerDemandOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrder_Employee");

	//            entity.HasOne(d => d.Location).WithMany(p => p.CustomerDemandOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrder_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.CustomerDemandOrders).HasConstraintName("FK_CustomerDemandOrder_Project");

	//            entity.HasOne(d => d.User).WithMany(p => p.CustomerDemandOrderUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrder_SecurityUser");
	//        });

	//        modelBuilder.Entity<CustomerDemandOrderDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.CustomerDemandOrder).WithMany(p => p.CustomerDemandOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrderDetail_CustomerDemandOrder");

	//            entity.HasOne(d => d.PriceTakenByNavigation).WithMany(p => p.CustomerDemandOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrderDetail_SecurityUser");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.CustomerDemandOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrderDetail_PriceType");

	//            entity.HasOne(d => d.Product).WithMany(p => p.CustomerDemandOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrderDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.CustomerDemandOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrderDetail_UnitType");
	//        });

	//        modelBuilder.Entity<CustomerDemandOrderHire>(entity =>
	//        {
	//            entity.HasOne(d => d.CustomerDemandOrder).WithMany(p => p.CustomerDemandOrderHires)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrder_Hire_CustomerDemandOrder");
	//        });

	//        modelBuilder.Entity<CustomerDemandOrderHirePaymentSchedule>(entity =>
	//        {
	//            entity.HasOne(d => d.CustomerDemandOrder).WithMany(p => p.CustomerDemandOrderHirePaymentSchedules)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerDemandOrder_HirePaymentSchedule_CustomerDemandOrder");
	//        });

	//        modelBuilder.Entity<CustomerInsurance>(entity =>
	//        {
	//            entity.HasKey(e => e.CustomerInsuranceId).HasName("PK__Customer__CC376E92AD88ECF6");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CustomerInsurances).HasConstraintName("FK_CustomerInsurance_BuyerId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CustomerInsurances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerInsurance_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.CustomerInsurances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerInsurance_EntryBy");
	//        });

	//        modelBuilder.Entity<CustomerInsuranceHistory>(entity =>
	//        {
	//            entity.HasKey(e => e.CustomerInsuranceHistoryId).HasName("PK__Customer__87A04EAB727DA733");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CustomerInsuranceHistories).HasConstraintName("FK_CustomerInsuranceHistory_BuyerId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CustomerInsuranceHistories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerInsuranceHistory_CompanyId");
	//        });

	//        modelBuilder.Entity<CustomerStatus>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.CustomerStatuses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerStatus_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.CustomerStatuses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerStatus_Company");

	//            entity.HasOne(d => d.CustomerStatusReason).WithMany(p => p.CustomerStatuses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerStatus_CustomerStatusReason");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.CustomerStatuses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CustomerStatus_Employee");
	//        });

	//        modelBuilder.Entity<DailyLedger>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.DailyLedgers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DailyLedger_Accounts");

	//            entity.HasOne(d => d.Company).WithMany(p => p.DailyLedgers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DailyLedger_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.DailyLedgers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DailyLedger_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.DailyLedgers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DailyLedger_Location");
	//        });

	//        modelBuilder.Entity<DebitNote>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.DebitNoteApprovedByNavigations).HasConstraintName("FK_DebitNote_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.DebitNoteCancelledByNavigations).HasConstraintName("FK_DebitNote_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.DebitNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNote_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.DebitNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNote_Location");

	//            entity.HasOne(d => d.Lpurchase).WithMany(p => p.DebitNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNote_LPurchaseIn");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.DebitNotes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNote_Supplier");

	//            entity.HasOne(d => d.User).WithMany(p => p.DebitNoteUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNote_SecurityUser");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.DebitNotes).HasConstraintName("FK_DebitNote_Voucher");
	//        });

	//        modelBuilder.Entity<DebitNoteDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.DebitNote).WithMany(p => p.DebitNoteDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNoteDetail_DebitNote");

	//            entity.HasOne(d => d.Product).WithMany(p => p.DebitNoteDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNoteDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.DebitNoteDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNoteDetail_UnitType");
	//        });

	//        modelBuilder.Entity<DebitNoteDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.DebitNoteDetail).WithMany(p => p.DebitNoteDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNoteDetailSerial_DebitNoteDetail");

	//            entity.HasOne(d => d.DebitNote).WithMany(p => p.DebitNoteDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DebitNoteDetailSerial_DebitNote");
	//        });

	//        modelBuilder.Entity<DefaultSupportUser>(entity =>
	//        {
	//            entity.HasKey(e => e.DefaultSupportUserId).HasName("PK__DefaultS__C45F658644017983");

	//            entity.HasOne(d => d.Company).WithMany(p => p.DefaultSupportUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__DefaultSu__Compa__03B3032F");

	//            entity.HasOne(d => d.User).WithMany(p => p.DefaultSupportUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__DefaultSu__UserI__02BEDEF6");
	//        });

	//        modelBuilder.Entity<DeliveryFromProductionFloorDetail>(entity =>
	//        {
	//            entity.Property(e => e.DfpfdOrder).ValueGeneratedOnAdd();

	//            entity.HasOne(d => d.JobOrderDetail).WithMany(p => p.DeliveryFromProductionFloorDetails).HasConstraintName("FK__DeliveryF__JobOr__40670BB4");
	//        });

	//        modelBuilder.Entity<DeliveryOrder>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.DeliveryOrderApprovedByNavigations).HasConstraintName("FK_DeliveryOrder_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.DeliveryOrderCancelledByNavigations).HasConstraintName("FK_DeliveryOrder_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.DeliveryOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrder_Company");

	//            entity.HasOne(d => d.DeliveryByNavigation).WithMany(p => p.DeliveryOrderDeliveryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrder_SecurityUser");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.DeliveryOrders).HasConstraintName("FK_DeliveryOrder_Employee");

	//            entity.HasOne(d => d.Location).WithMany(p => p.DeliveryOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrder_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.DeliveryOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrder_Project");
	//        });

	//        modelBuilder.Entity<DeliveryOrderDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.DeliveryOrder).WithMany(p => p.DeliveryOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrderDetail_DeliveryOrder");

	//            entity.HasOne(d => d.Product).WithMany(p => p.DeliveryOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrderDetail_Product");

	//            entity.HasOne(d => d.Requisition).WithMany(p => p.DeliveryOrderDetails).HasConstraintName("FK_DeliveryOrderDetail_ProcurementRequisition");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.DeliveryOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrderDetail_UnitType");
	//        });

	//        modelBuilder.Entity<DeliveryOrderDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.DeliveryOrderDetail).WithMany(p => p.DeliveryOrderDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrderDetailSerial_DeliveryOrderDetail");

	//            entity.HasOne(d => d.DeliveryOrder).WithMany(p => p.DeliveryOrderDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DeliveryOrderDetailSerial_DeliveryOrder");
	//        });

	//        modelBuilder.Entity<Department>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Departments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Department_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Departments).HasConstraintName("FK_Department_SecurityUser");
	//        });

	//        modelBuilder.Entity<DepreciationPolicy>(entity =>
	//        {
	//            entity.HasKey(e => e.DepreciationPolicyId).HasName("PK__Deprecia__4A62E5FBC948A3F1");

	//            entity.Property(e => e.DateOfEntry).HasDefaultValueSql("(getdate())");
	//            entity.Property(e => e.DepreciationRate).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.AssetGroup).WithMany(p => p.DepreciationPolicies).HasConstraintName("FK__Depreciat__Asset__732795AB");

	//            entity.HasOne(d => d.Company).WithMany(p => p.DepreciationPolicies).HasConstraintName("FK__Depreciat__Compa__750FDE1D");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.DepreciationPolicies).HasConstraintName("FK__Depreciat__Entry__76040256");
	//        });

	//        modelBuilder.Entity<Designation>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Designations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Designation_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Designations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Designation_SecurityUser");
	//        });

	//        modelBuilder.Entity<Discount>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Discounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_Company");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.Discounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_DiscountType");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Discounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.Discounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_Product");
	//        });

	//        modelBuilder.Entity<DiscountAllAuthority>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.DiscountAllAuthorities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_AllAuthority_Company");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.DiscountAllAuthorities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_AllAuthority_DiscountType");
	//        });

	//        modelBuilder.Entity<DiscountDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.DiscountNavigation).WithMany(p => p.DiscountDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DiscountDetail_Discount");
	//        });

	//        modelBuilder.Entity<DiscountProductGroupBuyer>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.DiscountProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_ProductGroupBuyer_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.DiscountProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_ProductGroupBuyer_Company");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.DiscountProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_ProductGroupBuyer_DiscountType");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.DiscountProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_ProductGroupBuyer_ProductGroup");
	//        });

	//        modelBuilder.Entity<DiscountType>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.DiscountTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DiscountType_Company");
	//        });

	//        modelBuilder.Entity<DiscountTypeDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.DiscountTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DiscountTypeDetail_Company");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.DiscountTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DiscountTypeDetail_DiscountType");
	//        });

	//        modelBuilder.Entity<DiscountUser>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.DiscountUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_User_Company");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.DiscountUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_User_DiscountType");

	//            entity.HasOne(d => d.User).WithMany(p => p.DiscountUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Discount_User_SecurityUser");
	//        });

	//        modelBuilder.Entity<DistributorAndAccountsHeadAssignHistory>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.DistributorAndAccountsHeadAssignHistories).HasConstraintName("FK_DistributorAndAccountsHeadAssignHistory_Accounts");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.DistributorAndAccountsHeadAssignHistories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DistributorAndAccountsHeadAssignHistory_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.DistributorAndAccountsHeadAssignHistories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DistributorAndAccountsHeadAssignHistory_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.DistributorAndAccountsHeadAssignHistories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_DistributorAndAccountsHeadAssignHistory_Employee");
	//        });

	//        modelBuilder.Entity<District>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Districts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_District_Company");

	//            entity.HasOne(d => d.Division).WithMany(p => p.Districts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_District_Division");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Districts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_District_SecurityUser");

	//            entity.HasOne(d => d.InCharge).WithMany(p => p.Districts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_District_Employee");
	//        });

	//        modelBuilder.Entity<Division>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Divisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Division_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Divisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Division_SecurityUser");

	//            entity.HasOne(d => d.InCharge).WithMany(p => p.Divisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Division_Employee");

	//            entity.HasOne(d => d.Region).WithMany(p => p.Divisions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Division_Region");
	//        });

	//        modelBuilder.Entity<Employee>(entity =>
	//        {
	//            entity.HasKey(e => e.EmployeeId).HasName("PK_Employees");

	//            entity.Property(e => e.Active).HasDefaultValueSql("((1))");

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.Employees).HasConstraintName("FK_Employee_Accounts");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.Employees).HasConstraintName("FK_Employee_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Employees)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_Company");

	//            entity.HasOne(d => d.Department).WithMany(p => p.Employees).HasConstraintName("FK_Employee_Department");

	//            entity.HasOne(d => d.Designation).WithMany(p => p.Employees)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_Designation");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Employees)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_Location");

	//            entity.HasOne(d => d.User).WithMany(p => p.Employees)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employees_SecurityUser");
	//        });

	//        modelBuilder.Entity<EmployeeAllAuthority>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeAllAuthorities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_AllAuthority_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EmployeeAllAuthorityEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_AllAuthority_SecurityUser");

	//            entity.HasOne(d => d.User).WithMany(p => p.EmployeeAllAuthorityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_AllAuthority_SecurityUser1");
	//        });

	//        modelBuilder.Entity<EmployeeAssignToDistributor>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeAssignToDistributors).HasConstraintName("FK_EmployeeAssignToDistributor_Company");

	//            entity.HasOne(d => d.Distributor).WithMany(p => p.EmployeeAssignToDistributors).HasConstraintName("FK_EmployeeAssignToDistributor_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EmployeeAssignToDistributors).HasConstraintName("FK_EmployeeAssignToDistributor_SecurityUser");

	//            entity.HasOne(d => d.MasterEmployee).WithMany(p => p.EmployeeAssignToDistributors).HasConstraintName("FK_EmployeeAssignToDistributor_Employee");
	//        });

	//        modelBuilder.Entity<EmployeeEmployeeAssign>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeEmployeeAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_EmployeeAssign_Company");

	//            entity.HasOne(d => d.EmployeeEmployee).WithMany(p => p.EmployeeEmployeeAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_EmployeeAssign_Employee1");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EmployeeEmployeeAssignEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_EmployeeAssign_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.EmployeeEmployeeAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_EmployeeAssign_Location");

	//            entity.HasOne(d => d.User).WithMany(p => p.EmployeeEmployeeAssignUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_EmployeeAssign_SecurityUser1");
	//        });

	//        modelBuilder.Entity<EmployeeGeneratedSalary>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeGeneratedSalaries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_GeneratedSalary_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeGeneratedSalaries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_GeneratedSalary_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EmployeeGeneratedSalaries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_GeneratedSalary_SecurityUser");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.EmployeeGeneratedSalaries).HasConstraintName("FK_Employee_GeneratedSalary_Voucher");
	//        });

	//        modelBuilder.Entity<EmployeeGeneratedSalaryDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Allowance).WithMany(p => p.EmployeeGeneratedSalaryDetails).HasConstraintName("FK_EmployeeGeneratedSalaryDetail_SalaryAllowance");

	//            entity.HasOne(d => d.GeneratedSalary).WithMany(p => p.EmployeeGeneratedSalaryDetails).HasConstraintName("FK_EmployeeGeneratedSalaryDetail_Employee_GeneratedSalary");
	//        });

	//        modelBuilder.Entity<EmployeeGeneratedSalaryPayment>(entity =>
	//        {
	//            entity.Property(e => e.AdjustmentYn).IsFixedLength();
	//            entity.Property(e => e.AdvanceYn).IsFixedLength();

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.EmployeeGeneratedSalaryPayments).HasConstraintName("FK_Employee_GeneratedSalaryPayment_Accounts");

	//            entity.HasOne(d => d.Adjustment).WithMany(p => p.EmployeeGeneratedSalaryPayments).HasConstraintName("FK_Employee_GeneratedSalaryPayment_Adjustment");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.EmployeeGeneratedSalaryPaymentApprovedByNavigations).HasConstraintName("FK_Employee_GeneratedSalaryPayment_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.EmployeeGeneratedSalaryPayments).HasConstraintName("FK_Employee_GeneratedSalaryPayment_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.EmployeeGeneratedSalaryPaymentCancelledByNavigations).HasConstraintName("FK_Employee_GeneratedSalaryPayment_SecurityUser2");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EmployeeGeneratedSalaryPaymentEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_GeneratedSalaryPayment_SecurityUser");

	//            entity.HasOne(d => d.GeneratedSalary).WithMany(p => p.EmployeeGeneratedSalaryPayments).HasConstraintName("FK_Employee_GeneratedSalaryPayment_Employee_GeneratedSalary");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.EmployeeGeneratedSalaryPayments).HasConstraintName("FK_Employee_GeneratedSalaryPayment_Voucher");
	//        });

	//        modelBuilder.Entity<EmployeeLocationAssign>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeLocationAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_LocationAssign_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EmployeeLocationAssignEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_LocationAssign_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.EmployeeLocationAssigns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_LocationAssign_Location");

	//            entity.HasOne(d => d.User).WithMany(p => p.EmployeeLocationAssignUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_LocationAssign_SecurityUser1");
	//        });

	//        modelBuilder.Entity<EventLedger>(entity =>
	//        {
	//            entity.Property(e => e.EventLedgerId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Company).WithMany(p => p.EventLedgers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventLedger_Company");
	//        });

	//        modelBuilder.Entity<EventLedgerDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.EventLedgerDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventLedgerDetail_Accounts");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.EventLedgerDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventLedgerDetail_Buyer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EventLedgerDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventLedgerDetail_SecurityUser");

	//            entity.HasOne(d => d.EventLedger).WithMany(p => p.EventLedgerDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventLedgerDetail_EventLedger");
	//        });

	//        modelBuilder.Entity<EventTask>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.EventTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTask_BiznessEvent");

	//            entity.HasOne(d => d.Company).WithMany(p => p.EventTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTask_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EventTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTask_SecurityUser");
	//        });

	//        modelBuilder.Entity<EventTaskListMonitoring>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.EventTaskListMonitorings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTaskListMonitoring_BiznessEvent");

	//            entity.HasOne(d => d.Company).WithMany(p => p.EventTaskListMonitorings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTaskListMonitoring_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.EventTaskListMonitorings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTaskListMonitoring_SecurityUser");
	//        });

	//        modelBuilder.Entity<EventTaskListMonitoringDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.EventTaskListMonitoring).WithMany(p => p.EventTaskListMonitoringDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTaskListMonitoringDetail_EventTaskListMonitoring");

	//            entity.HasOne(d => d.Task).WithMany(p => p.EventTaskListMonitoringDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EventTaskListMonitoringDetail_EventTask");
	//        });

	//        modelBuilder.Entity<ExportLc>(entity =>
	//        {
	//            entity.HasKey(e => e.ExportLcid).HasName("PK__ExportLC__C42AB57AA6E8E2C3");

	//            entity.Property(e => e.BoetimeLimit).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.DateOfEntry).HasDefaultValueSql("(getdate())");

	//            entity.HasOne(d => d.B2bbuyer).WithMany(p => p.ExportLcB2bbuyers).HasConstraintName("FK__ExportLC__B2BBuy__548312FA");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ExportLcBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLC__BuyerI__538EEEC1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ExportLcs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLC__Compan__5947C817");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ExportLcs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLC__EntryB__575F7FA5");

	//            entity.HasOne(d => d.IssueToBankNavigation).WithMany(p => p.ExportLcIssueToBankNavigations).HasConstraintName("FK__ExportLC__IssueT__566B5B6C");

	//            entity.HasOne(d => d.IssuingBankNavigation).WithMany(p => p.ExportLcIssuingBankNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLC__Issuin__55773733");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ExportLcs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLC__Locati__5A3BEC50");

	//            entity.HasOne(d => d.PortOfDischarge).WithMany(p => p.ExportLcPortOfDischarges).HasConstraintName("FK__ExportLC__PortOf__688A0BA7");

	//            entity.HasOne(d => d.PortOfLoading).WithMany(p => p.ExportLcPortOfLoadings).HasConstraintName("FK__ExportLC__PortOf__6795E76E");
	//        });

	//        modelBuilder.Entity<ExportLcdetail>(entity =>
	//        {
	//            entity.HasKey(e => e.ExportLcdetailId).HasName("PK__ExportLC__940BED61E3BE3BB7");

	//            entity.HasOne(d => d.ExportLc).WithMany(p => p.ExportLcdetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLCD__Expor__5D1858FB");

	//            entity.HasOne(d => d.PinvoiceExportDetail).WithMany(p => p.ExportLcdetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLCD__PInvo__5E0C7D34");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ExportLcdetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLCD__Produ__5F00A16D");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ExportLcdetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__ExportLCD__UnitT__5FF4C5A6");
	//        });

	//        modelBuilder.Entity<Fdrsetup>(entity =>
	//        {
	//            entity.HasOne(d => d.Bank).WithMany(p => p.Fdrsetups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FDRSetup_Bank");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Fdrsetups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FDRSetup_Company");
	//        });

	//        modelBuilder.Entity<FeatureDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.FeatureDetailId).HasName("PK_FeatureValues");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FeatureDetails).HasConstraintName("FK_FeatureValues_Company");

	//            entity.HasOne(d => d.Feature).WithMany(p => p.FeatureDetails).HasConstraintName("FK_FeatureValues_Feature");

	//            entity.HasOne(d => d.FeatureLoadingOptions).WithMany(p => p.FeatureDetails).HasConstraintName("FK_FeatureValues_FeatureLoadingOptions");
	//        });

	//        modelBuilder.Entity<FeatureValue>(entity =>
	//        {
	//            entity.Property(e => e.FeatureValueId).ValueGeneratedNever();

	//            entity.HasOne(d => d.FeatureDetail).WithMany(p => p.FeatureValues).HasConstraintName("FK_FeatureValue_FeatureDetail");

	//            entity.HasOne(d => d.Feature).WithMany(p => p.FeatureValues).HasConstraintName("FK_FeatureValue_Feature");
	//        });

	//        modelBuilder.Entity<FinancialActivity>(entity =>
	//        {
	//            entity.HasKey(e => e.FinancialActivityId).HasName("PK__Financia__549A1E5469FAFBFE");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.FinancialActivities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Financial__Enter__411C0422");
	//        });

	//        modelBuilder.Entity<FinancialSubActivity>(entity =>
	//        {
	//            entity.HasKey(e => e.FinancialSubActivityId).HasName("PK__Financia__631C3CFEA18E2957");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.FinancialSubActivities).HasConstraintName("FK__Financial__Entry__2BEBDD12");

	//            entity.HasOne(d => d.FinancialActivity).WithMany(p => p.FinancialSubActivities).HasConstraintName("FK__Financial__Finan__2AF7B8D9");
	//        });

	//        modelBuilder.Entity<FixedAccountsId>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedAccountsIds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedAccountsId_Company");
	//        });

	//        modelBuilder.Entity<FixedAsset>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedAssetId).HasName("PK__FixedAss__6774B192DBA3524B");

	//            entity.Property(e => e.SalvageValue).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.UsefulLife).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.AccountHeadVoucher).WithMany(p => p.FixedAssetAccountHeadVouchers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__FixedAsse__Accou__309AB83F");

	//            entity.HasOne(d => d.AccumulatedDepreciationHead).WithMany(p => p.FixedAssetAccumulatedDepreciationHeads)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__FixedAsse__Accum__318EDC78");

	//            entity.HasOne(d => d.AssetGroup).WithMany(p => p.FixedAssets).HasConstraintName("FK__FixedAsse__Asset__2CCA275B");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedAssets).HasConstraintName("FK__FixedAsse__Compa__337724EA");

	//            entity.HasOne(d => d.CurrentUser).WithMany(p => p.FixedAssets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__FixedAsse__Curre__2DBE4B94");

	//            entity.HasOne(d => d.Department).WithMany(p => p.FixedAssets).HasConstraintName("FK__FixedAsse__Depar__2FA69406");

	//            entity.HasOne(d => d.DepreciationHead).WithMany(p => p.FixedAssetDepreciationHeads).HasConstraintName("FK__FixedAsse__Depre__49F075EE");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.FixedAssets).HasConstraintName("FK__FixedAsse__Entry__328300B1");

	//            entity.HasOne(d => d.Location).WithMany(p => p.FixedAssets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__FixedAsse__Locat__2EB26FCD");

	//            entity.HasOne(d => d.Product).WithMany(p => p.FixedAssets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__FixedAsse__Produ__2BD60322");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.FixedAssets).HasConstraintName("FK_FixedAsset_VoucherId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplate>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateId).HasName("PK__FixedTas__FC1A94DD1386D709");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplates)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplate_CompanyId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplateDocaccess>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateDocaccessId).HasName("PK__FixedTas__84E7F73C1CB10894");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.FixedTaskTemplateDocaccessAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateDOCAccess_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplateDocaccesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateDOCAccess_CompanyId");

	//            entity.HasOne(d => d.FixedTaskTemplateTask).WithMany(p => p.FixedTaskTemplateDocaccesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateDOCAccess_FixedTaskTemplateTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.FixedTaskTemplateDocaccessUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateDOCAccess_UserId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplateEmail>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateEmailId).HasName("PK__FixedTas__5DD77DFB5AADB380");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.FixedTaskTemplateEmailAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateEmail_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplateEmails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateEmail_CompanyId");

	//            entity.HasOne(d => d.FixedTaskTemplateTask).WithMany(p => p.FixedTaskTemplateEmails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateEmail_FixedTaskTemplateTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.FixedTaskTemplateEmailUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateEmail_UserId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplateNotification>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateNotificationId).HasName("PK__FixedTas__29CEF65C53C5094F");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.FixedTaskTemplateNotificationAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateNotification_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplateNotifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateNotification_CompanyId");

	//            entity.HasOne(d => d.FixedTaskTemplateTask).WithMany(p => p.FixedTaskTemplateNotifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateNotification_FixedTaskTemplateTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.FixedTaskTemplateNotificationUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateNotification_UserId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplateResource>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateResourceId).HasName("PK__FixedTas__F731C267CB5D825E");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplateResources)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateResource_CompanyId");

	//            entity.HasOne(d => d.FixedTaskTemplateTask).WithMany(p => p.FixedTaskTemplateResources)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateResource_FixedTaskTemplateTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.FixedTaskTemplateResources)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateResource_UserId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplateTask>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateTaskId).HasName("PK__FixedTas__2B7492B2E8E3BD26");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplateTasks).HasConstraintName("FK_FixedTaskTemplateTask_CompanyId");

	//            entity.HasOne(d => d.FixedTaskTemplate).WithMany(p => p.FixedTaskTemplateTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateTask_FixedTaskTemplateId");

	//            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_FixedTaskTemplateTask_ParentId");

	//            entity.HasOne(d => d.TaskManager).WithMany(p => p.FixedTaskTemplateTasks).HasConstraintName("FK_FixedTaskTemplateTask_TaskManagerId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplateTaskPredesessor>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateTaskPredesessorId).HasName("PK__FixedTas__EB6214C7D162665E");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplateTaskPredesessors).HasConstraintName("FK_FixedTaskTemplateTaskPredesessor_CompanyId");

	//            entity.HasOne(d => d.FixedTaskTemplate).WithMany(p => p.FixedTaskTemplateTaskPredesessors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateTaskPredesessor_FixedTaskTemplateId");

	//            entity.HasOne(d => d.Predecessor).WithMany(p => p.FixedTaskTemplateTaskPredesessorPredecessors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateTaskPredesessor_PredecessorId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.FixedTaskTemplateTaskPredesessorProjectTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateTaskPredesessor_ProjectTaskId");
	//        });

	//        modelBuilder.Entity<FixedTaskTemplateViewingOption>(entity =>
	//        {
	//            entity.HasKey(e => e.FixedTaskTemplateViewingOptionId).HasName("PK__FixedTas__D9DE0B4953C77159");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.FixedTaskTemplateViewingOptionAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateViewingOption_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.FixedTaskTemplateViewingOptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateViewingOption_CompanyId");

	//            entity.HasOne(d => d.FixedTaskTemplateTask).WithMany(p => p.FixedTaskTemplateViewingOptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateViewingOption_FixedTaskTemplateTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.FixedTaskTemplateViewingOptionUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_FixedTaskTemplateViewingOption_UserId");
	//        });

	//        modelBuilder.Entity<FormSetting>(entity =>
	//        {
	//            entity.HasKey(e => e.FormSettingId).HasName("PK__FormSett__4745B375D2508126");
	//        });

	//        modelBuilder.Entity<FormSettingDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.FormSettingDetailId).HasName("PK__FormSett__12FDFF545826471A");
	//        });

	//        modelBuilder.Entity<GreetingsMessage>(entity =>
	//        {
	//            entity.HasKey(e => e.MessageId).HasName("PK__Greeting__C87C0C9CBAE6B79B");
	//        });

	//        modelBuilder.Entity<Grn>(entity =>
	//        {
	//            entity.HasKey(e => e.Grid).HasName("PK__GRN__5FF951A65DDD567A");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.GrnApprovedByNavigations).HasConstraintName("FK__GRN__ApprovedBy__650E807E");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.Grns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRN__BiznessEven__68DF1162");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.GrnCancelledByNavigations).HasConstraintName("FK__GRN__CancelledBy__6602A4B7");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Grns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRN__CompanyId__66F6C8F0");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.GrnEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRN__EnteredBy__641A5C45");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.Grns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRN__SupplierId__6326380C");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.Grns).HasConstraintName("FK__GRN__VoucherId__67EAED29");
	//        });

	//        modelBuilder.Entity<Grndetail>(entity =>
	//        {
	//            entity.HasKey(e => e.GrndetailId).HasName("PK__GRNDetai__B7FEA6817F999E89");

	//            entity.HasOne(d => d.Gr).WithMany(p => p.Grndetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRNDetail__GRId__6BBB7E0D");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Grndetails).HasConstraintName("FK__GRNDetail__Locat__6E97EAB8");

	//            entity.HasOne(d => d.Product).WithMany(p => p.Grndetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRNDetail__Produ__6CAFA246");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.Grndetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRNDetail__UnitT__6DA3C67F");
	//        });

	//        modelBuilder.Entity<GrndetailSerial>(entity =>
	//        {
	//            entity.HasKey(e => e.GrndetailSerialId).HasName("PK__GRNDetai__A603BFEBAA56FD6E");

	//            entity.HasOne(d => d.Gr).WithMany(p => p.GrndetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRNDetailS__GRId__72687B9C");

	//            entity.HasOne(d => d.Grndetail).WithMany(p => p.GrndetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__GRNDetail__GRNDe__71745763");
	//        });

	//        modelBuilder.Entity<GroupChangesLog>(entity =>
	//        {
	//            entity.HasKey(e => e.GroupChangesLogId).HasName("PK__GroupCha__98E0AB23406DD8D3");
	//        });

	//        modelBuilder.Entity<HelpTextFile>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.HelpTextFiles)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_HelpTextFile_BiznessEvent");

	//            entity.HasOne(d => d.Language).WithMany(p => p.HelpTextFiles)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_HelpTextFile_Language");
	//        });

	//        modelBuilder.Entity<HelpVideoFile>(entity =>
	//        {
	//            entity.HasOne(d => d.Language).WithMany(p => p.HelpVideoFiles).HasConstraintName("FK_HelpVideoFile_Language");
	//        });

	//        modelBuilder.Entity<ImportIn>(entity =>
	//        {
	//            entity.Property(e => e.ImportInId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ImportInApprovedByNavigations).HasConstraintName("FK_ImportIn_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ImportInCancelledByNavigations).HasConstraintName("FK_ImportIn_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ImportIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportIn_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ImportInEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportIn_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ImportInLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportIn_Location");

	//            entity.HasOne(d => d.StockFromNavigation).WithMany(p => p.ImportInStockFromNavigations).HasConstraintName("FK_ImportIn_Location1");
	//        });

	//        modelBuilder.Entity<ImportInDetail>(entity =>
	//        {
	//            entity.Property(e => e.ImportInDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ImportIn).WithMany(p => p.ImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportInDetail_ImportIn");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportInDetail_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportInDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportInDetail_UnitType");
	//        });

	//        modelBuilder.Entity<ImportInDetailSerial>(entity =>
	//        {
	//            entity.Property(e => e.ImportInDetailSerialId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ImportInDetail).WithMany(p => p.ImportInDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportInDetailSerial_ImportInDetail");

	//            entity.HasOne(d => d.ImportIn).WithMany(p => p.ImportInDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ImportInDetailSerial_ImportIn");
	//        });

	//        modelBuilder.Entity<ImportMonitoring>(entity =>
	//        {
	//            entity.HasKey(e => e.ImportMonitoringId).HasName("PK__Import_M__99EA0584DC8D46E5");
	//        });

	//        modelBuilder.Entity<IndentDetailDistributor>(entity =>
	//        {
	//            entity.HasOne(d => d.IndentDistributor).WithMany(p => p.IndentDetailDistributors).HasConstraintName("FK_IndentDetail_Distributor_Indent_Distributor");

	//            entity.HasOne(d => d.ParentProduct).WithMany(p => p.IndentDetailDistributorParentProducts).HasConstraintName("FK_IndentDetail_Distributor_Product1");

	//            entity.HasOne(d => d.ParentUnitType).WithMany(p => p.IndentDetailDistributors).HasConstraintName("FK_IndentDetail_Distributor_UnitType1");

	//            entity.HasOne(d => d.Product).WithMany(p => p.IndentDetailDistributorProducts).HasConstraintName("FK_IndentDetail_Distributor_Product");
	//        });

	//        modelBuilder.Entity<IndentDetailLpurchaseInDistributor>(entity =>
	//        {
	//            entity.HasOne(d => d.Indent).WithMany(p => p.IndentDetailLpurchaseInDistributors).HasConstraintName("FK_IndentDetailLPurchaseIn_Distributor_Indent_Distributor1");

	//            entity.HasOne(d => d.LpurchaseIn).WithMany(p => p.IndentDetailLpurchaseInDistributors).HasConstraintName("FK_IndentDetailLPurchaseIn_Distributor_LPurchaseIn");

	//            entity.HasOne(d => d.Product).WithMany(p => p.IndentDetailLpurchaseInDistributors).HasConstraintName("FK_IndentDetailLPurchaseIn_Distributor_Product1");
	//        });

	//        modelBuilder.Entity<IndentDetailSalesOrderDistributor>(entity =>
	//        {
	//            entity.HasOne(d => d.Indent).WithMany(p => p.IndentDetailSalesOrderDistributors).HasConstraintName("FK_IndentDetailSalesOrder_Distributor_Indent_Distributor");

	//            entity.HasOne(d => d.Product).WithMany(p => p.IndentDetailSalesOrderDistributors).HasConstraintName("FK_IndentDetailSalesOrder_Distributor_Product");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.IndentDetailSalesOrderDistributors).HasConstraintName("FK_IndentDetailSalesOrder_Distributor_IndentDetailSalesOrder_Distributor");
	//        });

	//        modelBuilder.Entity<IndentDistributor>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.IndentDistributors).HasConstraintName("FK_Indent_Distributor_BiznessEventType");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.IndentDistributors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Indent_Distributor_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.IndentDistributorCancelledByNavigations).HasConstraintName("FK_Indent_Distributor_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.IndentDistributorCompanies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Indent_Distributor_Company");

	//            entity.HasOne(d => d.DeliveryFromNavigation).WithMany(p => p.IndentDistributorDeliveryFromNavigations).HasConstraintName("FK_Indent_Distributor_Location1");

	//            entity.HasOne(d => d.IndentByNavigation).WithMany(p => p.IndentDistributorIndentByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Indent_Distributor_SecurityUser");

	//            entity.HasOne(d => d.IndentFromNavigation).WithMany(p => p.IndentDistributorIndentFromNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Indent_Distributor_Company1");

	//            entity.HasOne(d => d.IndentRequestedByNavigation).WithMany(p => p.IndentDistributors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Indent_Distributor_Employee");

	//            entity.HasOne(d => d.IndentToNavigation).WithMany(p => p.IndentDistributorIndentToNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Indent_Distributor_Company2");

	//            entity.HasOne(d => d.Location).WithMany(p => p.IndentDistributorLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Indent_Distributor_Location");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.IndentDistributors).HasConstraintName("FK_Indent_Distributor_PaymentMode");

	//            entity.HasOne(d => d.PaymentTerm).WithMany(p => p.IndentDistributors).HasConstraintName("FK_Indent_Distributor_PaymentTerm");

	//            entity.HasOne(d => d.Project).WithMany(p => p.IndentDistributors).HasConstraintName("FK_Indent_Distributor_Project");
	//        });

	//        modelBuilder.Entity<IndentNo>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.IndentNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_IndentNo_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.IndentNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_IndentNo_Country");

	//            entity.HasOne(d => d.Location).WithMany(p => p.IndentNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_IndentNo_Location");
	//        });

	//        modelBuilder.Entity<InvoiceNo>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.InvoiceNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_InvoiceNo_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.InvoiceNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_InvoiceNo_Country");

	//            entity.HasOne(d => d.Location).WithMany(p => p.InvoiceNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_InvoiceNo_Location");
	//        });

	//        modelBuilder.Entity<InvoiceTemplate>(entity =>
	//        {
	//            entity.HasKey(e => e.InvoiceTemplateId).HasName("PK__InvoiceT__4110261252A7B812");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.InvoiceTemplates).HasConstraintName("FK__InvoiceTe__Buyer__7AFDC19D");

	//            entity.HasOne(d => d.BuyerLedgerGroup).WithMany(p => p.InvoiceTemplates).HasConstraintName("FK__InvoiceTe__Buyer__179A004B");
	//        });

	//        modelBuilder.Entity<Language>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Languages).HasConstraintName("FK_Language_SecurityUser");
	//        });

	//        modelBuilder.Entity<LedgerCombinedStock>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.LedgerCombinedStocks).HasConstraintName("FK_LedgerCombinedStock_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.LedgerCombinedStocks).HasConstraintName("FK_LedgerCombinedStock_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.LedgerCombinedStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LedgerCombinedStock_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.LedgerCombinedStocks).HasConstraintName("FK_LedgerCombinedStock_UnitType");
	//        });

	//        modelBuilder.Entity<Level>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Levels)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Level_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Levels).HasConstraintName("FK_Level_SecurityUser");
	//        });

	//        modelBuilder.Entity<Limstock>(entity =>
	//        {
	//            entity.Property(e => e.LimstockId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.Limstocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LIMStock_BiznessEventType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Limstocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LIMStock_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Limstocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LIMStock_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Limstocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LIMStock_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.Limstocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LIMStock_Product");

	//            entity.HasOne(d => d.ProjectNavigation).WithMany(p => p.Limstocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LIMStock_Project");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.Limstocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LIMStock_UnitType");
	//        });

	//        modelBuilder.Entity<Location>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Locations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Location_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Locations).HasConstraintName("FK_Location_SecurityUser");

	//            entity.HasOne(d => d.ParentLocationNavigation).WithMany(p => p.InverseParentLocationNavigation).HasConstraintName("FK_Location_Location");
	//        });

	//        modelBuilder.Entity<LpurchaseIn>(entity =>
	//        {
	//            entity.Property(e => e.LpurhcaseId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.PurchaseDiscount).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.TotalSd).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.TotalTax).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.TotalVat).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.LpurchaseInApprovedByNavigations).HasConstraintName("FK_LPurchaseIn_SecurityUser3");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.LpurchaseIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseIn_BiznessEventType");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.LpurchaseInCancelledByNavigations).HasConstraintName("FK_LPurchaseIn_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.LpurchaseIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseIn_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.LpurchaseInEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseIn_SecurityUser");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.LpurchaseIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseIn_Supplier");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.LpurchaseIns).HasConstraintName("FK_LPurchaseIn_Voucher");
	//        });

	//        modelBuilder.Entity<LpurchaseInAdditional>(entity =>
	//        {
	//            entity.HasOne(d => d.Agent).WithMany(p => p.LpurchaseInAdditionalAgents).HasConstraintName("FK_LPurchaseIn_Additional_AllCompany");

	//            entity.HasOne(d => d.Bearer).WithMany(p => p.LpurchaseInAdditionals).HasConstraintName("FK_LPurchaseIn_Additional_Bearer");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.LpurchaseInAdditionals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseIn_Additional_SecurityUser");

	//            entity.HasOne(d => d.Importer).WithMany(p => p.LpurchaseInAdditionalImporters).HasConstraintName("FK_LPurchaseIn_Additional_Importer");

	//            entity.HasOne(d => d.Lpurchase).WithMany(p => p.LpurchaseInAdditionals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseIn_Additional_LPurchaseIn");
	//        });

	//        modelBuilder.Entity<LpurchaseInDetail>(entity =>
	//        {
	//            entity.Property(e => e.LpurchaseInDetailId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.LpurchaseId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Gr).WithMany(p => p.LpurchaseInDetails).HasConstraintName("FK__LPurchaseI__GRId__21236A85");

	//            entity.HasOne(d => d.Location).WithMany(p => p.LpurchaseInDetails).HasConstraintName("FK_LPurchaseInDetail_Location");

	//            entity.HasOne(d => d.Lpurchase).WithMany(p => p.LpurchaseInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInDetail_LPurchaseIn");

	//            entity.HasOne(d => d.Product).WithMany(p => p.LpurchaseInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.LpurchaseInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInDetail_UnitType");
	//        });

	//        modelBuilder.Entity<LpurchaseInDetailAdditionalCost>(entity =>
	//        {
	//            entity.HasOne(d => d.PurchaseAdditionalCost).WithMany(p => p.LpurchaseInDetailAdditionalCosts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInDetail_AdditionalCost_PurchaseAdditionalCost");
	//        });

	//        modelBuilder.Entity<LpurchaseInDetailSerial>(entity =>
	//        {
	//            entity.Property(e => e.LpurchaseInDetailSerialId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.LpurchaseInDetail).WithMany(p => p.LpurchaseInDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LpurchaseInDetailSerial_LPurchaseInDetail");

	//            entity.HasOne(d => d.LpurchaseIn).WithMany(p => p.LpurchaseInDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LpurchaseInDetailSerial_LPurchaseIn");
	//        });

	//        modelBuilder.Entity<LpurchaseInDetailTax>(entity =>
	//        {
	//            entity.Property(e => e.LpurchaseInDetailTaxId).ValueGeneratedNever();

	//            entity.HasOne(d => d.LpurchaseInDetail).WithMany(p => p.LpurchaseInDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInDetail_Tax_LPurchaseInDetail");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.LpurchaseInDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInDetail_Tax_Tax");
	//        });

	//        modelBuilder.Entity<LpurchaseInNo>(entity =>
	//        {
	//            entity.Property(e => e.Year).IsFixedLength();

	//            entity.HasOne(d => d.Company).WithMany(p => p.LpurchaseInNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInNo_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.LpurchaseInNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LPurchaseInNo_Location");
	//        });

	//        modelBuilder.Entity<Misscorecard>(entity =>
	//        {
	//            entity.HasKey(e => e.MisscoreCardId).HasName("PK__misscore__49DBEF59E98A40D5");
	//        });

	//        modelBuilder.Entity<Misscorecarddetail>(entity =>
	//        {
	//            entity.HasKey(e => e.MisscoreCardDetailId).HasName("PK__misscore__331586190FDD5E69");
	//        });

	//        modelBuilder.Entity<MisscorecarddetailOld>(entity =>
	//        {
	//            entity.HasKey(e => e.MisscoreCardDetailId).HasName("PK__misscore__331586198435EB4C");
	//        });

	//        modelBuilder.Entity<Misscorecarditem>(entity =>
	//        {
	//            entity.HasKey(e => e.MisscoreCardItemId).HasName("PK__misscore__3C5113E443EADDC9");
	//        });

	//        modelBuilder.Entity<Misscorecarduser>(entity =>
	//        {
	//            entity.HasKey(e => e.MisscoreCardUserId).HasName("PK__misscore__3B2534076E44D1E6");
	//        });

	//        modelBuilder.Entity<MisuserPermission>(entity =>
	//        {
	//            entity.HasKey(e => e.Id).HasName("PK__misuser___3214EC07F503517D");
	//        });

	//        modelBuilder.Entity<MobileBanner>(entity =>
	//        {
	//            entity.HasKey(e => e.BannerId).HasName("PK__Mobile_B__32E86AD1B6F5C80A");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileBanners).HasConstraintName("FK_Mobile_Banners_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.MobileBanners).HasConstraintName("FK_Mobile_Banners_EntryBy");
	//        });

	//        modelBuilder.Entity<MobileCustomerGroupPointsLevel>(entity =>
	//        {
	//            entity.HasKey(e => e.CustomerGroupPointsLevelId).HasName("PK__Mobile_C__6CFB6AFE300F2565");

	//            entity.HasOne(d => d.BuyerGroup).WithMany(p => p.MobileCustomerGroupPointsLevels)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_CustomerGroupPointsLevel_BuyerGroupId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileCustomerGroupPointsLevels)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_CustomerGroupPointsLevel_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.MobileCustomerGroupPointsLevels)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_CustomerGroupPointsLevel_EntryBy");
	//        });

	//        modelBuilder.Entity<MobileDberrorLog>(entity =>
	//        {
	//            entity.HasKey(e => e.DberrorLogId).HasName("PK__Mobile_D__C9CCE72F8256D1D1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileDberrorLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_DBErrorLog_CompanyId");
	//        });

	//        modelBuilder.Entity<MobileMyList>(entity =>
	//        {
	//            entity.HasKey(e => e.MyListId).HasName("PK__Mobile_M__CD3E1B38D4964267");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.MobileMyLists)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_MyList_BuyerId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileMyLists)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_MyList_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.MobileMyLists)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_MyList_EntryBy");

	//            entity.HasOne(d => d.Product).WithMany(p => p.MobileMyLists)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_MyList_ProductId");
	//        });

	//        modelBuilder.Entity<MobileNotification>(entity =>
	//        {
	//            entity.HasKey(e => e.NotificationId).HasName("PK__Mobile_N__20CF2E12EAF1CB43");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileNotifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_Notification_CompanyId");

	//            entity.HasOne(d => d.FromUser).WithMany(p => p.MobileNotificationFromUsers).HasConstraintName("FK_Mobile_Notification_FromUserId");

	//            entity.HasOne(d => d.ToUser).WithMany(p => p.MobileNotificationToUsers).HasConstraintName("FK_Mobile_Notification_ToUserId");
	//        });

	//        modelBuilder.Entity<MobileSalesOrderReview>(entity =>
	//        {
	//            entity.HasKey(e => e.MobileSalesOrderReviewId).HasName("PK__Mobile_S__7879851B3EABA6AF");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileSalesOrderReviews)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_SalesOrderReview_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.MobileSalesOrderReviews)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_SalesOrderReview_EntryBy");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.MobileSalesOrderReviews)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_SalesOrderReview_SalesOrderId");
	//        });

	//        modelBuilder.Entity<MobileSendInvite>(entity =>
	//        {
	//            entity.HasKey(e => e.MobileSendInviteId).HasName("PK__Mobile_S__7E740CC4D7A06E55");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.MobileSendInvites)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_SendInvite_BuyerId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileSendInvites)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_SendInvite_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.MobileSendInvites)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Mobile_SendInvite_EntryBy");
	//        });

	//        modelBuilder.Entity<MobileWallet>(entity =>
	//        {
	//            entity.HasKey(e => e.MobileWalletId).HasName("PK__MobileWa__5EB0DA565980757F");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileWallets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MobileWal__Compa__7CFBE3FF");

	//            entity.HasOne(d => d.Location).WithMany(p => p.MobileWallets)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MobileWal__Locat__7DF00838");
	//        });

	//        modelBuilder.Entity<MobileWalletCommission>(entity =>
	//        {
	//            entity.HasKey(e => e.CommissionId).HasName("PK__MobileWa__6C2C8F0C2C7A6849");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileWalletCommissions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MobileWal__Compa__7EE42C71");

	//            entity.HasOne(d => d.Location).WithMany(p => p.MobileWalletCommissions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MobileWal__Locat__7FD850AA");
	//        });

	//        modelBuilder.Entity<MobileWalletLocationWiseOb>(entity =>
	//        {
	//            entity.HasKey(e => e.MobileWalletLocationWiseObid).HasName("PK__MobileWa__F2295782C2FD4823");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileWalletLocationWiseObs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MobileWal__Compa__00CC74E3");
	//        });

	//        modelBuilder.Entity<MobileWalletTransaction>(entity =>
	//        {
	//            entity.HasKey(e => e.MobileWalletTransactionid).HasName("PK__MobileWa__64AE6A854CEA4BA8");

	//            entity.HasOne(d => d.CanceledByNavigation).WithMany(p => p.MobileWalletTransactionCanceledByNavigations).HasConstraintName("FK__MobileWal__Cance__03A8E18E");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MobileWalletTransactions).HasConstraintName("FK__MobileWal__Compa__6BD157FD");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.MobileWalletTransactionEnteredByNavigations).HasConstraintName("FK__MobileWal__Enter__69E90F8B");

	//            entity.HasOne(d => d.Location).WithMany(p => p.MobileWalletTransactions).HasConstraintName("FK__MobileWal__Locat__6ADD33C4");

	//            entity.HasOne(d => d.Mfsmode).WithMany(p => p.MobileWalletTransactions).HasConstraintName("FK__MobileWal__MFSMo__01C0991C");

	//            entity.HasOne(d => d.Project).WithMany(p => p.MobileWalletTransactions).HasConstraintName("FK__MobileWal__Proje__02B4BD55");

	//            entity.HasOne(d => d.Wallet).WithMany(p => p.MobileWalletTransactions).HasConstraintName("FK__MobileWal__Walle__68F4EB52");
	//        });

	//        modelBuilder.Entity<MultiLanguageCaption>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.MultiLanguageCaptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_MultiLanguageCaption_Company");

	//            entity.HasOne(d => d.Control).WithMany(p => p.MultiLanguageCaptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_MultiLanguageCaption_Control");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.MultiLanguageCaptions).HasConstraintName("FK_MultiLanguageCaption_SecurityUser");

	//            entity.HasOne(d => d.Language).WithMany(p => p.MultiLanguageCaptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_MultiLanguageCaption_Language");
	//        });

	//        modelBuilder.Entity<MultiLevelApproval>(entity =>
	//        {
	//            entity.HasKey(e => e.MultiLevelApprovalId).HasName("PK__MultiLev__7682794EE6DC2470");

	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.MultiLevelApprovals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Bizne__39BA0E25");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MultiLevelApprovals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Compa__3AAE325E");
	//        });

	//        modelBuilder.Entity<MultiLevelApprovalConfig>(entity =>
	//        {
	//            entity.HasKey(e => e.MultiLevelApprovalConfigId).HasName("PK__MultiLev__8A750F0957EEEBD2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MultiLevelApprovalConfigs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Compa__2E485B79");

	//            entity.HasOne(d => d.MultiLevelApprovalMatrix).WithMany(p => p.MultiLevelApprovalConfigs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Multi__2D543740");
	//        });

	//        modelBuilder.Entity<MultiLevelApprovalConfigDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.MultiLevelApprovalConfigDetailId).HasName("PK__MultiLev__645E0136A690A5F2");

	//            entity.HasOne(d => d.MultiLevelApprovalConfig).WithMany(p => p.MultiLevelApprovalConfigDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Multi__3124C824");
	//        });

	//        modelBuilder.Entity<MultiLevelApprovalMatrix>(entity =>
	//        {
	//            entity.HasKey(e => e.MultiLevelApprovalMatrixId).HasName("PK__MultiLev__F6CB629CA4112555");

	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.MultiLevelApprovalMatrices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Bizne__2983A65C");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MultiLevelApprovalMatrices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Compa__2A77CA95");
	//        });

	//        modelBuilder.Entity<MultiLevelApprovalMatrixInitiator>(entity =>
	//        {
	//            entity.HasKey(e => e.MultiLevelApprovalMatrixInitiatorId).HasName("PK__MultiLev__6E0656C706C57335");

	//            entity.HasOne(d => d.MultiLevelApprovalMatrix).WithMany(p => p.MultiLevelApprovalMatrixInitiators)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Multi__340134CF");
	//        });

	//        modelBuilder.Entity<MultiLevelApprovalMatrixProductGroup>(entity =>
	//        {
	//            entity.HasKey(e => e.MultiLevelApprovalMatrixProductGroupId).HasName("PK__MultiLev__85908ECE2D71E38E");

	//            entity.HasOne(d => d.MultiLevelApprovalMatrix).WithMany(p => p.MultiLevelApprovalMatrixProductGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__MultiLeve__Multi__36DDA17A");
	//        });

	//        modelBuilder.Entity<MultipleVoucherMatching>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEventTypeDetail).WithMany(p => p.MultipleVoucherMatchings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_MultipleVoucherMatching_BiznessEventTypeDetail");

	//            entity.HasOne(d => d.Company).WithMany(p => p.MultipleVoucherMatchings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_MultipleVoucherMatching_Company");

	//            entity.HasOne(d => d.VoucherMatching).WithMany(p => p.MultipleVoucherMatchings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_MultipleVoucherMatching_VoucherMatching");
	//        });

	//        modelBuilder.Entity<Notification>(entity =>
	//        {
	//            entity.Property(e => e.Type).HasComment("Error, Promt,Confirmation,Validation");
	//        });

	//        modelBuilder.Entity<NotificationConfiguration>(entity =>
	//        {
	//            entity.HasKey(e => e.NotificationConfigurationId).HasName("PK__Notifica__DCF2858E640EB835");

	//            entity.HasOne(d => d.Company).WithMany(p => p.NotificationConfigurations).HasConstraintName("FK_NotificationConfiguration_CompanyId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.NotificationConfigurations).HasConstraintName("FK_NotificationConfiguration_EnteredBy");
	//        });

	//        modelBuilder.Entity<NotificationLog>(entity =>
	//        {
	//            entity.HasKey(e => e.NotificationLogId).HasName("PK__Notifica__DD349412ACA76F15");

	//            entity.HasOne(d => d.Company).WithMany(p => p.NotificationLogs).HasConstraintName("FK_NotificationLog_CompanyId");

	//            entity.HasOne(d => d.NotificationConfiguration).WithMany(p => p.NotificationLogs).HasConstraintName("FK_NotificationLog_NotificationConfigurationId");
	//        });

	//        modelBuilder.Entity<NotificationMode>(entity =>
	//        {
	//            entity.HasKey(e => e.NotificationModeId).HasName("PK__Notifica__78599B3FD874706E");
	//        });

	//        modelBuilder.Entity<NotificationReceiver>(entity =>
	//        {
	//            entity.HasKey(e => e.NotificationReceiverId).HasName("PK__Notifica__89034325E4CD1DCC");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.NotificationReceivers).HasConstraintName("FK_NotificationReceiver_EnteredBy");

	//            entity.HasOne(d => d.Notification).WithMany(p => p.NotificationReceivers).HasConstraintName("FK_NotificationReceiver_NotificationId");
	//        });

	//        modelBuilder.Entity<NotificationSchedule>(entity =>
	//        {
	//            entity.HasKey(e => e.NotificationScheduleId).HasName("PK__Notifica__220D38CEBA938F08");

	//            entity.HasOne(d => d.Notification).WithMany(p => p.NotificationSchedules).HasConstraintName("FK_NotificationSchedule_NotificationId");
	//        });

	//        modelBuilder.Entity<OmsConfiguration>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.OmsConfigurations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_OMS_Configuration_Company");
	//        });

	//        modelBuilder.Entity<OpeningProductSerial>(entity =>
	//        {
	//            entity.Property(e => e.OpeningProductSerialId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.StockInType).HasComment("Purchase=P,Import=I,SalesReturn=R,Adjustment=A,Transfer=T");

	//            entity.HasOne(d => d.Company).WithMany(p => p.OpeningProductSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_OpeningProductSerial_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.OpeningProductSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_OpeningProductSerial_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.OpeningProductSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_OpeningProductSerial_Product");
	//        });

	//        modelBuilder.Entity<Payment>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PaymentApprovedByNavigations).HasConstraintName("FK_Payment_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PaymentCancelledByNavigations).HasConstraintName("FK_Payment_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Payments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Payment_Company");

	//            entity.HasOne(d => d.DepositedBank).WithMany(p => p.Payments).HasConstraintName("FK_Payment_Bank");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Payments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Payment_Location");

	//            entity.HasOne(d => d.PaymentByNavigation).WithMany(p => p.Payments).HasConstraintName("FK_Payment_Employee");

	//            entity.HasOne(d => d.PaymentRequisition).WithMany(p => p.Payments).HasConstraintName("FK__Payment__Payment__6E0DDAD3");

	//            entity.HasOne(d => d.Project).WithMany(p => p.Payments).HasConstraintName("FK_Payment_Project");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.Payments).HasConstraintName("FK_Payment_SalesOrder");

	//            entity.HasOne(d => d.ServiceCall).WithMany(p => p.Payments).HasConstraintName("FK_Payment_Service_Call");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.Payments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Payment_Supplier");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.Payments).HasConstraintName("FK_Payment_Voucher");
	//        });

	//        modelBuilder.Entity<PaymentAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.PaymentAttachmentId).HasName("PK__Payment___690703F39A34902B");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PaymentAttachments).HasConstraintName("FK_Payment_Attachment_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PaymentAttachments).HasConstraintName("FK_Payment_Attachment_EntryBy");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PaymentAttachments).HasConstraintName("FK_Payment_Attachment_LocationId");

	//            entity.HasOne(d => d.Payment).WithMany(p => p.PaymentAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Payment_Attachment_PaymentId");
	//        });

	//        modelBuilder.Entity<PaymentIndent>(entity =>
	//        {
	//            entity.Property(e => e.PaymentIndentId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Indent).WithMany(p => p.PaymentIndents)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Payment_Indent_Indent_Distributor");

	//            entity.HasOne(d => d.Payment).WithMany(p => p.PaymentIndents)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Payment_Indent_Payment");
	//        });

	//        modelBuilder.Entity<PaymentMode>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.PaymentModes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PaymentMode_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PaymentModes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PaymentMode_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PaymentModes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PaymentMode_Location");
	//        });

	//        modelBuilder.Entity<PaymentPurchase>(entity =>
	//        {
	//            entity.Property(e => e.PaymentPurchaseId).ValueGeneratedNever();
	//        });

	//        modelBuilder.Entity<PaymentRequisition>(entity =>
	//        {
	//            entity.HasKey(e => e.PaymentRequisitionId).HasName("PK__PaymentR__AF560DA5A0293F8F");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PaymentRequisitionApprovedByNavigations).HasConstraintName("FK__PaymentRe__Appro__666CB90B");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PaymentRequisitionCancelledByNavigations).HasConstraintName("FK__PaymentRe__Cance__6760DD44");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PaymentRequisitionEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__PaymentRe__Entry__657894D2");

	//            entity.HasOne(d => d.RequestedByNavigation).WithMany(p => p.PaymentRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__PaymentRe__Reque__629C2827");

	//            entity.HasOne(d => d.RequestedDeptToNavigation).WithMany(p => p.PaymentRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__PaymentRe__Reque__63904C60");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.PaymentRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__PaymentRe__Suppl__64847099");
	//        });

	//        modelBuilder.Entity<PaymentRequisitionDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.PaymentRequisitionDetailId).HasName("PK__PaymentR__F9508FDFCA13640A");

	//            entity.HasOne(d => d.PaymentRequisition).WithMany(p => p.PaymentRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__PaymentRe__Payme__6A3D49EF");
	//        });

	//        modelBuilder.Entity<PaymentTax>(entity =>
	//        {
	//            entity.HasKey(e => e.PaymentTaxId).HasName("PK__Payment___B950D421F3A51DCD");

	//            entity.HasOne(d => d.Payment).WithMany(p => p.PaymentTaxes).HasConstraintName("FK__Payment_T__Payme__0A40052D");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.PaymentTaxes).HasConstraintName("FK__Payment_T__TaxId__0B342966");
	//        });

	//        modelBuilder.Entity<PaymentTerm>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.PaymentTerms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PaymentTerm_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PaymentTerms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PaymentTerm_SecurityUser");
	//        });

	//        modelBuilder.Entity<PdtBatch>(entity =>
	//        {
	//            entity.HasKey(e => e.BatchId).HasName("PK__PDT_Batc__5D55CE5811EBF6B9");
	//        });

	//        modelBuilder.Entity<PdtBatchDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.BatchDetailId).HasName("PK__PDT_Batc__B851B70CF9609A52");

	//            entity.HasOne(d => d.Batch).WithMany(p => p.PdtBatchDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PDT_BatchDetail_BatchId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PdtBatchDetails).HasConstraintName("FK__PDT_Batch__Entry__704B2900");
	//        });

	//        modelBuilder.Entity<PdtJobOrder>(entity =>
	//        {
	//            entity.Property(e => e.JobOrderId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PdtJobOrderApprovedByNavigations).HasConstraintName("FK_PDT_JobOrder_SecurityUser");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PdtJobOrderCancelledByNavigations).HasConstraintName("FK_PDT_JobOrder_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PdtJobOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PDT_JobOrder_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PdtJobOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PDT_JobOrder_Location");

	//            entity.HasOne(d => d.SecurityUserNavigation).WithMany(p => p.PdtJobOrderSecurityUserNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PDT_JobOrder_SecurityUser1");
	//        });

	//        modelBuilder.Entity<PdtJobOrderDetail>(entity =>
	//        {
	//            entity.Property(e => e.JobOrderDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PdtJobOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PDT_JobOrderDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PdtJobOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PDT_JobOrderDetail_UnitType");
	//        });

	//        modelBuilder.Entity<PdtProductionRatioInputMaterialDetailTax>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductionRatioInputMaterialDetailTaxId).HasName("PK__PDT_Prod__B6CD8C266E76F7D9");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.PdtProductionRatioInputMaterialDetailTaxes).HasConstraintName("FK_SalesOrderDetail_Tax_SecurityUser");
	//        });

	//        modelBuilder.Entity<PermanentJourneyPlanner>(entity =>
	//        {
	//            entity.HasOne(d => d.Area).WithMany(p => p.PermanentJourneyPlanners)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PermanentJourneyPlanner_Area");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PermanentJourneyPlanners)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PermanentJourneyPlanner_Company");

	//            entity.HasOne(d => d.Distributor).WithMany(p => p.PermanentJourneyPlanners)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PermanentJourneyPlanner_Buyer");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.PermanentJourneyPlanners)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PermanentJourneyPlanner_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PermanentJourneyPlanners).HasConstraintName("FK_PermanentJourneyPlanner_SecurityUser");
	//        });

	//        modelBuilder.Entity<Pinvoice>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PinvoiceApprovedByNavigations).HasConstraintName("FK_PInvoice_SecurityUser");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PinvoiceCancelledByNavigations).HasConstraintName("FK_PInvoice_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Pinvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PInvoice_Company");

	//            entity.HasOne(d => d.Lcsupplier).WithMany(p => p.PinvoiceLcsuppliers).HasConstraintName("FK_PInvoice_Supplier1");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Pinvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PInvoice_Location");

	//            entity.HasOne(d => d.OriginalPinvoice).WithMany(p => p.InverseOriginalPinvoice).HasConstraintName("FK_PInvoice_PInvoice");

	//            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.Pinvoices).HasConstraintName("FK_PInvoice_PurchaseOrder");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.Pinvoices).HasConstraintName("FK_SalesOrder_SalesOrderId1");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.PinvoiceSuppliers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PInvoice_Supplier");
	//        });

	//        modelBuilder.Entity<PinvoiceDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.PackgingUnitType).WithMany(p => p.PinvoiceDetailPackgingUnitTypes).HasConstraintName("FK_PInvoiceDetail_UnitType1");

	//            entity.HasOne(d => d.Pinvoice).WithMany(p => p.PinvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PInvoiceDetail_PInvoice");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PinvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PInvoiceDetail_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PinvoiceDetailUnitTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PInvoiceDetail_UnitType");
	//        });

	//        modelBuilder.Entity<PinvoiceDetailDuty>(entity =>
	//        {
	//            entity.Property(e => e.DevSercharge).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.GlobalTax).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.ImportDuty).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.LicenseFee).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.PdtTotaDuty).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.PsiservCharge).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.RegulatoryDuty).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.SupDuty).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.ValueRatio).HasDefaultValueSql("((0))");
	//        });

	//        modelBuilder.Entity<PinvoiceExport>(entity =>
	//        {
	//            entity.Property(e => e.PartialShipment).IsFixedLength();
	//            entity.Property(e => e.Psi).IsFixedLength();

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PinvoiceExportApprovedByNavigations).HasConstraintName("FK_ApprovedBy_SecurityUser");

	//            entity.HasOne(d => d.B2bBuyer).WithMany(p => p.PinvoiceExportB2bBuyers).HasConstraintName("FK_B2bBuyerId_Buyer");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.PinvoiceExports)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeId_BiznessEventType");

	//            entity.HasOne(d => d.BiznessEventTypeNavigation).WithMany(p => p.PinvoiceExports)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BiznessEventTypeId_PInvoiceExport");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.PinvoiceExportBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_BuyerId_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PinvoiceExportCancelledByNavigations).HasConstraintName("FK_CancelledBy_SecurityUser");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PinvoiceExports)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_CompanyId_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.PinvoiceExports)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Employee_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PinvoiceExportEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_EntryBy_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PinvoiceExports)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_LocationId_Location");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.PinvoiceExports).HasConstraintName("FK_PaymentModeId_PaymentMode");

	//            entity.HasOne(d => d.PortOfDischarge).WithMany(p => p.PinvoiceExportPortOfDischarges).HasConstraintName("FK_PortOfDischargeId_PortInformation");

	//            entity.HasOne(d => d.PortOfLoading).WithMany(p => p.PinvoiceExportPortOfLoadings).HasConstraintName("FK_PortOfLoadingId_PortInformation");
	//        });

	//        modelBuilder.Entity<PinvoiceExportAdditional>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PinvoiceExportAdditionals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_SecurityUserId");

	//            entity.HasOne(d => d.PinvoiceExport).WithMany(p => p.PinvoiceExportAdditionals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PInvoiceExport_PInvoiceExportId");
	//        });

	//        modelBuilder.Entity<PinvoiceExportDetail>(entity =>
	//        {
	//            entity.Property(e => e.SecondaryPrice).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.PinvoiceExport).WithMany(p => p.PinvoiceExportDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("fk_PInvoiceExportId");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PinvoiceExportDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductId_Product");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.PinvoiceExportDetails).HasConstraintName("fk_SalesOrderId");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PinvoiceExportDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_UnitTypeId_UnitType");
	//        });

	//        modelBuilder.Entity<Point>(entity =>
	//        {
	//            entity.HasKey(e => e.PointsId).HasName("PK__Points__C439D8524FF4197B");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.Points)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Points_BuyerId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Points)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Points_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Points)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Points_EntryBy");
	//        });

	//        modelBuilder.Entity<Pop>(entity =>
	//        {
	//            entity.HasKey(e => e.PopId).HasName("PK__Pop__679B09B8DFB81257");

	//            entity.HasOne(d => d.Area).WithMany(p => p.Pops)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Pop__AreaId__46F40DB2");

	//            entity.HasOne(d => d.Tower).WithMany(p => p.Pops)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Pop__TowerId__45FFE979");
	//        });

	//        modelBuilder.Entity<PortInformation>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.PortInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PortInformation_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PortInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PortInformation_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PortInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PortInformation_Location");

	//            entity.HasOne(d => d.PortCountry).WithMany(p => p.PortInformations).HasConstraintName("FK_PortInformation_Country");
	//        });

	//        modelBuilder.Entity<PostedTransaction>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.PostedTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PostedTransaction_Accounts");

	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.PostedTransactions).HasConstraintName("FK_PostedTransaction_BiznessEvent");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.PostedTransactions).HasConstraintName("FK_PostedTransaction_BiznessEventType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PostedTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PostedTransaction_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.PostedTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PostedTransaction_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PostedTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PostedTransaction_Location");

	//            entity.HasOne(d => d.Subevent).WithMany(p => p.PostedTransactions).HasConstraintName("FK_PostedTransaction_BiznessEventDetailSubEvent");

	//            entity.HasOne(d => d.VoucherDetail).WithMany(p => p.PostedTransactions).HasConstraintName("FK_PostedTransaction_VoucherDetail");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.PostedTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PostedTransaction_Voucher");
	//        });

	//        modelBuilder.Entity<PpmBenefit>(entity =>
	//        {
	//            entity.Property(e => e.AmtPer).IsFixedLength();

	//            entity.HasOne(d => d.BenefitType).WithMany(p => p.PpmBenefits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_Benefit_PPM_BenefitType");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.PpmBenefits).HasConstraintName("FK_PPM_Benefit_DiscountType");

	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmBenefits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_Benefit_PPM_Package");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PpmBenefits).HasConstraintName("FK_PPM_Benefit_UnitType");
	//        });

	//        modelBuilder.Entity<PpmBenefitFreeProduct>(entity =>
	//        {
	//            entity.HasOne(d => d.Ppmbenefit).WithMany(p => p.PpmBenefitFreeProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitFreeProduct_PPM_Benefit");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PpmBenefitFreeProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitFreeProduct_Product");
	//        });

	//        modelBuilder.Entity<PpmBenefitIncurred>(entity =>
	//        {
	//            entity.Property(e => e.IncurredStatus).HasDefaultValueSql("('N')");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.PpmBenefitIncurreds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitIncurred_Buyer");

	//            entity.HasOne(d => d.IncurredOnInvoiceNoNavigation).WithMany(p => p.PpmBenefitIncurredIncurredOnInvoiceNoNavigations).HasConstraintName("FK_PPM_BenefitIncurred_SalesInvoice1");

	//            entity.HasOne(d => d.IncurredOnSalesOrderNoNavigation).WithMany(p => p.PpmBenefitIncurredIncurredOnSalesOrderNoNavigations).HasConstraintName("FK_PPM_BenefitIncurred_SalesOrder2");

	//            entity.HasOne(d => d.Indent).WithMany(p => p.PpmBenefitIncurreds).HasConstraintName("FK_PPM_BenefitIncurred_Indent_Distributor");

	//            entity.HasOne(d => d.Invoice).WithMany(p => p.PpmBenefitIncurredInvoices).HasConstraintName("FK_PPM_BenefitIncurred_SalesInvoice");

	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmBenefitIncurreds)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitIncurred_PPM_Package");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.PpmBenefitIncurredSalesOrders).HasConstraintName("FK_PPM_BenefitIncurred_SalesOrder");

	//            entity.HasOne(d => d.SettledSalesOrder).WithMany(p => p.PpmBenefitIncurredSettledSalesOrders).HasConstraintName("FK_PPM_BenefitIncurred_SalesOrder1");
	//        });

	//        modelBuilder.Entity<PpmBenefitIncurredDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.BenefitIncurred).WithMany(p => p.PpmBenefitIncurredDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitIncurredDetail_PPM_BenefitIncurred");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PpmBenefitIncurredDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitIncurredDetail_Product");
	//        });

	//        modelBuilder.Entity<PpmBenefitInvoiceRange>(entity =>
	//        {
	//            entity.Property(e => e.AmtPer).IsFixedLength();

	//            entity.HasOne(d => d.Ppmbenefit).WithMany(p => p.PpmBenefitInvoiceRanges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitInvoiceRange_PPM_Benefit");
	//        });

	//        modelBuilder.Entity<PpmBenefitLocation>(entity =>
	//        {
	//            entity.Property(e => e.AmtPer).IsFixedLength();

	//            entity.HasOne(d => d.Location).WithMany(p => p.PpmBenefitLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitLocation_Location");

	//            entity.HasOne(d => d.Ppmbenefit).WithMany(p => p.PpmBenefitLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitLocation_PPM_Benefit");
	//        });

	//        modelBuilder.Entity<PpmBenefitProductDiscount>(entity =>
	//        {
	//            entity.Property(e => e.PpmbenefitProductDiscountId).ValueGeneratedNever();
	//            entity.Property(e => e.AmtPer).IsFixedLength();

	//            entity.HasOne(d => d.Ppmbenefit).WithMany(p => p.PpmBenefitProductDiscounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitProductDiscount_PPM_Benefit");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PpmBenefitProductDiscounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitProductDiscount_Product");
	//        });

	//        modelBuilder.Entity<PpmBenefitQuantityRange>(entity =>
	//        {
	//            entity.Property(e => e.AmtPer).IsFixedLength();

	//            entity.HasOne(d => d.Ppmbenefit).WithMany(p => p.PpmBenefitQuantityRanges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_BenefitQuantityRange_PPM_Benefit");
	//        });

	//        modelBuilder.Entity<PpmPackage>(entity =>
	//        {
	//            entity.HasKey(e => e.PpmpackageId).HasName("PK_PPM_Package_old");

	//            entity.Property(e => e.Packagetype).IsFixedLength();

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PpmPackageApprovedByNavigations).HasConstraintName("FK_PPM_Package_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PpmPackageCancelledByNavigations).HasConstraintName("FK_PPM_Package_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PpmPackages)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_Package_Company");

	//            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PpmPackages)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_Package_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.PpmPackageEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_Package_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PpmPackages)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_Package_Location");
	//        });

	//        modelBuilder.Entity<PpmPackageDetailBuyerArea>(entity =>
	//        {
	//            entity.HasOne(d => d.BuyerArea).WithMany(p => p.PpmPackageDetailBuyerAreas).HasConstraintName("FK_PPM_PackageDetailBuyerArea_Area");

	//            entity.HasOne(d => d.BuyerLandMark).WithMany(p => p.PpmPackageDetailBuyerAreas).HasConstraintName("FK_PPM_PackageDetailBuyerArea_Ah_LandMark");

	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPackageDetailBuyerAreas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PackageDetailBuyerArea_PPM_Package");
	//        });

	//        modelBuilder.Entity<PpmPackageDetailBuyerGroupGrade>(entity =>
	//        {
	//            entity.HasOne(d => d.BuyerGrade).WithMany(p => p.PpmPackageDetailBuyerGroupGrades).HasConstraintName("FK_PPM_PackageDetailBuyerGroupGrade_BuyerGrading");

	//            entity.HasOne(d => d.BuyerGroup).WithMany(p => p.PpmPackageDetailBuyerGroupGrades).HasConstraintName("FK_PPM_PackageDetailBuyerGroupGrade_BuyerGroup");

	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPackageDetailBuyerGroupGrades)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PackageDetailBuyerGroupGrade_PPM_Package");
	//        });

	//        modelBuilder.Entity<PpmPackageDetailSalesType>(entity =>
	//        {
	//            entity.HasKey(e => e.PpmpackageDetailSalesTypeId).HasName("PK_PPM_PackageDetailBiznessEventType");

	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPackageDetailSalesTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PackageDetailSalesType_PPM_Package");

	//            entity.HasOne(d => d.SalesType).WithMany(p => p.PpmPackageDetailSalesTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PackageDetailSalesType_BiznessEventType");
	//        });

	//        modelBuilder.Entity<PpmPdtComb1>(entity =>
	//        {
	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPdtComb1s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb1_PPM_Package");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.PpmPdtComb1s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb1_ProductGroup");
	//        });

	//        modelBuilder.Entity<PpmPdtComb2>(entity =>
	//        {
	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPdtComb2s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb2_PPM_Package");

	//            entity.HasOne(d => d.ProductBrand).WithMany(p => p.PpmPdtComb2s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb2_Brand");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.PpmPdtComb2s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb2_ProductGroup");
	//        });

	//        modelBuilder.Entity<PpmPdtComb3>(entity =>
	//        {
	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPdtComb3s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb3_PPM_Package");

	//            entity.HasOne(d => d.ProductBrand).WithMany(p => p.PpmPdtComb3s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb3_Brand");

	//            entity.HasOne(d => d.ProductCategory).WithMany(p => p.PpmPdtComb3s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb3_Category");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.PpmPdtComb3s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb3_ProductGroup");
	//        });

	//        modelBuilder.Entity<PpmPdtComb4>(entity =>
	//        {
	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPdtComb4s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb4_PPM_Package");

	//            entity.HasOne(d => d.ProductCategory).WithMany(p => p.PpmPdtComb4s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb4_Category");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.PpmPdtComb4s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb4_ProductGroup");
	//        });

	//        modelBuilder.Entity<PpmPdtComb6>(entity =>
	//        {
	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmPdtComb6s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb6_PPM_Package");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PpmPdtComb6s)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_PdtComb6_Product");
	//        });

	//        modelBuilder.Entity<PpmProcessLog>(entity =>
	//        {
	//            entity.HasOne(d => d.ProcessStartedByNavigation).WithMany(p => p.PpmProcessLogs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_ProcessLog_SecurityUser");
	//        });

	//        modelBuilder.Entity<PpmProcessLogDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Package).WithMany(p => p.PpmProcessLogDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_ProcessLogDetail_PPM_Package");

	//            entity.HasOne(d => d.PpmprocessLog).WithMany(p => p.PpmProcessLogDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PPM_ProcessLogDetail_PPM_ProcessLog");
	//        });

	//        modelBuilder.Entity<PreImportIn>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PreImportInApprovedByNavigations).HasConstraintName("FK_PreImportIn_SecurityUser");

	//            entity.HasOne(d => d.Bank).WithMany(p => p.PreImportIns).HasConstraintName("FK_PreImportIn_Bank");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PreImportInCancelledByNavigations).HasConstraintName("FK_PreImportIn_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PreImportIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportIn_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.PreImportInEnteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportIn_SecurityUser2");

	//            entity.HasOne(d => d.Lcsupplier).WithMany(p => p.PreImportInLcsuppliers).HasConstraintName("FK_PreImportIn_Supplier1");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PreImportIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportIn_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.PreImportIns).HasConstraintName("FK_PreImportIn_Project");

	//            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PreImportIns).HasConstraintName("FK_PreImportIn_PurchaseOrder");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.PreImportInSuppliers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportIn_Supplier");
	//        });

	//        modelBuilder.Entity<PreImportInDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.PreImportIn).WithMany(p => p.PreImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportInDetail_PreImportIn");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PreImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportInDetail_Product");

	//            entity.HasOne(d => d.SpecificSupplier).WithMany(p => p.PreImportInDetails).HasConstraintName("FK_PreImportInDetail_Supplier");

	//            entity.HasOne(d => d.StockLocation).WithMany(p => p.PreImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportInDetail_Location");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PreImportInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PreImportInDetail_UnitType");
	//        });

	//        modelBuilder.Entity<Price>(entity =>
	//        {
	//            entity.HasKey(e => e.PriceId).HasName("PK_Price_1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Prices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Prices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Prices).HasConstraintName("FK_PRICE_LOCATION");

	//            entity.HasOne(d => d.Product).WithMany(p => p.Prices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.Prices).HasConstraintName("FK_Price_UnitType");
	//        });

	//        modelBuilder.Entity<PriceAllAuthority>(entity =>
	//        {
	//            entity.HasKey(e => e.PriceAllAuthorityId).HasName("PK_PriceAuthority");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PriceAllAuthorities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_AllAuthority_Company");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.PriceAllAuthorities)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_AllAuthority_PriceType");
	//        });

	//        modelBuilder.Entity<PriceDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.PriceNavigation).WithMany(p => p.PriceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PriceDetail_Price");
	//        });

	//        modelBuilder.Entity<PriceProductBuyer>(entity =>
	//        {
	//            entity.HasKey(e => e.PriceProductBuyerId).HasName("PK__Price_Pr__87A56B48D14E55D6");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.PriceProductBuyers).HasConstraintName("FK_Price_ProductBuyer_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PriceProductBuyers).HasConstraintName("FK_Price_ProductBuyer_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.PriceProductBuyers).HasConstraintName("FK_Price_ProductBuyer_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PriceProductBuyers).HasConstraintName("FK_Price_ProductBuyer_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PriceProductBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_ProductBuyer_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PriceProductBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_ProductBuyer_UnitType");
	//        });

	//        modelBuilder.Entity<PriceProductGroupBuyer>(entity =>
	//        {
	//            entity.HasKey(e => e.PriceProductGroupBuyerId).HasName("PK_Price_ProductGroupCustomer");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.PriceProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_ProductGroupBuyer_Buyer1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PriceProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_ProductGroupBuyer_Company");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.PriceProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_ProductGroupBuyer_PriceType");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.PriceProductGroupBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_ProductGroupBuyer_ProductGroup");
	//        });

	//        modelBuilder.Entity<PriceType>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.PriceTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PriceType_Company");
	//        });

	//        modelBuilder.Entity<PriceTypeDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.PriceTypeDetailId).HasName("PK_PriceNameApplied");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PriceTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PriceTypeDetail_Company");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.PriceTypeDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PriceTypeDetail_PriceType");
	//        });

	//        modelBuilder.Entity<PriceUser>(entity =>
	//        {
	//            entity.HasKey(e => e.PriceUserId).HasName("PK_PriceAuthorityUser");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PriceUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_User_Company");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.PriceUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_User_PriceType");

	//            entity.HasOne(d => d.User).WithMany(p => p.PriceUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Price_User_SecurityUser");
	//        });

	//        modelBuilder.Entity<PrintTracking>(entity =>
	//        {
	//            entity.HasKey(e => e.MushakTrackingId).HasName("PK__PrintTra__7B0BED882E8D1519");

	//            entity.HasOne(d => d.ReportNameTrack).WithMany(p => p.PrintTrackings).HasConstraintName("FK__PrintTrac__Repor__3E3F9777");
	//        });

	//        modelBuilder.Entity<Problem>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Problems)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Problem_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Problems)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Problem_SecurityUser");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.Problems)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Problem_ProductGroup");
	//        });

	//        modelBuilder.Entity<ProcurementRequisition>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ProcurementRequisitionApprovedByNavigations).HasConstraintName("FK_ProcurementRequisition_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ProcurementRequisitionCancelledByNavigations).HasConstraintName("FK_ProcurementRequisition_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ProcurementRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProcurementRequisition_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.ProcurementRequisitions).HasConstraintName("FK_ProcurementRequisition_Employee");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ProcurementRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProcurementRequisition_Location");

	//            entity.HasOne(d => d.NextlRequisition).WithMany(p => p.InverseNextlRequisition).HasConstraintName("FK_ProcurementRequisition_ProcurementRequisition");

	//            entity.HasOne(d => d.Project).WithMany(p => p.ProcurementRequisitions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProcurementRequisition_Project");

	//            entity.HasOne(d => d.RequisitionByNavigation).WithMany(p => p.ProcurementRequisitionRequisitionByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProcurementRequisition_SecurityUser");
	//        });

	//        modelBuilder.Entity<ProcurementRequisitionDetail>(entity =>
	//        {
	//            entity.Property(e => e.DeliveryQty).IsFixedLength();
	//            entity.Property(e => e.Poqty).IsFixedLength();
	//            entity.Property(e => e.Toqty).IsFixedLength();

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ProcurementRequisitionDetails).HasConstraintName("FK_ProcurementRequisitionDetail_SecurityUser");

	//            entity.HasOne(d => d.CrmBuyerSurveyDetail).WithMany(p => p.ProcurementRequisitionDetails).HasConstraintName("FK_CRM_BuyerSurveyDetail_CRM_BuyerSurveyDetailId");

	//            entity.HasOne(d => d.ProcurementRequisition).WithMany(p => p.ProcurementRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProcurementRequisitionDetail_ProcurementRequisition");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProcurementRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProcurementRequisitionDetail_Product");

	//            entity.HasOne(d => d.TolocationFromNavigation).WithMany(p => p.ProcurementRequisitionDetailTolocationFromNavigations).HasConstraintName("FK_ProcurementRequisitionDetail_Location");

	//            entity.HasOne(d => d.TolocationToNavigation).WithMany(p => p.ProcurementRequisitionDetailTolocationToNavigations).HasConstraintName("FK_ProcurementRequisitionDetail_Location1");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ProcurementRequisitionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProcurementRequisitionDetail_UnitType");
	//        });

	//        modelBuilder.Entity<Product>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductId).HasName("PK_Product_1");

	//            entity.HasOne(d => d.Brand).WithMany(p => p.Products)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Brand");

	//            entity.HasOne(d => d.Category).WithMany(p => p.Products)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Category");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Products)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Products)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_SecurityUser");

	//            entity.HasOne(d => d.Group).WithMany(p => p.Products)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_ProductGroup");

	//            entity.HasOne(d => d.PackagingUnitType).WithMany(p => p.ProductPackagingUnitTypes).HasConstraintName("FK_Product_UnitType2");

	//            entity.HasOne(d => d.ProductManager).WithMany(p => p.Products).HasConstraintName("FK_Product_Employee");

	//            entity.HasOne(d => d.SecondaryUnitType).WithMany(p => p.ProductSecondaryUnitTypes).HasConstraintName("FK_Product_UnitType1");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ProductUnitTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_UnitType");
	//        });

	//        modelBuilder.Entity<ProductAccount>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Accounts_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Accounts_Product");
	//        });

	//        modelBuilder.Entity<ProductAdditional>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductAdditionalId).HasName("PK_Product_Classification");

	//            entity.HasOne(d => d.Capacity).WithMany(p => p.ProductAdditionals).HasConstraintName("FK_Product_Additional_Capacity");

	//            entity.HasOne(d => d.Color).WithMany(p => p.ProductAdditionals).HasConstraintName("FK_Product_Additional_Color");

	//            entity.HasOne(d => d.CountryofOrigion).WithMany(p => p.ProductAdditionals).HasConstraintName("FK_Product_Additional_Country");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductAdditionals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Additional_SecurityUser");

	//            entity.HasOne(d => d.Makers).WithMany(p => p.ProductAdditionalMakers).HasConstraintName("FK_Product_Additional_Supplier1");

	//            entity.HasOne(d => d.PreferredSupplier).WithMany(p => p.ProductAdditionalPreferredSuppliers).HasConstraintName("FK_Product_Additional_Supplier");

	//            entity.HasOne(d => d.PreferredWarehouse).WithMany(p => p.ProductAdditionals).HasConstraintName("FK_Product_Additional_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductAdditionals)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Additional_Product");

	//            entity.HasOne(d => d.Size).WithMany(p => p.ProductAdditionals).HasConstraintName("FK_Product_Additional_Size");

	//            entity.HasOne(d => d.SubGroup).WithMany(p => p.ProductAdditionals).HasConstraintName("FK_Product_Additional_SubGroup");
	//        });

	//        modelBuilder.Entity<ProductAttachment>(entity =>
	//        {
	//            entity.Property(e => e.AttachementDetail).HasComment("Detail of Attachement type; for example Logo Image, Banner Image");
	//            entity.Property(e => e.AttachmentType).HasComment("Image,Doc,Link");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Attachment_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Attachment_Product");
	//        });

	//        modelBuilder.Entity<ProductBonu>(entity =>
	//        {
	//            entity.HasOne(d => d.BonusProduct).WithMany(p => p.ProductBonuBonusProducts).HasConstraintName("FK_Product_Bonus_Product1");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductBonus)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Bonus_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductBonuProducts).HasConstraintName("FK_Product_Bonus_Product");
	//        });

	//        modelBuilder.Entity<ProductCategoryAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductCategoryAttachmentId).HasName("PK__ProductC__27BC027ECE0432D4");

	//            entity.HasOne(d => d.ProductCategory).WithMany(p => p.ProductCategoryAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductCategory_Attachment_ProductCategoryId");
	//        });

	//        modelBuilder.Entity<ProductCharge>(entity =>
	//        {
	//            entity.HasOne(d => d.Charge).WithMany(p => p.ProductCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Charge_ChargeType");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Charge_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Charge_Product");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.ProductCharges).HasConstraintName("FK_Product_Charge_UnitType");
	//        });

	//        modelBuilder.Entity<ProductDimension>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductDimensions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Dimension_SecurityUser");

	//            entity.HasOne(d => d.HeightUnitType).WithMany(p => p.ProductDimensionHeightUnitTypes).HasConstraintName("FK_Product_Dimension_UnitType");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductDimensions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Dimension_Product");

	//            entity.HasOne(d => d.ThicknessUnitType).WithMany(p => p.ProductDimensionThicknessUnitTypes).HasConstraintName("FK_Product_Dimension_UnitType2");

	//            entity.HasOne(d => d.WidthUnitType).WithMany(p => p.ProductDimensionWidthUnitTypes).HasConstraintName("FK_Product_Dimension_UnitType1");
	//        });

	//        modelBuilder.Entity<ProductForecastAverageSale>(entity =>
	//        {
	//            entity.HasOne(d => d.ProductForecast).WithMany(p => p.ProductForecastAverageSales)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Forecast_AverageSales_Product_Forecast_Master");
	//        });

	//        modelBuilder.Entity<ProductForecastDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.ProductForecast).WithMany(p => p.ProductForecastDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Forecast_Details_Product_Forecast_Master");
	//        });

	//        modelBuilder.Entity<ProductForecastImport>(entity =>
	//        {
	//            entity.HasOne(d => d.ProductForecast).WithMany(p => p.ProductForecastImports)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Forecast_Import_Product_Forecast_Master");
	//        });

	//        modelBuilder.Entity<ProductForecastMaster>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProductForecastMasters).HasConstraintName("FK_Product_Forecast_Master_Company");

	//            entity.HasOne(d => d.EntrybyNavigation).WithMany(p => p.ProductForecastMasters).HasConstraintName("FK_Product_Forecast_Master_SecurityUser");
	//        });

	//        modelBuilder.Entity<ProductForecastShipment>(entity =>
	//        {
	//            entity.HasOne(d => d.ProductForecast).WithMany(p => p.ProductForecastShipments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Forecast_Shipment_Product_Forecast_Master");
	//        });

	//        modelBuilder.Entity<ProductGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProductGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductGroup_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductGroup_SecurityUser");

	//            entity.HasOne(d => d.GroupManager).WithMany(p => p.ProductGroups).HasConstraintName("FK_ProductGroup_Employee");
	//        });

	//        modelBuilder.Entity<ProductGroupAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductGroupAttachmentId).HasName("PK__ProductG__33F439CA86544FC4");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductGroupAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductGroup_Attachment_EntryBy");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.ProductGroupAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductGroup_Attachment_ProductGroupId");
	//        });

	//        modelBuilder.Entity<ProductGroupTax>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductGroupTaxId).HasName("PK_ProductGroupTax");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductGroupTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductGroup_Tax_SecurityUser");

	//            entity.HasOne(d => d.Group).WithMany(p => p.ProductGroupTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductGroup_Tax_ProductGroup");
	//        });

	//        modelBuilder.Entity<ProductName>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductNameId).HasName("PK_ProductName");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductNames)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Name_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductNames)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Name_Product");
	//        });

	//        modelBuilder.Entity<ProductRelatedProduct>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductRelatedProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_RelatedProduct_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductRelatedProductProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_RelatedProduct_Product");

	//            entity.HasOne(d => d.RelatedProduct).WithMany(p => p.ProductRelatedProductRelatedProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_RelatedProduct_Product1");
	//        });

	//        modelBuilder.Entity<ProductReview>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductReviewId).HasName("PK__ProductR__396318808F6FE536");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ProductReviews)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductReview_BuyerId");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductReviews)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductReview_ProductId");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.ProductReviews)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductReview_SalesOrderId");
	//        });

	//        modelBuilder.Entity<ProductSparePart>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductSparePartId).HasName("PK_Product_SpareParts");

	//            entity.Property(e => e.CapacityRatio).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductSparePartProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_SpareParts_Product");

	//            entity.HasOne(d => d.SpareProduct).WithMany(p => p.ProductSparePartSpareProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_SpareParts_Product1");
	//        });

	//        modelBuilder.Entity<ProductStockControl>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductStockControls)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_StockControl_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductStockControls)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_StockControl_Product");
	//        });

	//        modelBuilder.Entity<ProductTax>(entity =>
	//        {
	//            entity.Property(e => e.IsIncluded).HasDefaultValueSql("('Y')");

	//            entity.HasOne(d => d.BiznessEventDetailSubEvent).WithMany(p => p.ProductTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProductTax_BiznessEventDetailSubEvent");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.ProductTaxes).HasConstraintName("fk_Buyer_ProductTax");
	//        });

	//        modelBuilder.Entity<ProductTaxVm>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductTaxVmid).HasName("PK__ProductT__839DA63713ADE286");

	//            entity.Property(e => e.Formula).IsFixedLength();

	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.ProductTaxVms).HasConstraintName("FK_ProductTaxVM_BiznessEvent");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ProductTaxVms).HasConstraintName("FK_ProductTaxVM_CompanyId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ProductTaxVms).HasConstraintName("FK_ProductTaxVM_SecurityUser");

	//            entity.HasOne(d => d.ProductTaxVmHscode).WithMany(p => p.ProductTaxVms).HasConstraintName("FK_ProductTaxVM_ProductTaxVM_HSCodeId");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.ProductTaxVms).HasConstraintName("FK_ProductTaxVM_Tax");
	//        });

	//        modelBuilder.Entity<ProductTaxVmHscode>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductTaxVmHscodeId).HasName("PK__ProductT__B8C61FE68077682D");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.ProductTaxVmHscodes).HasConstraintName("FK_ProductTaxVM_HSCode_SecurityUser");
	//        });

	//        modelBuilder.Entity<ProductTheftProtection>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductTheftId).HasName("PK__ProductT__A98AA1012C5ABCA3");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductTheftProtections).HasConstraintName("FK__ProductTh__Produ__2D7432D1");
	//        });

	//        modelBuilder.Entity<ProductWarranty>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProductWarranties)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Warranty_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProductWarranties)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Product_Warranty_Product");
	//        });

	//        modelBuilder.Entity<ProductionMonitoring>(entity =>
	//        {
	//            entity.HasKey(e => e.ProductionMonitoringId).HasName("PK__Producti__CD319A7D2136644B");
	//        });

	//        modelBuilder.Entity<Profession>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Professions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Profession_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Professions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Profession_SecurityUser");
	//        });

	//        modelBuilder.Entity<Project>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.Projects).HasConstraintName("FK_Project_BuyerId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Projects).HasConstraintName("FK_Project_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.Projects).HasConstraintName("FK_Project_SecurityUser");

	//            entity.HasOne(d => d.ProjectGroup).WithMany(p => p.Projects).HasConstraintName("FK_Project_ProjectGroup");
	//        });

	//        modelBuilder.Entity<ProjectCostPhase>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProjectCostPhases).HasConstraintName("FK_Project_CostPhase_Company");

	//            entity.HasOne(d => d.Project).WithMany(p => p.ProjectCostPhases)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_CostPhase_Project");

	//            entity.HasOne(d => d.SavedByNavigation).WithMany(p => p.ProjectCostPhases)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_CostPhase_SecurityUser");
	//        });

	//        modelBuilder.Entity<ProjectCostPhaseSetup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProjectCostPhaseSetups).HasConstraintName("FK_Project_CostPhaseSetup_Company");
	//        });

	//        modelBuilder.Entity<ProjectGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProjectGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ProjectGroup_Company");
	//        });

	//        modelBuilder.Entity<ProjectInventory>(entity =>
	//        {
	//            entity.HasKey(e => e.ProjectInventoryId).HasName("PK__Project___23D6D86AC09ED2E8");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProjectInventories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_Inventory_ProductId");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectInventories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_Inventory_ProjectCostPhaseId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.ProjectInventories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_Inventory_ProjectId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectInventories)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_Inventory_ProjectTaskId");
	//        });

	//        modelBuilder.Entity<ProjectInventoryExe>(entity =>
	//        {
	//            entity.HasKey(e => e.ProjectInventoryExeId).HasName("PK__Project___F8FD2D67CB096E4D");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProjectInventoryExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_InventoryExe_EntryBy");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ProjectInventoryExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_InventoryExe_ProductId");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectInventoryExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_InventoryExe_ProjectCostPhaseId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectInventoryExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_InventoryExe_ProjectTaskId");
	//        });

	//        modelBuilder.Entity<ProjectResourceExe>(entity =>
	//        {
	//            entity.HasKey(e => e.ProjectResourceExeId).HasName("PK__Project___7594EECCAF5140E4");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProjectResourceExeEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_ResourceExe_EntryBy");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectResourceExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_ResourceExe_ProjectCostPhaseId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectResourceExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_ResourceExe_ProjectTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.ProjectResourceExeUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_ResourceExe_UserId");
	//        });

	//        modelBuilder.Entity<ProjectRole>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProjectRoles)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_Role_Company");

	//            entity.HasOne(d => d.Department).WithMany(p => p.ProjectRoles).HasConstraintName("FK_Project_Role_Department");

	//            entity.HasOne(d => d.Level).WithMany(p => p.ProjectRoles).HasConstraintName("FK_Project_Role_Level");
	//        });

	//        modelBuilder.Entity<ProjectTask>(entity =>
	//        {
	//            entity.Property(e => e.TaskType).HasComment("Regular Task=Rg,Summary Task=Sm,Milestone=ML");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ProjectTasks).HasConstraintName("FK_Project_Task_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProjectTasks).HasConstraintName("FK_Project_Task_EntryBy");

	//            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_Project_Task_ParentId");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_Task_Project_CostPhase");

	//            entity.HasOne(d => d.Project).WithMany(p => p.ProjectTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_Task_Project");

	//            entity.HasOne(d => d.TaskManager).WithMany(p => p.ProjectTasks).HasConstraintName("FK_Project_Task_TaskManagerId");
	//        });

	//        modelBuilder.Entity<ProjectTaskExe>(entity =>
	//        {
	//            entity.HasKey(e => e.ProjectTaskExeId).HasName("PK__Project___628FE7363D1F93D5");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProjectTaskExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskExe_EntryBy");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectTaskExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskExe_ProjectCostPhaseId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectTaskExes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskExe_ProjectTaskId");
	//        });

	//        modelBuilder.Entity<ProjectTaskExeAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.TaskExeAttachmentId).HasName("PK__Project___949A83D7D0C3F02A");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProjectTaskExeAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskExe_Attachment_EntryBy");

	//            entity.HasOne(d => d.ProjectTaskExe).WithMany(p => p.ProjectTaskExeAttachments).HasConstraintName("FK_Project_TaskExe_Attachment_ProjectTaskExeId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectTaskExeAttachments).HasConstraintName("FK_Project_TaskExe_Attachment_ProjectTaskId");
	//        });

	//        modelBuilder.Entity<ProjectTaskOh>(entity =>
	//        {
	//            entity.HasKey(e => e.ProjectTaskOhid).HasName("PK__Project___E8B45F5BBB19CFBC");

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.ProjectTaskOhs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskOH_AccountsId");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectTaskOhs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskOH_ProjectCostPhaseId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectTaskOhs)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskOH_ProjectTaskId");
	//        });

	//        modelBuilder.Entity<ProjectTaskOhexe>(entity =>
	//        {
	//            entity.HasKey(e => e.ProjectTaskOhexeId).HasName("PK__Project___24B2B705C879F418");

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.ProjectTaskOhexes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskOHExe_AccountsId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProjectTaskOhexes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskOHExe_EntryBy");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectTaskOhexes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskOHExe_ProjectCostPhaseId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectTaskOhexes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskOHExe_ProjectTaskId");
	//        });

	//        modelBuilder.Entity<ProjectTaskPredesessor>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProjectTaskPredesessors).HasConstraintName("FK_Project_TaskPredesessor_Company");

	//            entity.HasOne(d => d.Predecessor).WithMany(p => p.ProjectTaskPredesessorPredecessors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskPredesessor_Project_Task1");

	//            entity.HasOne(d => d.ProjectCostPhase).WithMany(p => p.ProjectTaskPredesessors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskPredesessor_ProjectCostPhaseId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.ProjectTaskPredesessors)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskPredesessor_ProjectId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectTaskPredesessorProjectTasks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskPredesessor_Project_Task");
	//        });

	//        modelBuilder.Entity<ProjectTaskResource>(entity =>
	//        {
	//            entity.Property(e => e.UserRole).HasComment("U=User, R=Role");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ProjectTaskResourceEntryByNavigations).HasConstraintName("FK_Project_TaskResource_EntryBy");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.ProjectTaskResources)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_TaskResource_Project_Task");

	//            entity.HasOne(d => d.Role).WithMany(p => p.ProjectTaskResources).HasConstraintName("FK_Project_TaskResource_Project_Role");

	//            entity.HasOne(d => d.Unit).WithMany(p => p.ProjectTaskResources).HasConstraintName("FK_Project_TaskResource_UnitType");

	//            entity.HasOne(d => d.User).WithMany(p => p.ProjectTaskResourceUsers).HasConstraintName("FK_Project_TaskResource_SecurityUser");
	//        });

	//        modelBuilder.Entity<ProjectUser>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ProjectUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Project_User_Company");

	//            entity.HasOne(d => d.User).WithMany(p => p.ProjectUsers).HasConstraintName("FK_Project_User_SecurityUser");
	//        });

	//        modelBuilder.Entity<PurchaseOrder>(entity =>
	//        {
	//            entity.Property(e => e.DeliveryTo).HasComment("delivery to location");
	//            entity.Property(e => e.PartialShipment).IsFixedLength();
	//            entity.Property(e => e.Psi).IsFixedLength();
	//            entity.Property(e => e.PurchaseOrderType).IsFixedLength();

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PurchaseOrderApprovedByNavigations).HasConstraintName("FK_PurchaseOrder_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PurchaseOrderCancelledByNavigations).HasConstraintName("FK_PurchaseOrder_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseOrder_Company");

	//            entity.HasOne(d => d.DeliveryToNavigation).WithMany(p => p.PurchaseOrderDeliveryToNavigations).HasConstraintName("FK_PurchaseOrder_Location1");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.PurchaseOrders).HasConstraintName("FK_PurchaseOrder_Employee");

	//            entity.HasOne(d => d.Lcsupplier).WithMany(p => p.PurchaseOrderLcsuppliers).HasConstraintName("FK_PurchaseOrder_Supplier");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PurchaseOrderLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseOrder_Location");

	//            entity.HasOne(d => d.OrderedByNavigation).WithMany(p => p.PurchaseOrderOrderedByNavigations).HasConstraintName("FK_PurchaseOrder_OrderedBy");

	//            entity.HasOne(d => d.PoenteredByNavigation).WithMany(p => p.PurchaseOrderPoenteredByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseOrder_SecurityUser");

	//            entity.HasOne(d => d.PortOfDischarge).WithMany(p => p.PurchaseOrderPortOfDischarges).HasConstraintName("FK_PurchaseOrder_PortInformation1");

	//            entity.HasOne(d => d.PortOfLoading).WithMany(p => p.PurchaseOrderPortOfLoadings).HasConstraintName("FK_PurchaseOrder_PortInformation");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.PurchaseOrders).HasConstraintName("FK_SalesOrder_SalesOrderId2");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseOrderSuppliers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseOrder_Supplier1");
	//        });

	//        modelBuilder.Entity<PurchaseOrderDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseOrderDetail_Product");

	//            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PurchaseOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseOrderDetail_PurchaseOrder");

	//            entity.HasOne(d => d.Requisition).WithMany(p => p.PurchaseOrderDetails).HasConstraintName("FK_PurchaseOrderDetail_ProcurementRequisition");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PurchaseOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseOrderDetail_UnitType");
	//        });

	//        modelBuilder.Entity<PurchaseOrderDetailTax>(entity =>
	//        {
	//            entity.HasKey(e => e.PurchaseOrderDetailTaxId).HasName("PK__Purchase__8847CD8065DC864F");

	//            entity.HasOne(d => d.PurchaseOrderDetail).WithMany(p => p.PurchaseOrderDetailTaxes).HasConstraintName("FK__PurchaseO__Purch__1A4162CC");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.PurchaseOrderDetailTaxes).HasConstraintName("FK__PurchaseO__TaxId__1B358705");
	//        });

	//        modelBuilder.Entity<PurchaseReturn>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.PurchaseReturnApprovedByNavigations).HasConstraintName("FK_PurchaseReturn_SecurityUser1");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.PurchaseReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturn_BiznessEventType");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.PurchaseReturnCancelledByNavigations).HasConstraintName("FK_PurchaseReturn_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturn_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.PurchaseReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturn_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.PurchaseReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturn_Project");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturn_Supplier");

	//            entity.HasOne(d => d.User).WithMany(p => p.PurchaseReturnUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturn_SecurityUser");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.PurchaseReturns).HasConstraintName("FK_PurchaseReturn_Voucher");
	//        });

	//        modelBuilder.Entity<PurchaseReturnDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Location).WithMany(p => p.PurchaseReturnDetails).HasConstraintName("FK_PurchaseReturnDetail_Location");

	//            entity.HasOne(d => d.Lpurchase).WithMany(p => p.PurchaseReturnDetails).HasConstraintName("FK_PurchaseReturnDetail_LPurchaseIn");

	//            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturnDetail_Product");

	//            entity.HasOne(d => d.PurchaseReturn).WithMany(p => p.PurchaseReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturnDetail_PurchaseReturn");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.PurchaseReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturnDetail_UnitType");
	//        });

	//        modelBuilder.Entity<PurchaseReturnDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.PurchaseReturnDetail).WithMany(p => p.PurchaseReturnDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturnDetailSerial_PurchaseReturnDetail");

	//            entity.HasOne(d => d.PurchaseReturn).WithMany(p => p.PurchaseReturnDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_PurchaseReturnDetailSerial_PurchaseReturn");
	//        });

	//        modelBuilder.Entity<PurchaseReturnDetailTax>(entity =>
	//        {
	//            entity.HasKey(e => e.PurchaseReturnDetailTaxId).HasName("PK__Purchase__D4768486241C7236");

	//            entity.HasOne(d => d.PurchaseReturnDetail).WithMany(p => p.PurchaseReturnDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__PurchaseR__Purch__5CC41E97");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.PurchaseReturnDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__PurchaseR__TaxId__5DB842D0");
	//        });

	//        modelBuilder.Entity<Quotation>(entity =>
	//        {
	//            entity.Property(e => e.ProductPackage).HasComment("whther the quotation is for Products or Package; we are treating PC as a package ");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Quotations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Quotation_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Quotations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Quotation_Location");

	//            entity.HasOne(d => d.PreparedByNavigation).WithMany(p => p.Quotations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Quotation_SecurityUser");
	//        });

	//        modelBuilder.Entity<QuotationDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Product).WithMany(p => p.QuotationDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_QuotationDetail_Product");

	//            entity.HasOne(d => d.Quotation).WithMany(p => p.QuotationDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_QuotationDetail_Quotation");
	//        });

	//        modelBuilder.Entity<Reason>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.Reasons)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Reason_BiznessEvent");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Reasons).HasConstraintName("FK_Reason_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Reasons).HasConstraintName("FK_Reason_SecurityUser");
	//        });

	//        modelBuilder.Entity<ReceiveFromProductionFloorDetail>(entity =>
	//        {
	//            entity.Property(e => e.RfpfdOrder).ValueGeneratedOnAdd();
	//        });

	//        modelBuilder.Entity<ReceiveFromStoreDetail>(entity =>
	//        {
	//            entity.Property(e => e.RfsdOrder).ValueGeneratedOnAdd();
	//        });

	//        modelBuilder.Entity<RechargeManagement>(entity =>
	//        {
	//            entity.HasKey(e => e.RechargeManagementId).HasName("PK__Recharge__FBA753B4C46887C4");

	//            entity.HasOne(d => d.Company).WithMany(p => p.RechargeManagements).HasConstraintName("FK__RechargeM__Compa__6FE114AC");

	//            entity.HasOne(d => d.Customer).WithMany(p => p.RechargeManagements).HasConstraintName("FK__RechargeM__Custo__6D04A801");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RechargeManagements).HasConstraintName("FK__RechargeM__Entry__6EECF073");

	//            entity.HasOne(d => d.Product).WithMany(p => p.RechargeManagements).HasConstraintName("FK__RechargeM__Produ__6DF8CC3A");
	//        });

	//        modelBuilder.Entity<Region>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Regions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Region_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Regions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Region_SecurityUser");

	//            entity.HasOne(d => d.Incharge).WithMany(p => p.Regions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Region_Employee");

	//            entity.HasOne(d => d.RegionMaster).WithMany(p => p.Regions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Region_RegionMaster");
	//        });

	//        modelBuilder.Entity<RegionMaster>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.RegionMasters)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RegionMaster_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RegionMasters).HasConstraintName("FK_RegionMaster_SecurityUser");

	//            entity.HasOne(d => d.Incharge).WithMany(p => p.RegionMasters)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RegionMaster_Employee");
	//        });

	//        modelBuilder.Entity<ReplacedProductIn>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ReplacedProductInApprovedByNavigations).HasConstraintName("FK_ReplacedProductIn_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ReplacedProductInCancelledByNavigations).HasConstraintName("FK_ReplacedProductIn_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ReplacedProductIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductIn_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ReplacedProductIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductIn_Location");

	//            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.ReplacedProductInReceivedByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductIn_SecurityUser");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.ReplacedProductIns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductIn_Supplier");
	//        });

	//        modelBuilder.Entity<ReplacedProductInDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.NewProduct).WithMany(p => p.ReplacedProductInDetailNewProducts).HasConstraintName("FK_ReplacedProductInDetail_Product1");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ReplacedProductInDetailProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductInDetail_Product");

	//            entity.HasOne(d => d.ReplacedProductIn).WithMany(p => p.ReplacedProductInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductInDetail_ReplacedProductIn");

	//            entity.HasOne(d => d.ReplacementOut).WithMany(p => p.ReplacedProductInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductInDetail_ReplacementOut");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.ReplacedProductInDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacedProductInDetail_Supplier");
	//        });

	//        modelBuilder.Entity<ReplacementOut>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ReplacementOutApprovedByNavigations).HasConstraintName("FK_ReplacementOut_SecurityUser1");

	//            entity.HasOne(d => d.Bearer).WithMany(p => p.ReplacementOuts).HasConstraintName("FK_Bearer_BearerId");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.ReplacementOutCancelledByNavigations).HasConstraintName("FK_ReplacementOut_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ReplacementOuts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOut_Company");

	//            entity.HasOne(d => d.Currier).WithMany(p => p.ReplacementOuts).HasConstraintName("FK__Replaceme__Curri__2513F6FA");

	//            entity.HasOne(d => d.IssuedByNavigation).WithMany(p => p.ReplacementOutIssuedByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOut_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ReplacementOuts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOut_Location");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.ReplacementOuts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOut_Supplier");
	//        });

	//        modelBuilder.Entity<ReplacementOutDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.ComplainReceived).WithMany(p => p.ReplacementOutDetails).HasConstraintName("FK_ReplacementOutDetail_ComplainReceived");

	//            entity.HasOne(d => d.Manufacturer).WithMany(p => p.ReplacementOutDetailManufacturers).HasConstraintName("FK_ReplacementOutDetail_Supplier1");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ReplacementOutDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOutDetail_Product");

	//            entity.HasOne(d => d.ReplacementOut).WithMany(p => p.ReplacementOutDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOutDetail_ReplacementOut");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.ReplacementOutDetailSuppliers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOutDetail_Supplier");
	//        });

	//        modelBuilder.Entity<ReplacementOutDetailProblem>(entity =>
	//        {
	//            entity.HasOne(d => d.Problem).WithMany(p => p.ReplacementOutDetailProblems)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ReplacementOutDetailProblem_Problem");
	//        });

	//        modelBuilder.Entity<ReportNameTrack>(entity =>
	//        {
	//            entity.HasKey(e => e.ReportNameTrackId).HasName("PK__ReportNa__8057154359467360");
	//        });

	//        modelBuilder.Entity<Rmaadjustment>(entity =>
	//        {
	//            entity.Property(e => e.RmaadjustmentId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.DeliveryReplacedIn).HasComment("D = Delivery -- Buyer\r\n\r\nR = Replaced In  -- Supplier\r\n");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.RmaadjustmentApprovedByNavigations).HasConstraintName("FK_RMAAdjustment_SecurityUser");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.Rmaadjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAAdjustment_BiznessEventType");

	//            entity.HasOne(d => d.CancelByNavigation).WithMany(p => p.RmaadjustmentCancelByNavigations).HasConstraintName("FK_RMAAdjustment_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Rmaadjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAAdjustment_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RmaadjustmentEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAAdjustment_SecurityUser2");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Rmaadjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAAdjustment_Location");

	//            entity.HasOne(d => d.ProjectNavigation).WithMany(p => p.Rmaadjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAAdjustment_Project");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.Rmaadjustments).HasConstraintName("FK_RMAAdjustment_Voucher");
	//        });

	//        modelBuilder.Entity<Rmastock>(entity =>
	//        {
	//            entity.HasKey(e => e.RmastockId).HasName("PK_ReplacedRepairedInStock");

	//            entity.Property(e => e.RmastockId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Rmastocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStock_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Rmastocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStock_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Rmastocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStock_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.Rmastocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStock_Product");
	//        });

	//        modelBuilder.Entity<RmastockAdjustment>(entity =>
	//        {
	//            entity.Property(e => e.RmastockAdjustmentId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.RmastockAdjustmentApprovedByNavigations).HasConstraintName("FK_RMAStockAdjustment_SecurityUser");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.RmastockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustment_BiznessEventType");

	//            entity.HasOne(d => d.CanceledByNavigation).WithMany(p => p.RmastockAdjustmentCanceledByNavigations).HasConstraintName("FK_RMAStockAdjustment_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.RmastockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustment_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RmastockAdjustmentEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustment_SecurityUser2");

	//            entity.HasOne(d => d.Location).WithMany(p => p.RmastockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustment_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.RmastockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustment_Project");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.RmastockAdjustments).HasConstraintName("FK_RMAStockAdjustment_Voucher");
	//        });

	//        modelBuilder.Entity<RmastockAdjustmentDetail>(entity =>
	//        {
	//            entity.Property(e => e.RmastockAdjustmentDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RmastockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustmentDetail_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.RmastockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustmentDetail_Product");

	//            entity.HasOne(d => d.RmastockAdjustment).WithMany(p => p.RmastockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustmentDetail_RMAStockAdjustment");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.RmastockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustmentDetail_UnitType");
	//        });

	//        modelBuilder.Entity<RmastockAdjustmentDetailSerial>(entity =>
	//        {
	//            entity.Property(e => e.RmastockAdjustmentDetailSerialId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Product).WithMany(p => p.RmastockAdjustmentDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustmentDetailSerial_Product");

	//            entity.HasOne(d => d.RmastockAdjustmentDetail).WithMany(p => p.RmastockAdjustmentDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustmentDetailSerial_RMAStockAdjustmentDetail");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.RmastockAdjustmentDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMAStockAdjustmentDetailSerial_UnitType");
	//        });

	//        modelBuilder.Entity<Rmatransfer>(entity =>
	//        {
	//            entity.Property(e => e.RmatransferId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ApprovebyNavigation).WithMany(p => p.RmatransferApprovebyNavigations).HasConstraintName("FK_RMATransfer_SecurityUser");

	//            entity.HasOne(d => d.CanceledByNavigation).WithMany(p => p.RmatransferCanceledByNavigations).HasConstraintName("FK_RMATransfer_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Rmatransfers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransfer_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RmatransferEntryByNavigations).HasConstraintName("FK_RMATransfer_SecurityUser2");

	//            entity.HasOne(d => d.LocationFromNavigation).WithMany(p => p.RmatransferLocationFromNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransfer_Location");

	//            entity.HasOne(d => d.LocationToNavigation).WithMany(p => p.RmatransferLocationToNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransfer_Location1");
	//        });

	//        modelBuilder.Entity<RmatransferDetail>(entity =>
	//        {
	//            entity.Property(e => e.RmatransferDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RmatransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferDetail_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.RmatransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferDetail_Product");

	//            entity.HasOne(d => d.Rmatransfer).WithMany(p => p.RmatransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferDetail_RMATransfer");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.RmatransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferDetail_UnitType");
	//        });

	//        modelBuilder.Entity<RmatransferDetailSerial>(entity =>
	//        {
	//            entity.Property(e => e.RmatransferDetailSerialId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Product).WithMany(p => p.RmatransferDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferDetailSerial_Product");

	//            entity.HasOne(d => d.RmatransferDetail).WithMany(p => p.RmatransferDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferDetailSerial_RMATransferDetail");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.RmatransferDetailSerials).HasConstraintName("FK_RMATransferDetailSerial_UnitType");
	//        });

	//        modelBuilder.Entity<RmatransferReceive>(entity =>
	//        {
	//            entity.Property(e => e.RmatransferReceiveId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Company).WithMany(p => p.RmatransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferReceive_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.RmatransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferReceive_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.RmatransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferReceive_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.RmatransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_RMATransferReceive_Product");
	//        });

	//        modelBuilder.Entity<SalaryAllowance>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SalaryAllowances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalaryAllowance_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SalaryAllowances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalaryAllowance_SecurityUser");
	//        });

	//        modelBuilder.Entity<SalesCharge>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanOrder).WithMany(p => p.SalesCharges).HasConstraintName("FK_Sales_Charges_ChallanOrder");

	//            entity.HasOne(d => d.Charge).WithMany(p => p.SalesCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Sales_Charges_ChargeType");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SalesCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Sales_Charges_SecurityUser");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Sales_Charges_SalesOrder");
	//        });

	//        modelBuilder.Entity<SalesDeliveryPlan>(entity =>
	//        {
	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesDeliveryPlans)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesDeliveryPlan_SalesOrder");
	//        });

	//        modelBuilder.Entity<SalesDetail>(entity =>
	//        {
	//            entity.Property(e => e.SalesDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.SalesDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesDetail_SalesOrderDetail");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesDetail_SalesOrder");
	//        });

	//        modelBuilder.Entity<SalesDetailAdditionalInformation>(entity =>
	//        {
	//            entity.Property(e => e.SalesDetailAdditionalInformationId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.SalesDetail).WithMany(p => p.SalesDetailAdditionalInformations).HasConstraintName("FK_SalesDetail_AdditionalInformation_SalesDetail");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.SalesDetailAdditionalInformations).HasConstraintName("FK_SalesDetail_AdditionalInformation_SalesOrderDetail");
	//        });

	//        modelBuilder.Entity<SalesDetailCollection>(entity =>
	//        {
	//            entity.HasOne(d => d.Collection).WithMany(p => p.SalesDetailCollections).HasConstraintName("FK_SalesDetail_Collection_Collection");

	//            entity.HasOne(d => d.SalesDetail).WithMany(p => p.SalesDetailCollections).HasConstraintName("FK_SalesDetail_Collection_SalesDetail");
	//        });

	//        modelBuilder.Entity<SalesInvoice>(entity =>
	//        {
	//            entity.Property(e => e.SalesInvoiceId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.BuyerId).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.SalesInvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoice_BiznessEventType");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.SalesInvoiceCancelledByNavigations).HasConstraintName("FK_SalesInvoice_SecurityUser3");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SalesInvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoice_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SalesInvoiceLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoice_Location");

	//            entity.HasOne(d => d.StockLocation).WithMany(p => p.SalesInvoiceStockLocations).HasConstraintName("FK_SalesInvoice_Location1");

	//            entity.HasOne(d => d.User).WithMany(p => p.SalesInvoiceUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoice_SecurityUser");
	//        });

	//        modelBuilder.Entity<SalesInvoiceDetail>(entity =>
	//        {
	//            entity.Property(e => e.SalesInvoiceDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.SalesInvoiceDetails).HasConstraintName("FK_SalesInvoiceDetail_Buyer");

	//            entity.HasOne(d => d.ChallanOrderDetail).WithMany(p => p.SalesInvoiceDetails).HasConstraintName("FK_SalesInvoiceDetail_ChallanOrderDetail");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.SalesInvoiceDetails).HasConstraintName("FK_SalesInvoiceDetail_DiscountType");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.SalesInvoiceDetails).HasConstraintName("FK_SalesInvoiceDetail_PriceType");

	//            entity.HasOne(d => d.Product).WithMany(p => p.SalesInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoiceDetail_Product");

	//            entity.HasOne(d => d.SalesInvoice).WithMany(p => p.SalesInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoiceDetail_SalesInvoice");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.SalesInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoiceDetail_SalesOrderDetail");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.SalesInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesInvoiceDetail_UnitType");
	//        });

	//        modelBuilder.Entity<SalesOrder>(entity =>
	//        {
	//            entity.ToTable("SalesOrder", tb => tb.HasTrigger("TR_AUTO_SETTLEMENT_When_SalesOrder_Update"));

	//            entity.Property(e => e.SalesOrderId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.FullCollected).HasDefaultValueSql("('N')");
	//            entity.Property(e => e.SecurityMoney).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.SalesOrderApprovedByNavigations).HasConstraintName("FK_SalesOrder_SecurityUser2");

	//            entity.HasOne(d => d.BiznessEventForVoucherNavigation).WithMany(p => p.SalesOrders).HasConstraintName("FK_SalesOrder_BiznessEvent");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.SalesOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.SalesOrderCancelledByNavigations).HasConstraintName("FK_SalesOrder_SecurityUser3");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SalesOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Company");

	//            entity.HasOne(d => d.CorpQuotation).WithMany(p => p.SalesOrders).HasConstraintName("FK_SalesOrder_CorpQuotation");

	//            entity.HasOne(d => d.DeliveryFromNavigation).WithMany(p => p.SalesOrderDeliveryFromNavigations).HasConstraintName("FK_SalesOrder_Location1");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.SalesOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Employees");

	//            entity.HasOne(d => d.InvoicedByNavigation).WithMany(p => p.SalesOrderInvoicedByNavigations).HasConstraintName("FK_SalesOrder_SecurityUser4");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SalesOrderLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Location");

	//            entity.HasOne(d => d.PrmApprovedByNavigation).WithMany(p => p.SalesOrderPrmApprovedByNavigations).HasConstraintName("FK_SalesOrder_SecurityUser5");

	//            entity.HasOne(d => d.Project).WithMany(p => p.SalesOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Project");

	//            entity.HasOne(d => d.Quotation).WithMany(p => p.SalesOrders).HasConstraintName("FK_SalesOrder_Quotation");

	//            entity.HasOne(d => d.StockLocation).WithMany(p => p.SalesOrderStockLocations).HasConstraintName("FK_SalesOrder_Location2");

	//            entity.HasOne(d => d.User).WithMany(p => p.SalesOrderUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_SecurityUser");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.SalesOrders).HasConstraintName("FK_SalesOrder_Voucher");
	//        });

	//        modelBuilder.Entity<SalesOrderAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.SalesOrderAttachmentId).HasName("PK__SalesOrd__957DE54F88644A1B");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SalesOrderAttachments).HasConstraintName("FK__SalesOrde__Compa__20EE605B");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SalesOrderAttachments).HasConstraintName("FK__SalesOrde__Entry__1FFA3C22");

	//            entity.HasOne(d => d.LocationNavigation).WithMany(p => p.SalesOrderAttachments).HasConstraintName("FK__SalesOrde__Locat__21E28494");
	//        });

	//        modelBuilder.Entity<SalesOrderCharge>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanOrderDetail).WithMany(p => p.SalesOrderCharges).HasConstraintName("FK_SalesOrder_Charges_ChallanOrderDetail");

	//            entity.HasOne(d => d.Charge).WithMany(p => p.SalesOrderCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Charges_ChargeType");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SalesOrderCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Charges_SecurityUser");

	//            entity.HasOne(d => d.SalesInvoiceDetail).WithMany(p => p.SalesOrderCharges).HasConstraintName("FK_SalesOrder_Charges_SalesInvoiceDetail");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.SalesOrderCharges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Charges_SalesOrderDetail");
	//        });

	//        modelBuilder.Entity<SalesOrderDelivery>(entity =>
	//        {
	//            entity.Property(e => e.SalesOrderDeliveryId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Carrier).WithMany(p => p.SalesOrderDeliveries).HasConstraintName("FK_SalesOrder_Delivery_AllCompany");

	//            entity.HasOne(d => d.ChallanOrder).WithMany(p => p.SalesOrderDeliveries).HasConstraintName("FK_SalesOrder_Delivery_ChallanOrder");

	//            entity.HasOne(d => d.DeliveryByNavigation).WithMany(p => p.SalesOrderDeliveries).HasConstraintName("FK_SalesOrder_Delivery_SecurityUser");

	//            entity.HasOne(d => d.DeliveryFromLocation).WithMany(p => p.SalesOrderDeliveries).HasConstraintName("FK_SalesOrder_Delivery_Location");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.SalesOrderDeliveries).HasConstraintName("FK_SalesOrder_Delivery_Employee");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderDeliveries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Delivery_SalesOrder");
	//        });

	//        modelBuilder.Entity<SalesOrderDetail>(entity =>
	//        {
	//            entity.Property(e => e.SalesOrderDetailId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.SecondaryPrice).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.VatAmount).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.CrmBuyerSurveyDetail).WithMany(p => p.SalesOrderDetails).HasConstraintName("FK__SalesOrde__CRM_B__452BC0D1");

	//            entity.HasOne(d => d.DiscountTakenByNavigation).WithMany(p => p.SalesOrderDetails).HasConstraintName("FK_SalesOrderDetail_SecurityUser");

	//            entity.HasOne(d => d.DiscountType).WithMany(p => p.SalesOrderDetails).HasConstraintName("FK_SalesOrderDetail_DiscountType");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SalesOrderDetails).HasConstraintName("FK__SalesOrde__Locat__1C5EB568");

	//            entity.HasOne(d => d.PriceType).WithMany(p => p.SalesOrderDetails).HasConstraintName("FK_SalesOrderDetail_PriceType");

	//            entity.HasOne(d => d.Product).WithMany(p => p.SalesOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderDetail_Product");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderDetail_SalesOrder");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.SalesOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderDetail_UnitType");
	//        });

	//        modelBuilder.Entity<SalesOrderDetailBonu>(entity =>
	//        {
	//            entity.Property(e => e.BonusSattled).IsFixedLength();

	//            entity.HasOne(d => d.BonusProduct).WithMany(p => p.SalesOrderDetailBonus)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderDetail_Bonus_Product");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.SalesOrderDetailBonus)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderDetail_Bonus_SalesOrderDetail");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.SalesOrderDetailBonus)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderDetail_Bonus_UnitType");
	//        });

	//        modelBuilder.Entity<SalesOrderDetailTax>(entity =>
	//        {
	//            entity.HasOne(d => d.ChallanOrderDetail).WithMany(p => p.SalesOrderDetailTaxes).HasConstraintName("FK_SalesOrderDetail_Tax_ChallanOrderDetail");

	//            entity.HasOne(d => d.SalesInvoiceDetail).WithMany(p => p.SalesOrderDetailTaxes).HasConstraintName("FK_SalesOrderDetail_Tax_SalesInvoiceDetail");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.SalesOrderDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderDetail_Tax_SalesOrderDetail");
	//        });

	//        modelBuilder.Entity<SalesOrderDownTime>(entity =>
	//        {
	//            entity.HasKey(e => e.DownTimeId).HasName("PK__SalesOrd__60A731F3F9801E4B");

	//            entity.Property(e => e.DownTime).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.EntryDate).HasDefaultValueSql("(getdate())");
	//            entity.Property(e => e.TolerenceHour).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.UpTime).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.CrmBuyerSurveyDetail).WithMany(p => p.SalesOrderDownTimes).HasConstraintName("FK__SalesOrde__CRM_B__48FC51B5");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SalesOrderDownTimes).HasConstraintName("FK__SalesOrde__Entry__56C06127");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderDownTimes).HasConstraintName("FK__SalesOrde__Sales__51FBAC0A");
	//        });

	//        modelBuilder.Entity<SalesOrderExchange>(entity =>
	//        {
	//            entity.HasKey(e => e.SalesOrderExchangeId).HasName("PK__SalesOrd__C252107EFB0F487F");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SalesOrderExchanges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Exchange_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SalesOrderExchanges)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Exchange_EntryBy");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderExchanges).HasConstraintName("FK_SalesOrder_Exchange_SalesOrderId");

	//            entity.HasOne(d => d.SalesReturn).WithMany(p => p.SalesOrderExchanges).HasConstraintName("FK_SalesOrder_Exchange_SalesReturnId");
	//        });

	//        modelBuilder.Entity<SalesOrderHire>(entity =>
	//        {
	//            entity.HasOne(d => d.Product).WithMany(p => p.SalesOrderHires).HasConstraintName("FK_SalesOrder_Hire_Product");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderHires)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_Hire_SalesOrder");
	//        });

	//        modelBuilder.Entity<SalesOrderHirePaymentSchedule>(entity =>
	//        {
	//            entity.HasOne(d => d.Product).WithMany(p => p.SalesOrderHirePaymentSchedules).HasConstraintName("FK_SalesOrder_HirePaymentSchedule_Product");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderHirePaymentSchedules)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_HirePaymentSchedule_SalesOrder");
	//        });

	//        modelBuilder.Entity<SalesOrderIsp>(entity =>
	//        {
	//            entity.HasKey(e => e.SalesOrderIspid).HasName("PK__SalesOrd__B50A2689A89ABFDA");

	//            entity.Property(e => e.DownTimeAmount).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.DownTimeHour).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.SalesOrderDetail).WithMany(p => p.SalesOrderIsps).HasConstraintName("FK__SalesOrde__Sales__48082D7C");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderIsps).HasConstraintName("FK__SalesOrde__Sales__599CCDD2");
	//        });

	//        modelBuilder.Entity<SalesOrderNo>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SalesOrderNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderNo_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.SalesOrderNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderNo_Country");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SalesOrderNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrderNo_Location");
	//        });

	//        modelBuilder.Entity<SalesOrderOrderMonitoring>(entity =>
	//        {
	//            entity.Property(e => e.SalesOrderMonitoringId).ValueGeneratedNever();

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderOrderMonitorings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_OMS_SalesOrderId");
	//        });

	//        modelBuilder.Entity<SalesOrderPo>(entity =>
	//        {
	//            entity.Property(e => e.SalesOrderPosid).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesOrderPos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesOrder_POS_SalesOrder");
	//        });

	//        modelBuilder.Entity<SalesOrderProposedPaymentTerm>(entity =>
	//        {
	//            entity.Property(e => e.SalesOrderProposedPaymentTermsId).ValueGeneratedNever();
	//        });

	//        modelBuilder.Entity<SalesReturn>(entity =>
	//        {
	//            entity.ToTable("SalesReturn", tb => tb.HasTrigger("TR_AUTO_SETTLEMENT_When_SalesReturn_Approved"));

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.SalesReturnApprovedByNavigations).HasConstraintName("FK_SalesReturn_SecurityUser");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.SalesReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturn_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.SalesReturnCancelledByNavigations).HasConstraintName("FK_SalesReturn_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SalesReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturn_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SalesReturnLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturn_Location");

	//            entity.HasOne(d => d.NewSalesOrder).WithMany(p => p.SalesReturns).HasConstraintName("FK_SalesReturn_SalesOrder");

	//            entity.HasOne(d => d.Project).WithMany(p => p.SalesReturns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturn_Project");

	//            entity.HasOne(d => d.Reason).WithMany(p => p.SalesReturns).HasConstraintName("FK_SalesReturn_Reason");

	//            entity.HasOne(d => d.StockLocation).WithMany(p => p.SalesReturnStockLocations).HasConstraintName("FK_SalesReturn_Location1");

	//            entity.HasOne(d => d.User).WithMany(p => p.SalesReturnUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturn_SecurityUser2");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.SalesReturns).HasConstraintName("FK_SalesReturn_Voucher");
	//        });

	//        modelBuilder.Entity<SalesReturnDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Location).WithMany(p => p.SalesReturnDetails).HasConstraintName("FK__SalesRetu__Locat__1B6A912F");

	//            entity.HasOne(d => d.Product).WithMany(p => p.SalesReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturnDetail_Product");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.SalesReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturnDetail_SalesOrder");

	//            entity.HasOne(d => d.SalesReturn).WithMany(p => p.SalesReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturnDetail_SalesReturn");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.SalesReturnDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturnDetail_UnitType");
	//        });

	//        modelBuilder.Entity<SalesReturnDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.SalesReturnDetail).WithMany(p => p.SalesReturnDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturnDetailSerial_SalesReturnDetail");

	//            entity.HasOne(d => d.SalesReturn).WithMany(p => p.SalesReturnDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SalesReturnDetailSerial_SalesReturn");
	//        });

	//        modelBuilder.Entity<SalesReturnDetailTax>(entity =>
	//        {
	//            entity.HasKey(e => e.SalesReturnDetailTaxId).HasName("PK__SalesRet__1377D03617DFB15B");

	//            entity.HasOne(d => d.ChallanOrderDetail).WithMany(p => p.SalesReturnDetailTaxes).HasConstraintName("FK__SalesRetu__Chall__59E7B1EC");

	//            entity.HasOne(d => d.SalesReturnDetail).WithMany(p => p.SalesReturnDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SalesRetu__Sales__57FF697A");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.SalesReturnDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SalesRetu__TaxId__58F38DB3");
	//        });

	//        modelBuilder.Entity<SalesTeam>(entity =>
	//        {
	//            entity.HasKey(e => e.SalesTeamId).HasName("PK__SalesTea__54E5F61C2F03CD5F");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SalesTeams)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SalesTeam__Compa__5CE34ED1");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SalesTeams)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SalesTeam__Locat__5DD7730A");
	//        });

	//        modelBuilder.Entity<SecretQuestion>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SecretQuestions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecretQuestion_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SecretQuestions).HasConstraintName("FK_SecretQuestion_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityActivityUserAccountsHead>(entity =>
	//        {
	//            entity.HasOne(d => d.Accounts).WithMany(p => p.SecurityActivityUserAccountsHeads).HasConstraintName("FK_SecurityActivity_UserAccountsHead_Accounts");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityActivityUserAccountsHeads)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityActivity_UserAccountsHead_Company");

	//            entity.HasOne(d => d.User).WithMany(p => p.SecurityActivityUserAccountsHeads).HasConstraintName("FK_SecurityActivity_UserAccountsHead_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityActivityUserBgpm>(entity =>
	//        {
	//            entity.Property(e => e.SecuirtyActivityUserBgpmid).ValueGeneratedNever();

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.SecurityActivityUserBgpms).HasConstraintName("FK_SecurityActivity_UserBGPM_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityActivityUserBgpms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityActivity_UserBGPM_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SecurityActivityUserBgpms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityActivity_UserBGPM_Location");

	//            entity.HasOne(d => d.PaymentMode).WithMany(p => p.SecurityActivityUserBgpms).HasConstraintName("FK_SecurityActivity_UserBGPM_PaymentMode");

	//            entity.HasOne(d => d.User).WithMany(p => p.SecurityActivityUserBgpms).HasConstraintName("FK_SecurityActivity_UserBGPM_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityActivityUserBuyerBe>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.SecurityActivityUserBuyerBes).HasConstraintName("FK_SecurityActivity_UserBuyerBE_BiznessEvent");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.SecurityActivityUserBuyerBes).HasConstraintName("FK_SecurityActivity_UserBuyerBE_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityActivityUserBuyerBes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityActivity_UserBuyerBE_Company");

	//            entity.HasOne(d => d.User).WithMany(p => p.SecurityActivityUserBuyerBes).HasConstraintName("FK_SecurityActivity_UserBuyerBE_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityActivityUserProductGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityActivityUserProductGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityActivity_UserProductGroup_Company");

	//            entity.HasOne(d => d.ProductGroup).WithMany(p => p.SecurityActivityUserProductGroups).HasConstraintName("FK_SecurityActivity_UserProductGroup_ProductGroup");

	//            entity.HasOne(d => d.User).WithMany(p => p.SecurityActivityUserProductGroups).HasConstraintName("FK_SecurityActivity_UserProductGroup_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityMenu>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.SecurityMenus).HasConstraintName("FK_SecurityMenu_BiznessEvent");

	//            entity.HasOne(d => d.Module).WithMany(p => p.SecurityMenus)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityMenu_SecurityModule");
	//        });

	//        modelBuilder.Entity<SecurityMenuAudit>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.SecurityMenuAudits).HasConstraintName("FK_SecurityMenuAudit_BiznessEvent");

	//            entity.HasOne(d => d.Module).WithMany(p => p.SecurityMenuAudits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityMenuAudit_SecurityModule");

	//            entity.HasOne(d => d.SecurityMenu).WithMany(p => p.SecurityMenuAudits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityMenuAudit_SecurityMenu");
	//        });

	//        modelBuilder.Entity<SecurityMenuBiznessEvent>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.SecurityMenuBiznessEvents).HasConstraintName("FK_SecurityMenuBiznessEvent_BiznessEvent");

	//            entity.HasOne(d => d.Menu).WithMany(p => p.SecurityMenuBiznessEvents).HasConstraintName("FK_SecurityMenuBiznessEvent_SecurityMenu");
	//        });

	//        modelBuilder.Entity<SecurityMenuVersion>(entity =>
	//        {
	//            entity.Property(e => e.SecurityMenuVersionId).ValueGeneratedNever();
	//            entity.Property(e => e.VersionSerial).ValueGeneratedOnAdd();
	//        });

	//        modelBuilder.Entity<SecurityReport>(entity =>
	//        {
	//            entity.HasKey(e => e.SecurityReportId).HasName("PK__Security__AC4574C7567B226F");

	//            entity.HasOne(d => d.ReportModule).WithMany(p => p.SecurityReports).HasConstraintName("FK_SecurityReport_ReportModuleId");
	//        });

	//        modelBuilder.Entity<SecurityReportLevel>(entity =>
	//        {
	//            entity.HasKey(e => e.SecurityReportLevelId).HasName("PK__Security__3D7CDCF210BC90E5");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityReportLevels).HasConstraintName("FK_SecurityReportLevel_CompanyId");

	//            entity.HasOne(d => d.Level).WithMany(p => p.SecurityReportLevels).HasConstraintName("FK_SecurityReportLevel_LevelId");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SecurityReportLevels).HasConstraintName("FK_SecurityReportLevel_LocationId");

	//            entity.HasOne(d => d.SecurityReport).WithMany(p => p.SecurityReportLevels).HasConstraintName("FK_SecurityReportLevel_SecurityReportId");
	//        });

	//        modelBuilder.Entity<SecurityReportModule>(entity =>
	//        {
	//            entity.HasKey(e => e.ReportModuleId).HasName("PK__Security__78F124DADB6A9C62");
	//        });

	//        modelBuilder.Entity<SecurityReportUser>(entity =>
	//        {
	//            entity.HasKey(e => e.SecurityReportUserId).HasName("PK__Security__422D7BD15473CEA5");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityReportUsers).HasConstraintName("FK_SecurityReportUser_CompanyId");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SecurityReportUsers).HasConstraintName("FK_SecurityReportUser_LocationId");

	//            entity.HasOne(d => d.SecurityReport).WithMany(p => p.SecurityReportUsers).HasConstraintName("FK_SecurityReportUser_SecurityReportId");

	//            entity.HasOne(d => d.SecurityUser).WithMany(p => p.SecurityReportUsers).HasConstraintName("FK_SecurityReportUser_SecurityUserId");
	//        });

	//        modelBuilder.Entity<SecurityUser>(entity =>
	//        {
	//            entity.Property(e => e.Active).IsFixedLength();

	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_Company");

	//            entity.HasOne(d => d.Department).WithMany(p => p.SecurityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_Department");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.SecurityUsers).HasConstraintName("FK_SecurityUser_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.InverseEntryByNavigation).HasConstraintName("FK_SecurityUser_SecurityUser");

	//            entity.HasOne(d => d.Level).WithMany(p => p.SecurityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_Level");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SecurityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_Location");

	//            entity.HasOne(d => d.SecretQuestion).WithMany(p => p.SecurityUsers).HasConstraintName("FK_SecurityUser_SecretQuestion");
	//        });

	//        modelBuilder.Entity<SecurityUserAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.SecurityUserAttachmentId).HasName("PK__Security__EEFD5C23856F8532");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SecurityUserAttachmentEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SecurityU__Entry__2FBC6DF6");

	//            entity.HasOne(d => d.SecurityUserNavigation).WithMany(p => p.SecurityUserAttachmentSecurityUserNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SecurityU__Secur__2EC849BD");
	//        });

	//        modelBuilder.Entity<SecurityUserDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityUserDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUserDetail_Company");

	//            entity.HasOne(d => d.SecurityUser).WithMany(p => p.SecurityUserDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUserDetail_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityUserDetailLocation>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityUserDetailLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUserDetailLocation_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SecurityUserDetailLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUserDetailLocation_Location");

	//            entity.HasOne(d => d.SecurityUser).WithMany(p => p.SecurityUserDetailLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUserDetailLocation_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityUserMacaddress>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityUserMacaddresses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_MACAddress_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SecurityUserMacaddressEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_MACAddress_SecurityUser1");

	//            entity.HasOne(d => d.SecurityUser).WithMany(p => p.SecurityUserMacaddressSecurityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_MACAddress_SecurityUser");
	//        });

	//        modelBuilder.Entity<SecurityUserOtpassword>(entity =>
	//        {
	//            entity.Property(e => e.SecurityUserOtpid).ValueGeneratedNever();

	//            entity.HasOne(d => d.Company).WithMany(p => p.SecurityUserOtpasswords)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_OTPPassword_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SecurityUserOtpasswordEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_OTPPassword_SecurityUser1");

	//            entity.HasOne(d => d.SecurityUser).WithMany(p => p.SecurityUserOtpasswordSecurityUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SecurityUser_OTPPassword_SecurityUser");
	//        });

	//        modelBuilder.Entity<ServiceCall>(entity =>
	//        {
	//            entity.HasKey(e => e.ServiceCallId).HasName("PK__Service___9BA67A39E146BD18");

	//            entity.Property(e => e.VoiceChatPath).IsFixedLength();

	//            entity.HasOne(d => d.Company).WithMany(p => p.ServiceCalls).HasConstraintName("FK__Service_C__Compa__22EC82BD");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ServiceCalls).HasConstraintName("FK__Service_C__Locat__21F85E84");
	//        });

	//        modelBuilder.Entity<ServiceUpgradeDowngrade>(entity =>
	//        {
	//            entity.HasKey(e => e.ServiceUpgradeDowngradeId).HasName("PK__ServiceU__F6C8345154284CF6");

	//            entity.Property(e => e.EntryDate).HasDefaultValueSql("(getdate())");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ServiceUpgradeDowngrades).HasConstraintName("FK_ServiceUpgradeDowngrade_ApprovedBy");

	//            entity.HasOne(d => d.Company).WithMany(p => p.ServiceUpgradeDowngrades).HasConstraintName("FK__ServiceUp__Compa__7FC276BA");

	//            entity.HasOne(d => d.CrmBuyerSurveyDetail).WithMany(p => p.ServiceUpgradeDowngrades).HasConstraintName("FK__ServiceUp__CRM_B__7DDA2E48");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ServiceUpgradeDowngrades).HasConstraintName("FK__ServiceUp__Locat__00B69AF3");

	//            entity.HasOne(d => d.Product).WithMany(p => p.ServiceUpgradeDowngrades).HasConstraintName("FK__ServiceUp__Produ__7ECE5281");
	//        });

	//        modelBuilder.Entity<Size>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.Sizes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Size_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Sizes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Size_SecurityUser");
	//        });

	//        modelBuilder.Entity<Sla>(entity =>
	//        {
	//            entity.HasKey(e => e.Slaid).HasName("PK__SLA__2848A209236A9F15");

	//            entity.Property(e => e.MaximumDiscountTime).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.ServiceEnsureTime).HasDefaultValueSql("((0))");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.Slas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SLA__BuyerId__35C981B0");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.SlaCancelledByNavigations).HasConstraintName("FK__SLA__CancelledBy__37B1CA22");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Slas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SLA__CompanyId__38A5EE5B");

	//            entity.HasOne(d => d.CrmBuyerSurveyDetail).WithMany(p => p.Slas).HasConstraintName("FK__SLA__CRM_BuyerSu__461FE50A");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SlaEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SLA__EntryBy__36BDA5E9");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Slas)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SLA__LocationId__399A1294");

	//            entity.HasOne(d => d.SalesOrder).WithMany(p => p.Slas).HasConstraintName("FK__SLA__SalesOrderI__230BB2F7");
	//        });

	//        modelBuilder.Entity<Sladay>(entity =>
	//        {
	//            entity.HasKey(e => e.SladaysId).HasName("PK__SLADays__1C8E02DBB398B372");

	//            entity.HasOne(d => d.Sla).WithMany(p => p.Sladays)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SLADays__SLAId__3E5EC7B1");
	//        });

	//        modelBuilder.Entity<SpareAddOn>(entity =>
	//        {
	//            entity.HasKey(e => e.SpareAddOnId).HasName("PK__SpareAdd__AE69A41663D4EA16");

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.SpareAddOns).HasConstraintName("FK__SpareAddO__Accou__4595D525");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SpareAddOns).HasConstraintName("FK__SpareAddO__Entry__477E1D97");

	//            entity.HasOne(d => d.FixedAsset).WithMany(p => p.SpareAddOns)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SpareAddO__Fixed__44A1B0EC");

	//            entity.HasOne(d => d.Product).WithMany(p => p.SpareAddOns).HasConstraintName("FK__SpareAddO__Produ__4689F95E");
	//        });

	//        modelBuilder.Entity<StockAdjustment>(entity =>
	//        {
	//            entity.Property(e => e.StockAdjustmentId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.AdjustmentType).HasComment("A = Addition\r\nS = Subtraction");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.StockAdjustmentApprovedByNavigations).HasConstraintName("FK_StockAdjustment_SecurityUser");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.StockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustment_BiznessEventType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.StockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustment_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockAdjustmentEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustment_SecurityUser1");

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockAdjustmentLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustment_Location");

	//            entity.HasOne(d => d.Project).WithMany(p => p.StockAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustment_Project");

	//            entity.HasOne(d => d.StockLocation).WithMany(p => p.StockAdjustmentStockLocations).HasConstraintName("FK_StockAdjustment_Location1");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.StockAdjustments).HasConstraintName("FK_StockAdjustment_Voucher");
	//        });

	//        modelBuilder.Entity<StockAdjustmentDetail>(entity =>
	//        {
	//            entity.Property(e => e.StockAdjustmentDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustmentDetail_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockAdjustmentDetails).HasConstraintName("FK__StockAdju__Locat__1F3B2213");

	//            entity.HasOne(d => d.Product).WithMany(p => p.StockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustmentDetail_Product");

	//            entity.HasOne(d => d.StockAdjustment).WithMany(p => p.StockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustmentDetail_StockAdjustment");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.StockAdjustmentDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustmentDetail_UnitType");
	//        });

	//        modelBuilder.Entity<StockAdjustmentDetailSerial>(entity =>
	//        {
	//            entity.Property(e => e.StockAdjustmentDetailSerialId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.StockAdjustmentDetail).WithMany(p => p.StockAdjustmentDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockAdjustmentDetailSerial_StockAdjustmentDetail");
	//        });

	//        modelBuilder.Entity<StockInTransit>(entity =>
	//        {
	//            entity.Property(e => e.StockInTransitId).ValueGeneratedNever();

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.StockInTransits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_BiznessEventType");

	//            entity.HasOne(d => d.ChildLocationFrom).WithMany(p => p.StockInTransitChildLocationFroms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_Location1");

	//            entity.HasOne(d => d.ChildLocationTo).WithMany(p => p.StockInTransitChildLocationTos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_Location3");

	//            entity.HasOne(d => d.Company).WithMany(p => p.StockInTransits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockInTransits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_SecurityUser");

	//            entity.HasOne(d => d.LocationFrom).WithMany(p => p.StockInTransitLocationFroms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_Location");

	//            entity.HasOne(d => d.LocationTo).WithMany(p => p.StockInTransitLocationTos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_Location2");

	//            entity.HasOne(d => d.Project).WithMany(p => p.StockInTransits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_Project");

	//            entity.HasOne(d => d.StockTransferInvoice).WithMany(p => p.StockInTransits)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransit_StockTransferInvoice");
	//        });

	//        modelBuilder.Entity<StockInTransitDetail>(entity =>
	//        {
	//            entity.Property(e => e.StockInTransitDetailId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockInTransitDetails).HasConstraintName("FK__StockInTr__Locat__188E2484");

	//            entity.HasOne(d => d.Product).WithMany(p => p.StockInTransitDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransitDetail_Product");

	//            entity.HasOne(d => d.StockInTransit).WithMany(p => p.StockInTransitDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransitDetail_StockInTransit");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.StockInTransitDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransitDetail_UnitType");
	//        });

	//        modelBuilder.Entity<StockInTransitNo>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.StockInTransitNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransitNo_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockInTransitNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransitNo_Location");
	//        });

	//        modelBuilder.Entity<StockInTransitSerial>(entity =>
	//        {
	//            entity.Property(e => e.StockInTransitSerialId).ValueGeneratedNever();

	//            entity.HasOne(d => d.StockInTransitDetail).WithMany(p => p.StockInTransitSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockInTransitSerial_StockInTransitDetail");
	//        });

	//        modelBuilder.Entity<StockTransfer>(entity =>
	//        {
	//            entity.Property(e => e.StockTransferId).HasDefaultValueSql("(newid())");
	//            entity.Property(e => e.StockFrom).HasComment("Current = C\r\nBed = B\r\nRMA = R\r\nLIM = L");
	//            entity.Property(e => e.StockTo).HasComment("Current = C\r\nBed = B\r\nRMA = R\r\nLIM = L");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.StockTransferApprovedByNavigations).HasConstraintName("FK_StockTransfer_SecurityUser");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.StockTransfers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransfer_BiznessEventType");

	//            entity.HasOne(d => d.CanceledByNavigation).WithMany(p => p.StockTransferCanceledByNavigations).HasConstraintName("FK_StockTransfer_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.StockTransfers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransfer_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockTransferEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransfer_SecurityUser3");

	//            entity.HasOne(d => d.Project).WithMany(p => p.StockTransfers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransfer_Project");

	//            entity.HasOne(d => d.TransferFromNavigation).WithMany(p => p.StockTransferTransferFromNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransfer_Location");

	//            entity.HasOne(d => d.TransferReceivedByNavigation).WithMany(p => p.StockTransferTransferReceivedByNavigations).HasConstraintName("FK_StockTransfer_SecurityUser1");

	//            entity.HasOne(d => d.TransferToNavigation).WithMany(p => p.StockTransferTransferToNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransfer_Location1");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.StockTransfers).HasConstraintName("FK_StockTransfer_Voucher");
	//        });

	//        modelBuilder.Entity<StockTransferDetail>(entity =>
	//        {
	//            entity.Property(e => e.StockTransferDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockTransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferDetail_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockTransferDetails).HasConstraintName("FK__StockTran__Locat__1E46FDDA");

	//            entity.HasOne(d => d.Product).WithMany(p => p.StockTransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferDetail_Product");

	//            entity.HasOne(d => d.StockTransfer).WithMany(p => p.StockTransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferDetail_StockTransfer");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.StockTransferDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferDetail_UnitType");
	//        });

	//        modelBuilder.Entity<StockTransferDetailTax>(entity =>
	//        {
	//            entity.HasKey(e => e.StockTransferDetailTaxId).HasName("PK__StockTra__EE5C5DBC3F414A76");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.StockTransferDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferDetail_Tax_SecurityUser");

	//            entity.HasOne(d => d.StockTransferDetail).WithMany(p => p.StockTransferDetailTaxes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferDetail_Tax_StockTransferDetail");
	//        });

	//        modelBuilder.Entity<StockTransferInvoice>(entity =>
	//        {
	//            entity.Property(e => e.StockTransferInvoiceId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.StockTransferInvoiceApprovedByNavigations).HasConstraintName("FK_StockTransferInvoice_SecurityUser");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.StockTransferInvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_BiznessEventType");

	//            entity.HasOne(d => d.CanceledByNavigation).WithMany(p => p.StockTransferInvoiceCanceledByNavigations).HasConstraintName("FK_StockTransferInvoice_SecurityUser2");

	//            entity.HasOne(d => d.ChildLocationFrom).WithMany(p => p.StockTransferInvoiceChildLocationFroms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_Location1");

	//            entity.HasOne(d => d.ChildLocationTo).WithMany(p => p.StockTransferInvoiceChildLocationTos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_Location3");

	//            entity.HasOne(d => d.Company).WithMany(p => p.StockTransferInvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockTransferInvoiceEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_SecurityUser3");

	//            entity.HasOne(d => d.Project).WithMany(p => p.StockTransferInvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_Project");

	//            entity.HasOne(d => d.StockTransfer).WithMany(p => p.StockTransferInvoices)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_StockTransfer");

	//            entity.HasOne(d => d.TransferFromNavigation).WithMany(p => p.StockTransferInvoiceTransferFromNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_Location");

	//            entity.HasOne(d => d.TransferReceivedByNavigation).WithMany(p => p.StockTransferInvoiceTransferReceivedByNavigations).HasConstraintName("FK_StockTransferInvoice_SecurityUser1");

	//            entity.HasOne(d => d.TransferToNavigation).WithMany(p => p.StockTransferInvoiceTransferToNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoice_Location2");
	//        });

	//        modelBuilder.Entity<StockTransferInvoiceDetail>(entity =>
	//        {
	//            entity.Property(e => e.StockTransferInvoiceDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockTransferInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceDetail_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockTransferInvoiceDetails).HasConstraintName("FK__StockTran__Locat__1D52D9A1");

	//            entity.HasOne(d => d.Product).WithMany(p => p.StockTransferInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceDetail_Product");

	//            entity.HasOne(d => d.StockTransferInvoice).WithMany(p => p.StockTransferInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceDetail_StockTransferInvoice");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.StockTransferInvoiceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceDetail_UnitType");
	//        });

	//        modelBuilder.Entity<StockTransferInvoiceDetailSerial>(entity =>
	//        {
	//            entity.HasKey(e => e.StockTransferInvoiceDetailSerialId).HasName("PK_StockTransferDetailSerial");

	//            entity.Property(e => e.StockTransferInvoiceDetailSerialId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.StockTransferInvoiceDetail).WithMany(p => p.StockTransferInvoiceDetailSerials).HasConstraintName("FK_StockTransferInvoiceDetailSerial_StockTransferInvoiceDetail");

	//            entity.HasOne(d => d.StockTransferInvoice).WithMany(p => p.StockTransferInvoiceDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceDetailSerial_StockTransferInvoice");
	//        });

	//        modelBuilder.Entity<StockTransferInvoiceNo>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.StockTransferInvoiceNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceNo_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.StockTransferInvoiceNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceNo_Country");

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockTransferInvoiceNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferInvoiceNo_Location");
	//        });

	//        modelBuilder.Entity<StockTransferReceive>(entity =>
	//        {
	//            entity.Property(e => e.StockTransferReceiveId).ValueGeneratedNever();

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.StockTransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_BiznessEventType");

	//            entity.HasOne(d => d.ChildLocationFrom).WithMany(p => p.StockTransferReceiveChildLocationFroms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_Location1");

	//            entity.HasOne(d => d.ChildLocationTo).WithMany(p => p.StockTransferReceiveChildLocationTos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_Location3");

	//            entity.HasOne(d => d.Company).WithMany(p => p.StockTransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.StockTransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_SecurityUser");

	//            entity.HasOne(d => d.LocationFrom).WithMany(p => p.StockTransferReceiveLocationFroms)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_Location");

	//            entity.HasOne(d => d.LocationTo).WithMany(p => p.StockTransferReceiveLocationTos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_Location2");

	//            entity.HasOne(d => d.Project).WithMany(p => p.StockTransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_Project");

	//            entity.HasOne(d => d.StockInTransit).WithMany(p => p.StockTransferReceives)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceive_StockInTransit");
	//        });

	//        modelBuilder.Entity<StockTransferReceiveDetail>(entity =>
	//        {
	//            entity.Property(e => e.StockTransferReceiveDetailId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockTransferReceiveDetails).HasConstraintName("FK__StockTran__Locat__198248BD");

	//            entity.HasOne(d => d.Product).WithMany(p => p.StockTransferReceiveDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceiveDetail_Product");

	//            entity.HasOne(d => d.StockTransferReceive).WithMany(p => p.StockTransferReceiveDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceiveDetail_StockTransferReceive");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.StockTransferReceiveDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceiveDetail_UnitType");
	//        });

	//        modelBuilder.Entity<StockTransferReceiveNo>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.StockTransferReceiveNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceiveNo_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.StockTransferReceiveNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceiveNo_Location");
	//        });

	//        modelBuilder.Entity<StockTransferReceiveSerial>(entity =>
	//        {
	//            entity.Property(e => e.StockTransferReceiveSerialId).ValueGeneratedNever();

	//            entity.HasOne(d => d.StockTransferReceiveDetail).WithMany(p => p.StockTransferReceiveSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_StockTransferReceiveSerial_StockTransferReceiveDetail");
	//        });

	//        modelBuilder.Entity<StockTransit>(entity =>
	//        {
	//            entity.Property(e => e.StrStatus).HasDefaultValueSql("('TRN')");
	//        });

	//        modelBuilder.Entity<SubGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SubGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubGroup_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SubGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubGroup_SecurityUser");
	//        });

	//        modelBuilder.Entity<SubsidiaryAccount>(entity =>
	//        {
	//            entity.HasOne(d => d.AccGroup).WithMany(p => p.SubsidiaryAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubsidiaryAccount_AccGroup");

	//            entity.HasOne(d => d.AccSubGroup).WithMany(p => p.SubsidiaryAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubsidiaryAccount_AccSubGroup");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SubsidiaryAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubsidiaryAccount_Company");

	//            entity.HasOne(d => d.ControlAccount).WithMany(p => p.SubsidiaryAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubsidiaryAccount_ControlAccount");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SubsidiaryAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubsidiaryAccount_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SubsidiaryAccounts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SubsidiaryAccount_Location");
	//        });

	//        modelBuilder.Entity<Supplier>(entity =>
	//        {
	//            entity.HasOne(d => d.AsCompany).WithMany(p => p.SupplierAsCompanies).HasConstraintName("FK_Supplier_Company1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SupplierCompanies)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Supplier_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.SupplierCountries)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Supplier_Country1");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.Suppliers).HasConstraintName("FK_Supplier_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.Suppliers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Supplier_SecurityUser");

	//            entity.HasOne(d => d.Group).WithMany(p => p.Suppliers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Supplier_SupplierGroup");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Suppliers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Supplier_Location");

	//            entity.HasOne(d => d.PersonalCountry).WithMany(p => p.SupplierPersonalCountries).HasConstraintName("FK_Supplier_Country");

	//            entity.HasOne(d => d.Profession).WithMany(p => p.Suppliers).HasConstraintName("FK_Supplier_Profession");
	//        });

	//        modelBuilder.Entity<SupplierGroup>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SupplierGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SupplierGroup_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SupplierGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SupplierGroup_SecurityUser");
	//        });

	//        modelBuilder.Entity<SupplierMonthlyBalance>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.SupplierMonthlyBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SupplierMonthlyBalance_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.SupplierMonthlyBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SupplierMonthlyBalance_SecurityUser");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierMonthlyBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SupplierMonthlyBalance_Supplier");
	//        });

	//        modelBuilder.Entity<SupportTicketAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketAttachmentId).HasName("PK__SupportT__8387FF53B8B5EDED");

	//            entity.HasOne(d => d.AttachmentFiles).WithMany(p => p.SupportTicketAttachments).HasConstraintName("FK__SupportTi__Attac__110CFE4D");

	//            entity.HasOne(d => d.SupportTicketing).WithMany(p => p.SupportTicketAttachments).HasConstraintName("FK__SupportTi__Suppo__1018DA14");
	//        });

	//        modelBuilder.Entity<SupportTicketComment>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketCommentId).HasName("PK__SupportT__ADD30323DF5E8B07");

	//            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SupportTicketComments).HasConstraintName("FK_Buyer_Unverified_Buyer_UnverifiedId");

	//            entity.HasOne(d => d.CreatedBy1).WithMany(p => p.SupportTicketComments).HasConstraintName("FK__SupportTi__Creat__14DD8F31");

	//            entity.HasOne(d => d.ParentTicket).WithMany(p => p.SupportTicketComments).HasConstraintName("FK__SupportTi__Paren__13E96AF8");

	//            entity.HasOne(d => d.SupportTicketStatus).WithMany(p => p.SupportTicketComments).HasConstraintName("FK__SupportTi__Suppo__15D1B36A");
	//        });

	//        modelBuilder.Entity<SupportTicketPriorty>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketPriortyId).HasName("PK__SupportT__F5E1B2876ED4084B");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SupportTicketPriorties)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SupportTi__Compa__7FE2724B");
	//        });

	//        modelBuilder.Entity<SupportTicketStatus>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketStatusId).HasName("PK__SupportT__2381ADF3A44399D0");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SupportTicketStatuses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SupportTi__Compa__7D0605A0");
	//        });

	//        modelBuilder.Entity<SupportTicketSubject>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketSubjectId).HasName("PK__SupportT__2B9C0793D7F78B29");
	//        });

	//        modelBuilder.Entity<SupportTicketType>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketTypeId).HasName("PK__SupportT__B435A88EDA3101D7");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SupportTicketTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SupportTi__Compa__7A2998F5");
	//        });

	//        modelBuilder.Entity<SupportTicketing>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketingId).HasName("PK__SupportT__3E9416E23E46585E");

	//            entity.HasOne(d => d.AssignedToNavigation).WithMany(p => p.SupportTicketings).HasConstraintName("FK__SupportTi__Assig__0D3C6D69");

	//            entity.HasOne(d => d.BuyerUnverified).WithMany(p => p.SupportTicketings).HasConstraintName("FK__SupportTi__Unver__0877B84C");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SupportTicketings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__SupportTi__Compa__096BDC85");

	//            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SupportTicketings).HasConstraintName("FK__SupportTi__Creat__0C484930");

	//            entity.HasOne(d => d.SupportTicketPriorty).WithMany(p => p.SupportTicketings).HasConstraintName("FK_SupportTicketing_TicketPriortyId");

	//            entity.HasOne(d => d.SupportTicketStatus).WithMany(p => p.SupportTicketings).HasConstraintName("FK__SupportTi__Suppo__0B5424F7");

	//            entity.HasOne(d => d.SupportTicketSubject).WithMany(p => p.SupportTicketings).HasConstraintName("FK_SupportTicketSubject_SupportTicketSubjectId_SupportSubjectId");

	//            entity.HasOne(d => d.SupportTicketType).WithMany(p => p.SupportTicketings).HasConstraintName("FK__SupportTi__Suppo__0A6000BE");
	//        });

	//        modelBuilder.Entity<SupportTicketingChangeLog>(entity =>
	//        {
	//            entity.HasKey(e => e.SupportTicketingChangeLogId).HasName("PK__SupportT__3445697BEAB87D3A");

	//            entity.HasOne(d => d.AssignedToNavigation).WithMany(p => p.SupportTicketingChangeLogAssignedToNavigations).HasConstraintName("FK_ChangLog_Buyer_Unverified_BuyerUnverifiedId_AssignedTo");

	//            entity.HasOne(d => d.BuyerUnverified).WithMany(p => p.SupportTicketingChangeLogBuyerUnverifieds).HasConstraintName("FK_ChangLog_Buyer_Unverified_Buyer_UnverifiedId");

	//            entity.HasOne(d => d.SupportTicketPriorty).WithMany(p => p.SupportTicketingChangeLogs).HasConstraintName("FK_ChangLog_SupportTicketPriorty_SupportTicketPriortyId");

	//            entity.HasOne(d => d.SupportTicketStatus).WithMany(p => p.SupportTicketingChangeLogs).HasConstraintName("FK_ChangLog_SupportTicketStatus_SupportTicketStatusId");

	//            entity.HasOne(d => d.SupportTicketType).WithMany(p => p.SupportTicketingChangeLogs).HasConstraintName("FK_ChangLog_SupportTicketType_SupportTicketTypeId");
	//        });

	//        modelBuilder.Entity<SurveyNo>(entity =>
	//        {
	//            entity.HasKey(e => e.SurveyNoId).HasName("PK__SurveyNo__148714918CBD74D2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.SurveyNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SurveyNo_Company");

	//            entity.HasOne(d => d.Country).WithMany(p => p.SurveyNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SurveyNo_Country");

	//            entity.HasOne(d => d.Location).WithMany(p => p.SurveyNos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_SurveyNo_Location");
	//        });

	//        modelBuilder.Entity<TargetBuyer>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.TargetBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_Buyer_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TargetBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_Buyer_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TargetBuyers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_Buyer_SecurityUser");
	//        });

	//        modelBuilder.Entity<TargetBuyerProduct>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.TargetBuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_BuyerProduct_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TargetBuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_BuyerProduct_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TargetBuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_BuyerProduct_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.TargetBuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_BuyerProduct_Product");
	//        });

	//        modelBuilder.Entity<TargetSp>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.TargetSps)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SP_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.TargetSps)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SP_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TargetSps)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SP_SecurityUser");
	//        });

	//        modelBuilder.Entity<TargetSpbuyerProduct>(entity =>
	//        {
	//            entity.HasKey(e => e.TargetSpbuyerProductId).HasName("PK_BuyerWiseTargetDetail");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.TargetSpbuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPBuyerProduct_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TargetSpbuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPBuyerProduct_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.TargetSpbuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPBuyerProduct_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TargetSpbuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPBuyerProduct_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.TargetSpbuyerProducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPBuyerProduct_Product");
	//        });

	//        modelBuilder.Entity<TargetSpproduct>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.TargetSpproducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPProduct_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.TargetSpproducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPProduct_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TargetSpproducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPProduct_SecurityUser");

	//            entity.HasOne(d => d.Product).WithMany(p => p.TargetSpproducts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Target_SPProduct_Product");
	//        });

	//        modelBuilder.Entity<TaskDocaccess>(entity =>
	//        {
	//            entity.HasKey(e => e.TaskDocaccessId).HasName("PK__TaskDOCA__7173DD5BB415BE6C");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.TaskDocaccessAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskDOCAccess_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TaskDocaccesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskDOCAccess_CompanyId");

	//            entity.HasOne(d => d.CostPhase).WithMany(p => p.TaskDocaccesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskDOCAccess_CostPhaseId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.TaskDocaccesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskDOCAccess_ProjectId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.TaskDocaccesses)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskDOCAccess_ProjectTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.TaskDocaccessUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskDOCAccess_UserId");
	//        });

	//        modelBuilder.Entity<TaskEmail>(entity =>
	//        {
	//            entity.HasKey(e => e.TaskEmailId).HasName("PK__TaskEmai__26DA009A9C7BB43D");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.TaskEmailAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskEmail_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TaskEmails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskEmail_CompanyId");

	//            entity.HasOne(d => d.CostPhase).WithMany(p => p.TaskEmails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskEmail_CostPhaseId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.TaskEmails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskEmail_ProjectId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.TaskEmails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskEmail_ProjectTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.TaskEmailUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskEmail_UserId");
	//        });

	//        modelBuilder.Entity<TaskNotification>(entity =>
	//        {
	//            entity.HasKey(e => e.TaskNotificationId).HasName("PK__TaskNoti__B0B3FACD3D1A2EFB");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.TaskNotificationAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskNotification_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TaskNotifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskNotification_CompanyId");

	//            entity.HasOne(d => d.CostPhase).WithMany(p => p.TaskNotifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskNotification_CostPhaseId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.TaskNotifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskNotification_ProjectId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.TaskNotifications)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskNotification_ProjectTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.TaskNotificationUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskNotification_UserId");
	//        });

	//        modelBuilder.Entity<TaskViewingOption>(entity =>
	//        {
	//            entity.HasKey(e => e.TaskViewingOptionId).HasName("PK__TaskView__C922407FF8BC1E34");

	//            entity.HasOne(d => d.AssignedUser).WithMany(p => p.TaskViewingOptionAssignedUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskViewingOption_AssignedUserId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TaskViewingOptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskViewingOption_CompanyId");

	//            entity.HasOne(d => d.CostPhase).WithMany(p => p.TaskViewingOptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskViewingOption_CostPhaseId");

	//            entity.HasOne(d => d.Project).WithMany(p => p.TaskViewingOptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskViewingOption_ProjectId");

	//            entity.HasOne(d => d.ProjectTask).WithMany(p => p.TaskViewingOptions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskViewingOption_ProjectTaskId");

	//            entity.HasOne(d => d.User).WithMany(p => p.TaskViewingOptionUsers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TaskViewingOption_UserId");
	//        });

	//        modelBuilder.Entity<TaxPriceConfiguration>(entity =>
	//        {
	//            entity.Property(e => e.TaxPriceConfigurationId).ValueGeneratedNever();

	//            entity.HasOne(d => d.Company).WithMany(p => p.TaxPriceConfigurations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Tax_PriceConfiguration_Company");

	//            entity.HasOne(d => d.DeclaredPriceType).WithMany(p => p.TaxPriceConfigurations).HasConstraintName("FK_Tax_PriceConfiguration_PriceType");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TaxPriceConfigurations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Tax_PriceConfiguration_SecurityUser");
	//        });

	//        modelBuilder.Entity<TaxendingBalance>(entity =>
	//        {
	//            entity.HasKey(e => e.TaxendingBalanceId).HasName("PK__TAXEndin__689BA4502FE9742E");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TaxendingBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__TAXEnding__Compa__533AB45D");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.TaxendingBalances).HasConstraintName("FK__TAXEnding__Enter__5522FCCF");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.TaxendingBalances).HasConstraintName("FK__TAXEnding__TaxId__542ED896");
	//        });

	//        modelBuilder.Entity<TaxincreaseDecreaseTransaction>(entity =>
	//        {
	//            entity.HasKey(e => e.TaxincreaseDecreaseTransactionId).HasName("PK__TAXIncre__1314D5FB68305112");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.TaxincreaseDecreaseTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__TAXIncrea__Enter__47C901B1");

	//            entity.HasOne(d => d.TaxincreaseDecreaseType).WithMany(p => p.TaxincreaseDecreaseTransactions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__TAXIncrea__TAXIn__46D4DD78");
	//        });

	//        modelBuilder.Entity<TaxincreaseDecreaseType>(entity =>
	//        {
	//            entity.HasKey(e => e.TaxincreaseDecreaseTypeId).HasName("PK__TAXIncre__98B0CC48B73239AA");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.TaxincreaseDecreaseTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__TAXIncrea__Enter__43F870CD");
	//        });

	//        modelBuilder.Entity<TaxtreasurySubmission>(entity =>
	//        {
	//            entity.HasKey(e => e.TaxtreasurySubmissionId).HasName("PK__TAXTreas__469334EA87C0324D");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TaxtreasurySubmissions).HasConstraintName("FK__TAXTreasu__Compa__6188D3B4");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.TaxtreasurySubmissions).HasConstraintName("FK__TAXTreasu__TaxId__6094AF7B");
	//        });

	//        modelBuilder.Entity<Team>(entity =>
	//        {
	//            entity.HasKey(e => e.TeamId).HasName("PK__Team__123AE7990B1BB18A");

	//            entity.HasOne(d => d.TeamLeader).WithMany(p => p.Teams).HasConstraintName("FK__Team__TeamLeader__10A2E9F9");
	//        });

	//        modelBuilder.Entity<TempBalanceSheetReport>(entity =>
	//        {
	//            entity.Property(e => e.InnerAmount).HasDefaultValueSql("((0))");
	//        });

	//        modelBuilder.Entity<TempCreditListForDashBoard>(entity =>
	//        {
	//            entity.HasKey(e => e.RowId).HasName("PK__TempCred__FFEE743143AC1FBB");
	//        });

	//        modelBuilder.Entity<TempCreditListInstant>(entity =>
	//        {
	//            entity.HasKey(e => e.RowId).HasName("PK__tempCred__FFEE743155A3C55A");
	//        });

	//        modelBuilder.Entity<TempCreditRealizationMatrixLeft>(entity =>
	//        {
	//            entity.HasKey(e => e.Id).HasName("PK__tempCred__3214EC073118FDDF");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.TempCreditRealizationMatrixLefts)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_tempCreditRealizationMatrix_Left_BuyerId");
	//        });

	//        modelBuilder.Entity<TempCreditRealizationMatrixRight>(entity =>
	//        {
	//            entity.HasKey(e => e.Id).HasName("PK__tempCred__3214EC0754A8F5FE");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.TempCreditRealizationMatrixRights)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_tempCreditRealizationMatrix_Right_BuyerId");

	//            entity.HasOne(d => d.Left).WithMany(p => p.TempCreditRealizationMatrixRights).HasConstraintName("FK_tempCreditRealizationMatrix_Right_LeftId");
	//        });

	//        modelBuilder.Entity<TempDistributionHierarchyWiseAndProductWiseOrderAnalysisReport>(entity =>
	//        {
	//            entity.Property(e => e.AvgNumberOfOrder).IsFixedLength();
	//            entity.Property(e => e.AvgValueOfOrder).IsFixedLength();
	//            entity.Property(e => e.NoOfBuyer).IsFixedLength();
	//            entity.Property(e => e.NoOfOrderCollected).IsFixedLength();
	//            entity.Property(e => e.NoOfSalesPerson).IsFixedLength();
	//            entity.Property(e => e.ProductGroupBrandCategory).IsFixedLength();
	//            entity.Property(e => e.SalesPersonWiseAvgValue).IsFixedLength();
	//            entity.Property(e => e.TotalValueOfOrder).IsFixedLength();
	//        });

	//        modelBuilder.Entity<TempLimstockLedger>(entity =>
	//        {
	//            entity.HasKey(e => e.RowId).HasName("PK__TempLIMS__FFEE7431EA532867");
	//        });

	//        modelBuilder.Entity<TempLimstockLedgerDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.TempLimstockLedgerDetailId).HasName("PK__TempLIMS__848FF951BA2B73C8");
	//        });

	//        modelBuilder.Entity<TempLocationWiseInvoiceSummury>(entity =>
	//        {
	//            entity.Property(e => e.BrandName).IsFixedLength();
	//            entity.Property(e => e.LocationName).IsFixedLength();
	//        });

	//        modelBuilder.Entity<TempPartyLedger>(entity =>
	//        {
	//            entity.Property(e => e.RowId).ValueGeneratedNever();
	//            entity.Property(e => e.AdvanceChequeIssue).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.DishonoredAdvanceChequeIssue).HasDefaultValueSql("((0))");
	//        });

	//        modelBuilder.Entity<TempProductWiseInvoiceSummury>(entity =>
	//        {
	//            entity.Property(e => e.BrandName).IsFixedLength();
	//            entity.Property(e => e.ModelNo).IsFixedLength();
	//        });

	//        modelBuilder.Entity<TempRechargeManagement>(entity =>
	//        {
	//            entity.HasKey(e => e.RowId).HasName("PK__TempRech__FFEE7451D39C55F1");
	//        });

	//        modelBuilder.Entity<TempRmastockAgingReport>(entity =>
	//        {
	//            entity.Property(e => e.TmpRowId).ValueGeneratedNever();
	//        });

	//        modelBuilder.Entity<TempRmastockLedger>(entity =>
	//        {
	//            entity.HasKey(e => e.RowId).HasName("PK__TempRMAS__FFEE7431B3733CF4");
	//        });

	//        modelBuilder.Entity<TempRmastockLedgerDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.TempRmastockLedgerDetailId).HasName("PK__TempRMAS__F90B12228DABB2DC");
	//        });

	//        modelBuilder.Entity<TempRmastockWithAvgCostAndReference>(entity =>
	//        {
	//            entity.HasKey(e => e.TempRmastockWacarid).HasName("PK__temp_RMA__8EF282DE72312722");
	//        });

	//        modelBuilder.Entity<TempSalaryAdjustment>(entity =>
	//        {
	//            entity.Property(e => e.Address).IsFixedLength();
	//            entity.Property(e => e.AdjustmentAmount).IsFixedLength();
	//            entity.Property(e => e.Area).IsFixedLength();
	//            entity.Property(e => e.BuyerId).IsFixedLength();
	//            entity.Property(e => e.BuyerName).IsFixedLength();
	//            entity.Property(e => e.Code).IsFixedLength();
	//            entity.Property(e => e.CollectedAmount).IsFixedLength();
	//            entity.Property(e => e.CompanyId).IsFixedLength();
	//            entity.Property(e => e.CompanyName).IsFixedLength();
	//            entity.Property(e => e.District).IsFixedLength();
	//            entity.Property(e => e.Division).IsFixedLength();
	//            entity.Property(e => e.Param).IsFixedLength();
	//            entity.Property(e => e.Region).IsFixedLength();
	//        });

	//        modelBuilder.Entity<TempSalesOrderWiseSalesSummuryReport>(entity =>
	//        {
	//            entity.HasKey(e => e.Id).HasName("PK_Temp_SalesOrderWiseSummary");
	//        });

	//        modelBuilder.Entity<TempStockWithAvgCostAndReference>(entity =>
	//        {
	//            entity.Property(e => e.SecQuantity).HasDefaultValueSql("((0))");
	//        });

	//        modelBuilder.Entity<Template>(entity =>
	//        {
	//            entity.HasKey(e => e.TemplateId).HasName("PK__Template__F87ADD279BCE260E");

	//            entity.HasOne(d => d.Module).WithMany(p => p.Templates)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Template__Module__5A06E226");
	//        });

	//        modelBuilder.Entity<TemplateInformation>(entity =>
	//        {
	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.TemplateInformations).HasConstraintName("FK_TemplateInformation_BiznessEvent");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.TemplateInformations).HasConstraintName("FK_TemplateInformation_BiznessEventType");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TemplateInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TemplateInformation_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TemplateInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TemplateInformation_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.TemplateInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TemplateInformation_Location");
	//        });

	//        modelBuilder.Entity<ThinksToDo>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.ThinksToDos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ThinksToDo_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.ThinksToDos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ThinksToDo_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.ThinksToDos)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_ThinksToDo_Location");
	//        });

	//        modelBuilder.Entity<TicketAssign>(entity =>
	//        {
	//            entity.HasKey(e => e.TicketAssignId).HasName("PK__TicketAs__71CD7B209DB9D3A6");

	//            entity.HasOne(d => d.AssignToNavigation).WithMany(p => p.TicketAssignAssignToNavigations).HasConstraintName("FK__TicketAss__Assig__1A966887");

	//            entity.HasOne(d => d.ExistingAssignNavigation).WithMany(p => p.TicketAssignExistingAssignNavigations).HasConstraintName("FK__TicketAss__Exist__19A2444E");

	//            entity.HasOne(d => d.SupportTicketStatus).WithMany(p => p.TicketAssigns).HasConstraintName("FK__TicketAss__Suppo__1B8A8CC0");

	//            entity.HasOne(d => d.SupportTicketing).WithMany(p => p.TicketAssigns).HasConstraintName("FK__TicketAss__Suppo__18AE2015");
	//        });

	//        modelBuilder.Entity<TmpCreditAgingReport>(entity =>
	//        {
	//            entity.Property(e => e.RowId).ValueGeneratedNever();
	//        });

	//        modelBuilder.Entity<TmpNetSalesReport>(entity =>
	//        {
	//            entity.Property(e => e.Area).IsFixedLength();
	//            entity.Property(e => e.CompanyName).IsFixedLength();
	//            entity.Property(e => e.District).IsFixedLength();
	//            entity.Property(e => e.Division).IsFixedLength();
	//            entity.Property(e => e.Param).IsFixedLength();
	//            entity.Property(e => e.Region).IsFixedLength();
	//        });

	//        modelBuilder.Entity<TmpPendingDeliveryReport>(entity =>
	//        {
	//            entity.HasKey(e => e.RowId).HasName("PK__TmpPendi__FFEE7431A6208500");
	//        });

	//        modelBuilder.Entity<TmpSalesActivity>(entity =>
	//        {
	//            entity.Property(e => e.CallReceived).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.CallToCustomer).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.CompanyId).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.ConfirmToBooking).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.Email).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.EntryBy).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.FinalNegotiation).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.FollowerId).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.InitialMeeting).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.Lead).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.LoginUser).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.Meeting).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.Prospecting).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.SiteVisiting).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.SolutionMeeting).HasDefaultValueSql("((0))");
	//            entity.Property(e => e.TotalLead).HasDefaultValueSql("((0))");
	//        });

	//        modelBuilder.Entity<TmpSelfCompany>(entity =>
	//        {
	//            entity.HasKey(e => e.Id).HasName("PK__tmpSelfC__3214EC27A8D2A4D4");
	//        });

	//        modelBuilder.Entity<TmpTrialBalance>(entity =>
	//        {
	//            entity.HasKey(e => e.TmpTrialBalanceId).HasName("PK_tmpTrialBalanceId");
	//        });

	//        modelBuilder.Entity<TmpVoucherGeneration>(entity =>
	//        {
	//            entity.HasKey(e => e.TmpVoucherGenerationId).HasName("PK__TMP_Vouc__5C2D0C64231BE700");
	//        });

	//        modelBuilder.Entity<TmpVoucherGenerationAudit>(entity =>
	//        {
	//            entity.HasKey(e => e.TmpVoucherGenerationId).HasName("PK__TMP_Vouc__5C2D0C646E8D74D8");
	//        });

	//        modelBuilder.Entity<TmpVoucherGenerationLog>(entity =>
	//        {
	//            entity.HasKey(e => e.TmpVoucherGenerationLogId).HasName("PK__TMP_Vouc__ACAD401DD9DE9D1D");
	//        });

	//        modelBuilder.Entity<Tower>(entity =>
	//        {
	//            entity.HasKey(e => e.TowerId).HasName("PK__Tower__848567BCF4D166B1");

	//            entity.HasOne(d => d.Area).WithMany(p => p.Towers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Tower__AreaId__413B345C");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Towers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Tower__CompanyId__422F5895");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Towers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK__Tower__LocationI__43237CCE");
	//        });

	//        modelBuilder.Entity<TransactionAging>(entity =>
	//        {
	//            entity.Property(e => e.TransactionAgingId).ValueGeneratedNever();
	//            entity.Property(e => e.Combnined).HasComment("Is the buyer has a combined ledger or not");
	//            entity.Property(e => e.Type)
	//                .IsFixedLength()
	//                .HasComment("I=Invoice,O=OpeningBalance,A=Adjustment (+)ve");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.TransactionAgings).HasConstraintName("FK_TransactionAging_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TransactionAgings)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransactionAging_Company");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.TransactionAgings).HasConstraintName("FK_TransactionAging_Supplier");
	//        });

	//        modelBuilder.Entity<TransactionAgingDetail>(entity =>
	//        {
	//            entity.Property(e => e.TransactionAgingDetailId).ValueGeneratedNever();
	//            entity.Property(e => e.Type)
	//                .IsFixedLength()
	//                .HasComment("C=Collection,S=SalesReturn....");

	//            entity.HasOne(d => d.SettledByNavigation).WithMany(p => p.TransactionAgingDetails).HasConstraintName("FK_TransactionAgingDetail_Employee");

	//            entity.HasOne(d => d.TransactionAging).WithMany(p => p.TransactionAgingDetails).HasConstraintName("FK_TransactionAgingDetail_TransactionAging");

	//            entity.HasOne(d => d.User).WithMany(p => p.TransactionAgingDetails).HasConstraintName("FK_TransactionAgingDetail_SecurityUser");
	//        });

	//        modelBuilder.Entity<TransferOrder>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.TransferOrderApprovedByNavigations).HasConstraintName("FK_TransferOrder_SecurityUser1");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.TransferOrderCancelledByNavigations).HasConstraintName("FK_TransferOrder_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TransferOrders)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrder_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.TransferOrders).HasConstraintName("FK_TransferOrder_Employee");

	//            entity.HasOne(d => d.Location).WithMany(p => p.TransferOrderLocations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrder_Location2");

	//            entity.HasOne(d => d.Project).WithMany(p => p.TransferOrders).HasConstraintName("FK_TransferOrder_Project");

	//            entity.HasOne(d => d.TransferByNavigation).WithMany(p => p.TransferOrderTransferByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrder_SecurityUser");

	//            entity.HasOne(d => d.TransferFromNavigation).WithMany(p => p.TransferOrderTransferFromNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrder_Location");

	//            entity.HasOne(d => d.TransferToNavigation).WithMany(p => p.TransferOrderTransferToNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrder_Location1");
	//        });

	//        modelBuilder.Entity<TransferOrderDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.Product).WithMany(p => p.TransferOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrderDetail_Product");

	//            entity.HasOne(d => d.Requsition).WithMany(p => p.TransferOrderDetails).HasConstraintName("FK_TransferOrderDetail_ProcurementRequisition");

	//            entity.HasOne(d => d.TransferOrder).WithMany(p => p.TransferOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrderDetail_TransferOrder");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.TransferOrderDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrderDetail_UnitType");
	//        });

	//        modelBuilder.Entity<TransferOrderDetailSerial>(entity =>
	//        {
	//            entity.HasOne(d => d.TransferOrderDetail).WithMany(p => p.TransferOrderDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrderDetailSerial_TransferOrderDetail");

	//            entity.HasOne(d => d.TrasferOrder).WithMany(p => p.TransferOrderDetailSerials)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferOrderDetailSerial_TransferOrder");
	//        });

	//        modelBuilder.Entity<TransferStock>(entity =>
	//        {
	//            entity.Property(e => e.TransferStockId).ValueGeneratedNever();
	//            entity.Property(e => e.StockInType).HasComment("Current = C,\r\n\r\nBad Stock = B,\r\n\r\nRMA Stock = R,\r\n\r\nLIM Stock = L");

	//            entity.HasOne(d => d.Company).WithMany(p => p.TransferStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferStock_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.TransferStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferStock_SecurityUser");

	//            entity.HasOne(d => d.Location).WithMany(p => p.TransferStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferStock_Location");

	//            entity.HasOne(d => d.Product).WithMany(p => p.TransferStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferStock_Product");

	//            entity.HasOne(d => d.Project).WithMany(p => p.TransferStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferStock_Project");

	//            entity.HasOne(d => d.UnitType).WithMany(p => p.TransferStocks)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferStock_UnitType");
	//        });

	//        modelBuilder.Entity<TransferStockDetail>(entity =>
	//        {
	//            entity.Property(e => e.TransferStockDetailId).ValueGeneratedNever();

	//            entity.HasOne(d => d.TransferStock).WithMany(p => p.TransferStockDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_TransferStockDetail_TransferStock");
	//        });

	//        modelBuilder.Entity<UnitType>(entity =>
	//        {
	//            entity.HasOne(d => d.Company).WithMany(p => p.UnitTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_UnitType_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.UnitTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_UnitType_SecurityUser");
	//        });

	//        modelBuilder.Entity<UserEntryExit>(entity =>
	//        {
	//            entity.HasKey(e => e.UserEntryExitId).HasName("PK__UserEntr__954BAD440EF0A53C");

	//            entity.HasOne(d => d.User).WithMany(p => p.UserEntryExits).HasConstraintName("FK_UserEntryExit_SecurityUser");
	//        });

	//        modelBuilder.Entity<VProductAmtServiceAmt>(entity =>
	//        {
	//            entity.ToView("V_ProductAmt_ServiceAmt");
	//        });

	//        modelBuilder.Entity<VataitopeningBalance>(entity =>
	//        {
	//            entity.HasOne(d => d.Buyer).WithMany(p => p.VataitopeningBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VATAITOpeningBalance_Buyer");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VataitopeningBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VATAITOpeningBalance_Company");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.VataitopeningBalances)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VATAITOpeningBalance_Tax");
	//        });

	//        modelBuilder.Entity<VattaxAdjustment>(entity =>
	//        {
	//            entity.HasOne(d => d.Adjustment).WithMany(p => p.VattaxAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VATTaxAdjustment_Adjustment");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VattaxAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VATTaxAdjustment_Company");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VattaxAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VATTaxAdjustment_SecurityUser");

	//            entity.HasOne(d => d.Tax).WithMany(p => p.VattaxAdjustments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VATTaxAdjustment_Tax");
	//        });

	//        modelBuilder.Entity<VehicleChargeType>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleChargeTypeId).HasName("PK__VehicleC__45AF1B327538D613");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VehicleChargeTypes).HasConstraintName("FK_VehicleChargeType_CompanyId");
	//        });

	//        modelBuilder.Entity<VehicleExpense>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleExpensesId).HasName("PK__VehicleE__F5B9B18B4C7C09DF");

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.VehicleExpenses).HasConstraintName("FK_VehicleExpenses_AccountsId");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.VehicleExpenseApprovedByNavigations).HasConstraintName("FK_VehicleExpenses_ApprovedBy");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleExpenseEnteredByNavigations).HasConstraintName("FK_VehicleExpenses_EnteredBy");
	//        });

	//        modelBuilder.Entity<VehicleFareChart>(entity =>
	//        {
	//            entity.HasOne(d => d.DistanceUnit).WithMany(p => p.VehicleFareChartDistanceUnits).HasConstraintName("FK_VehicleFareChart_DistanceUnitId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleFareCharts).HasConstraintName("FK_VehicleFareChart_EnteredBy");

	//            entity.HasOne(d => d.FuelConsumptionUnit).WithMany(p => p.VehicleFareChartFuelConsumptionUnits).HasConstraintName("FK_VehicleFareChart_FuelConsumptionUnit");

	//            entity.HasOne(d => d.LocationFromNavigation).WithMany(p => p.VehicleFareChartLocationFromNavigations).HasConstraintName("FK_VehicleFareChart_LocationFrom");

	//            entity.HasOne(d => d.LocationToNavigation).WithMany(p => p.VehicleFareChartLocationToNavigations).HasConstraintName("FK_VehicleFareChart_LocationTo");

	//            entity.HasOne(d => d.WeightUnit).WithMany(p => p.VehicleFareChartWeightUnits).HasConstraintName("FK_VehicleFareChart_WeightUnitId");
	//        });

	//        modelBuilder.Entity<VehicleFuelConsumption>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleFuelConsumptionId).HasName("PK__VehicleF__02B9DCB80F7E1CCC");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleFuelConsumptions).HasConstraintName("FK_VehicleFuelConsumption_EnteredBy");

	//            entity.HasOne(d => d.Unit1).WithMany(p => p.VehicleFuelConsumptionUnit1s).HasConstraintName("FK_VehicleFuelConsumption_Unit1Id");

	//            entity.HasOne(d => d.Unit2).WithMany(p => p.VehicleFuelConsumptionUnit2s).HasConstraintName("FK_VehicleFuelConsumption_Unit2Id");

	//            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleFuelConsumptions).HasConstraintName("FK_VehicleFuelConsumption_VehicleId");
	//        });

	//        modelBuilder.Entity<VehicleFuelRate>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleFuelRateId).HasName("PK__VehicleF__855BC21172175C45");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VehicleFuelRates).HasConstraintName("FK_VehicleFuelRate_CompanyId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleFuelRates).HasConstraintName("FK_VehicleFuelRate_EnteredBy");

	//            entity.HasOne(d => d.Unit).WithMany(p => p.VehicleFuelRates).HasConstraintName("FK_VehicleFuelRate_UnitId");
	//        });

	//        modelBuilder.Entity<VehicleGroup>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleGroupId).HasName("PK__VehicleG__F46B1B0AA96F7CFB");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VehicleGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VehicleGroup_CompanyId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleGroups)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VehicleGroup_EnteredBy");
	//        });

	//        modelBuilder.Entity<VehicleInformation>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleInformationId).HasName("PK__VehicleI__7D02FF54E97700EA");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VehicleInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VehicleInformation_CompanyId");

	//            entity.HasOne(d => d.Driver).WithMany(p => p.VehicleInformations).HasConstraintName("FK_VehicleInformation_DriverId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleInformations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VehicleInformation_EnteredBy");

	//            entity.HasOne(d => d.FixedAsset).WithMany(p => p.VehicleInformations).HasConstraintName("FK_VehicleInformation_FixedAssetId");

	//            entity.HasOne(d => d.PurchaseFromNavigation).WithMany(p => p.VehicleInformations).HasConstraintName("FK_VehicleInformation_PurchaseFrom");

	//            entity.HasOne(d => d.VehicleGroup).WithMany(p => p.VehicleInformations).HasConstraintName("FK_VehicleInformation_VehicleGroupId");

	//            entity.HasOne(d => d.VehicleType).WithMany(p => p.VehicleInformations).HasConstraintName("FK_VehicleInformation_VehicleTypeId");
	//        });

	//        modelBuilder.Entity<VehicleInformationAttachment>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleInformationAttachmentId).HasName("PK__VehicleI__D15DF57D3CE9B5B7");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleInformationAttachments)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VehicleInformation_Attachment_EnteredBy");

	//            entity.HasOne(d => d.VehicleInformation).WithMany(p => p.VehicleInformationAttachments).HasConstraintName("FK_VehicleInformation_Attachment_VehicleInformationId");
	//        });

	//        modelBuilder.Entity<VehicleMovement>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleMovementId).HasName("PK__VehicleM__63F2ECFC0492C8C1");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.VehicleMovementApprovedByNavigations).HasConstraintName("FK_VehicleMovement_ApprovedBy");

	//            entity.HasOne(d => d.AreaFromNavigation).WithMany(p => p.VehicleMovementAreaFromNavigations).HasConstraintName("FK_VehicleMovement_AreaFrom");

	//            entity.HasOne(d => d.AreaToNavigation).WithMany(p => p.VehicleMovementAreaToNavigations).HasConstraintName("FK_VehicleMovement_AreaTo");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.VehicleMovements).HasConstraintName("FK_VehicleMovement_Buyerid");

	//            entity.HasOne(d => d.Challan).WithMany(p => p.VehicleMovements).HasConstraintName("FK_VehicleMovement_ChallanId");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VehicleMovements).HasConstraintName("FK_VehicleMovement_CompanyId");

	//            entity.HasOne(d => d.Driver).WithMany(p => p.VehicleMovementDrivers).HasConstraintName("FK_VehicleMovement_DriverId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleMovementEnteredByNavigations).HasConstraintName("FK_VehicleMovement_EnteredBy");

	//            entity.HasOne(d => d.StockPickupAreaNavigation).WithMany(p => p.VehicleMovementStockPickupAreaNavigations).HasConstraintName("FK_VehicleMovement_StockPickupArea");

	//            entity.HasOne(d => d.Transformation).WithMany(p => p.VehicleMovements).HasConstraintName("FK_VEHICLE_AllCompany");

	//            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleMovements).HasConstraintName("FK_VehicleMovement_VehicleId");
	//        });

	//        modelBuilder.Entity<VehicleMovementDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleMovementDetailId).HasName("PK__VehicleM__849B301AEFB7308E");

	//            entity.HasOne(d => d.AreaFromNavigation).WithMany(p => p.VehicleMovementDetailAreaFromNavigations).HasConstraintName("FK_VehicleMovementDetail_AreaFrom");

	//            entity.HasOne(d => d.AreaToNavigation).WithMany(p => p.VehicleMovementDetailAreaToNavigations).HasConstraintName("FK_VehicleMovementDetail_AreaTo");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleMovementDetails).HasConstraintName("FK_VehicleMovementDetail_EnteredBy");

	//            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleMovementDetails).HasConstraintName("FK_VehicleMovementDetail_VehicleId");
	//        });

	//        modelBuilder.Entity<VehicleMovementDetailOverHead>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleMovementDetailOverheadId).HasName("PK__VehicleM__C36813AAAAEEB740");

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.VehicleMovementDetailOverHeads).HasConstraintName("FK_VehicleMovementDetailOverHead_AccountsId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleMovementDetailOverHeads).HasConstraintName("FK_VehicleMovementDetailOverHead_EnteredBy");

	//            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleMovementDetailOverHeads).HasConstraintName("FK_VehicleMovementDetailOverHead_VehicleId");
	//        });

	//        modelBuilder.Entity<VehicleRenewableCharge>(entity =>
	//        {
	//            entity.HasKey(e => e.RenewableChargeId).HasName("PK__VehicleR__A058BAA42BFFA846");

	//            entity.HasOne(d => d.ChargeType).WithMany(p => p.VehicleRenewableCharges).HasConstraintName("FK_VehicleRenewableCharge_ChargeTypeId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleRenewableCharges).HasConstraintName("FK_VehicleRenewableCharge_EnteredBy");

	//            entity.HasOne(d => d.Supplier).WithMany(p => p.VehicleRenewableCharges).HasConstraintName("FK_VehicleRenewableCharge_SupplierId");

	//            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleRenewableCharges).HasConstraintName("FK_VehicleRenewableCharge_VehicleId");
	//        });

	//        modelBuilder.Entity<VehicleType>(entity =>
	//        {
	//            entity.HasKey(e => e.VehicleTypeId).HasName("PK__VehicleT__9F44964308123A6E");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VehicleTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VehicleType_CompanyId");

	//            entity.HasOne(d => d.EnteredByNavigation).WithMany(p => p.VehicleTypes)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VehicleType_EnteredBy");
	//        });

	//        modelBuilder.Entity<VisitConvence>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.VisitConvenceApprovedByNavigations).HasConstraintName("FK_VisitConvence_SecurityUser");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.VisitConvenceCancelledByNavigations).HasConstraintName("FK_VisitConvence_SecurityUser1");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VisitConvences)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitConvence_Company");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.VisitConvenceEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitConvence_SecurityUser2");

	//            entity.HasOne(d => d.Location).WithMany(p => p.VisitConvences)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitConvence_Location");
	//        });

	//        modelBuilder.Entity<VisitConvenceDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.VisitConvenceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitConvenceDetail_SecurityUser");

	//            entity.HasOne(d => d.VisitConvence).WithMany(p => p.VisitConvenceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitConvenceDetail_VisitConvence");

	//            entity.HasOne(d => d.VisitExecutionDetail).WithMany(p => p.VisitConvenceDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitConvenceDetail_VisitExecutionDetails");
	//        });

	//        modelBuilder.Entity<VisitExecutionDetail>(entity =>
	//        {
	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.VisitExecutionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitExecutionDetails_SecurityUser");

	//            entity.HasOne(d => d.VisitPlan).WithMany(p => p.VisitExecutionDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitExecutionDetails_VisitPlanExecution");
	//        });

	//        modelBuilder.Entity<VisitPlanExecution>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.VisitPlanExecutionApprovedByNavigations).HasConstraintName("FK_VisitPlanExecution_SecurityUser1");

	//            entity.HasOne(d => d.Buyer).WithMany(p => p.VisitPlanExecutions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitPlanExecution_Buyer");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.VisitPlanExecutionCancelledByNavigations).HasConstraintName("FK_VisitPlanExecution_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.VisitPlanExecutions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitPlanExecution_Company");

	//            entity.HasOne(d => d.Employee).WithMany(p => p.VisitPlanExecutions)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitPlanExecution_Employee");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.VisitPlanExecutionEntryByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VisitPlanExecution_SecurityUser");
	//        });

	//        modelBuilder.Entity<Voucher>(entity =>
	//        {
	//            entity.Property(e => e.VoucherId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.VoucherApprovedByNavigations).HasConstraintName("FK_Voucher_SecurityUser3");

	//            entity.HasOne(d => d.CancelledByNavigation).WithMany(p => p.VoucherCancelledByNavigations).HasConstraintName("FK_Voucher_SecurityUser2");

	//            entity.HasOne(d => d.Company).WithMany(p => p.Vouchers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Voucher_Company");

	//            entity.HasOne(d => d.Location).WithMany(p => p.Vouchers)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Voucher_Location");

	//            entity.HasOne(d => d.PostedByNavigation).WithMany(p => p.VoucherPostedByNavigations).HasConstraintName("FK_Voucher_SecurityUser1");

	//            entity.HasOne(d => d.PreparedByNavigation).WithMany(p => p.VoucherPreparedByNavigations)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_Voucher_SecurityUser");

	//            entity.HasOne(d => d.Project).WithMany(p => p.Vouchers).HasConstraintName("FK_Voucher_Project");
	//        });

	//        modelBuilder.Entity<VoucherConfigBackgroundDetail>(entity =>
	//        {
	//            entity.HasKey(e => e.VoucherConfigBackgroundDetailId).HasName("PK_VoucherConfigSelection");
	//        });

	//        modelBuilder.Entity<VoucherDetail>(entity =>
	//        {
	//            entity.Property(e => e.VoucherDetailId).HasDefaultValueSql("(newid())");

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.VoucherDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VoucherDetail_Accounts");

	//            entity.HasOne(d => d.BiznessEvent).WithMany(p => p.VoucherDetails).HasConstraintName("FK_VoucherDetail_BiznessEvent");

	//            entity.HasOne(d => d.BiznessEventType).WithMany(p => p.VoucherDetails).HasConstraintName("FK_VoucherDetail_BiznessEventType");

	//            entity.HasOne(d => d.Project).WithMany(p => p.VoucherDetails).HasConstraintName("FK_VoucherDetail_Project");

	//            entity.HasOne(d => d.Subevent).WithMany(p => p.VoucherDetails).HasConstraintName("FK_VoucherDetail_BiznessEventDetailSubEvent");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.VoucherDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VoucherDetail_Voucher");
	//        });

	//        modelBuilder.Entity<VoucherDetailCheque>(entity =>
	//        {
	//            entity.HasOne(d => d.Bank).WithMany(p => p.VoucherDetailCheques)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VoucherDetailCheque_Bank");

	//            entity.HasOne(d => d.VoucherDetail).WithMany(p => p.VoucherDetailCheques)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VoucherDetailCheque_VoucherDetail");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.VoucherDetailCheques)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VoucherDetailCheque_Voucher");
	//        });

	//        modelBuilder.Entity<VoucherMatchingDetail>(entity =>
	//        {
	//            entity.Property(e => e.VoucherMatchingDetailId).ValueGeneratedNever();
	//            entity.Property(e => e.VoucherSeqNo).IsFixedLength();

	//            entity.HasOne(d => d.Accounts).WithMany(p => p.VoucherMatchingDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VoucherMatchingDetail_Accounts");

	//            entity.HasOne(d => d.VoucherMatching).WithMany(p => p.VoucherMatchingDetails)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_VoucherMatchingDetail_VoucherMatching");
	//        });

	//        modelBuilder.Entity<VoucherMatchingTag>(entity =>
	//        {
	//            entity.HasKey(e => e.VoucherNoFormatTagId).HasName("PK_VoucherNoFormat_Tag");
	//        });

	//        modelBuilder.Entity<VoucherNo>(entity =>
	//        {
	//            entity.Property(e => e.Year).IsFixedLength();
	//        });

	//        modelBuilder.Entity<VwChequePrintHistoryLastPrinted>(entity =>
	//        {
	//            entity.ToView("vw_ChequePrintHistoryLastPrinted");
	//        });

	//        modelBuilder.Entity<VwChequePrintHistoryLastPrintedId>(entity =>
	//        {
	//            entity.ToView("vw_ChequePrintHistoryLastPrintedIds");
	//        });

	//        modelBuilder.Entity<VwImportInDetailSerial>(entity =>
	//        {
	//            entity.ToView("vwImportInDetailSerial");
	//        });

	//        modelBuilder.Entity<VwInvoiceReportMrcamountForMatchingStartingDate>(entity =>
	//        {
	//            entity.ToView("vw_InvoiceReportMRCAmountForMatchingStartingDate");
	//        });

	//        modelBuilder.Entity<VwInvoiceReportMrcamountForUnMatchingStartingDate>(entity =>
	//        {
	//            entity.ToView("vw_InvoiceReportMRCAmountForUnMatchingStartingDate");
	//        });

	//        modelBuilder.Entity<VwLpurchaseInDetailSerial>(entity =>
	//        {
	//            entity.ToView("vwLpurchaseInDetailSerial");
	//        });

	//        modelBuilder.Entity<VwTaxAmountBySalesOrderDetail>(entity =>
	//        {
	//            entity.ToView("vw_TaxAmountBySalesOrderDetail");
	//        });

	//        modelBuilder.Entity<WeeklyHoliday>(entity =>
	//        {
	//            entity.HasKey(e => e.WeeklyHolidayId).HasName("PK__WeeklyHo__680CFEEB9128021F");

	//            entity.HasOne(d => d.Company).WithMany(p => p.WeeklyHolidays)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_WeeklyHoliday_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.WeeklyHolidays)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_WeeklyHoliday_EntryBy");

	//            entity.HasOne(d => d.Project).WithMany(p => p.WeeklyHolidays).HasConstraintName("FK_WeeklyHoliday_ProjectId");
	//        });

	//        modelBuilder.Entity<YearEndClosing>(entity =>
	//        {
	//            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.YearEndClosings).HasConstraintName("FK_YearEndClosing_SecurityUser");

	//            entity.HasOne(d => d.Company).WithMany(p => p.YearEndClosings).HasConstraintName("FK_YearEndClosing_Company");

	//            entity.HasOne(d => d.Voucher).WithMany(p => p.YearEndClosings).HasConstraintName("FK_YearEndClosing_Voucher");
	//        });

	//        modelBuilder.Entity<YearlyHoliday>(entity =>
	//        {
	//            entity.HasKey(e => e.YearlyHolidayId).HasName("PK__YearlyHo__BBD8EC58A0905E8C");

	//            entity.HasOne(d => d.Company).WithMany(p => p.YearlyHolidays)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_YearlyHoliday_CompanyId");

	//            entity.HasOne(d => d.EntryByNavigation).WithMany(p => p.YearlyHolidays)
	//                .OnDelete(DeleteBehavior.ClientSetNull)
	//                .HasConstraintName("FK_YearlyHoliday_EntryBy");

	//            entity.HasOne(d => d.Project).WithMany(p => p.YearlyHolidays).HasConstraintName("FK_YearlyHoliday_ProjectId");
	//        });

	//        OnModelCreatingPartial(modelBuilder);
	//    }

	//    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
