using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityUser")]
[Index("UserName", Name = "SN")]
public partial class SecurityUser
{
    [Key]
    public long SecurityUserId { get; set; }

    public long DepartmentId { get; set; }

    public long LevelId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string UserName { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string Password { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string EmailAddress { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string Active { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime InitiationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? PasswordResetDays { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastPasswordChangeDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string FirstLogin { get; set; } = null!;

    public long? SecretQuestionId { get; set; }

    [StringLength(350)]
    [Unicode(false)]
    public string? SecretAnswer { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long? EntryBy { get; set; }

    public long? EmployeeId { get; set; }

    public bool? UserSpecificPermission { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Initial { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone2 { get; set; }

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AccGroup> AccGroups { get; } = new List<AccGroup>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AccSubGroup> AccSubGroups { get; } = new List<AccSubGroup>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Account> Accounts { get; } = new List<Account>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AccountsAnalysisGroup> AccountsAnalysisGroups { get; } = new List<AccountsAnalysisGroup>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AccountsAnalysisHeadAssign> AccountsAnalysisHeadAssigns { get; } = new List<AccountsAnalysisHeadAssign>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AccountsAnalysisHead> AccountsAnalysisHeads { get; } = new List<AccountsAnalysisHead>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AccountsAnalysisTransaction> AccountsAnalysisTransactions { get; } = new List<AccountsAnalysisTransaction>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AccountsUserSecurity> AccountsUserSecurityEnteredByNavigations { get; } = new List<AccountsUserSecurity>();

    [InverseProperty("SecurityUser")]
    public virtual ICollection<AccountsUserSecurity> AccountsUserSecuritySecurityUsers { get; } = new List<AccountsUserSecurity>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Adjustment> AdjustmentApprovedByNavigations { get; } = new List<Adjustment>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Adjustment> AdjustmentCancelledByNavigations { get; } = new List<Adjustment>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Adjustment> AdjustmentEnteredByNavigations { get; } = new List<Adjustment>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitionApprovedByNavigations { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitionCancelledByNavigations { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitionEntryByNavigations { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AhArea> AhAreas { get; } = new List<AhArea>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AhDistrict> AhDistricts { get; } = new List<AhDistrict>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AhDivision> AhDivisions { get; } = new List<AhDivision>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AhLandMark> AhLandMarks { get; } = new List<AhLandMark>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AhSubDistrict> AhSubDistricts { get; } = new List<AhSubDistrict>();

    [InverseProperty("User")]
    public virtual ICollection<Alert> Alerts { get; } = new List<Alert>();

    [InverseProperty("AttachedByNavigation")]
    public virtual ICollection<AllAttachment> AllAttachments { get; } = new List<AllAttachment>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<AllCompany> AllCompanies { get; } = new List<AllCompany>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Amc> AmcApprovedByNavigations { get; } = new List<Amc>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Amc> AmcCancelledByNavigations { get; } = new List<Amc>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Amc> AmcEntryByNavigations { get; } = new List<Amc>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AppFixedValue> AppFixedValues { get; } = new List<AppFixedValue>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Area> Areas { get; } = new List<Area>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AssetDepreciation> AssetDepreciations { get; } = new List<AssetDepreciation>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<AssetDisposal> AssetDisposalApprovedByNavigations { get; } = new List<AssetDisposal>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<AssetDisposal> AssetDisposalCancelledByNavigations { get; } = new List<AssetDisposal>();

    [InverseProperty("RequestedByNavigation")]
    public virtual ICollection<AssetDisposal> AssetDisposalRequestedByNavigations { get; } = new List<AssetDisposal>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeApprovedByNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeCancelledByNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeEntryByNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BadStock> BadStocks { get; } = new List<BadStock>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<BadstockAdjustment> BadstockAdjustmentApprovedByNavigations { get; } = new List<BadstockAdjustment>();

    [InverseProperty("CancelByNavigation")]
    public virtual ICollection<BadstockAdjustment> BadstockAdjustmentCancelByNavigations { get; } = new List<BadstockAdjustment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BadstockAdjustmentDetail> BadstockAdjustmentDetails { get; } = new List<BadstockAdjustmentDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BadstockAdjustment> BadstockAdjustmentEntryByNavigations { get; } = new List<BadstockAdjustment>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Bank> Banks { get; } = new List<Bank>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Bearer> Bearers { get; } = new List<Bearer>();

    [InverseProperty("User")]
    public virtual ICollection<BiznessEventActionUser> BiznessEventActionUsers { get; } = new List<BiznessEventActionUser>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<BiznessEventDetail> BiznessEventDetails { get; } = new List<BiznessEventDetail>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Brand> Brands { get; } = new List<Brand>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerAdditional> BuyerAdditionals { get; } = new List<BuyerAdditional>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerAgreementCredit> BuyerAgreementCredits { get; } = new List<BuyerAgreementCredit>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerAttachment> BuyerAttachments { get; } = new List<BuyerAttachment>();

    [InverseProperty("ApproveByNavigation")]
    public virtual ICollection<BuyerBooking> BuyerBookingApproveByNavigations { get; } = new List<BuyerBooking>();

    [InverseProperty("BookedbyNavigation")]
    public virtual ICollection<BuyerBooking> BuyerBookingBookedbyNavigations { get; } = new List<BuyerBooking>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerBusiness> BuyerBusinesses { get; } = new List<BuyerBusiness>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerCredential> BuyerCredentials { get; } = new List<BuyerCredential>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerCreditCard> BuyerCreditCards { get; } = new List<BuyerCreditCard>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerDepartment> BuyerDepartments { get; } = new List<BuyerDepartment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerDesignation> BuyerDesignations { get; } = new List<BuyerDesignation>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Buyer> BuyerEntryByNavigations { get; } = new List<Buyer>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerFinancial> BuyerFinancials { get; } = new List<BuyerFinancial>();

    [InverseProperty("Follower")]
    public virtual ICollection<Buyer> BuyerFollowers { get; } = new List<Buyer>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerGrading> BuyerGradings { get; } = new List<BuyerGrading>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerIntroducerNote> BuyerIntroducerNotes { get; } = new List<BuyerIntroducerNote>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerLedgerGroupAssign> BuyerLedgerGroupAssigns { get; } = new List<BuyerLedgerGroupAssign>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerLedgerGroup> BuyerLedgerGroups { get; } = new List<BuyerLedgerGroup>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerMedicalRequest> BuyerMedicalRequestEntryByNavigations { get; } = new List<BuyerMedicalRequest>();

    [InverseProperty("FirstApprovedByNavigation")]
    public virtual ICollection<BuyerMedicalRequest> BuyerMedicalRequestFirstApprovedByNavigations { get; } = new List<BuyerMedicalRequest>();

    [InverseProperty("SecondApprovedByNavigation")]
    public virtual ICollection<BuyerMedicalRequest> BuyerMedicalRequestSecondApprovedByNavigations { get; } = new List<BuyerMedicalRequest>();

    [InverseProperty("ThirdApprovedByNavigation")]
    public virtual ICollection<BuyerMedicalRequest> BuyerMedicalRequestThirdApprovedByNavigations { get; } = new List<BuyerMedicalRequest>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerMonthlyBalance> BuyerMonthlyBalances { get; } = new List<BuyerMonthlyBalance>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerOverDueInterestLog> BuyerOverDueInterestLogs { get; } = new List<BuyerOverDueInterestLog>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerPersonal> BuyerPersonals { get; } = new List<BuyerPersonal>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerSection> BuyerSections { get; } = new List<BuyerSection>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<BuyerSubGroup> BuyerSubGroups { get; } = new List<BuyerSubGroup>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<BuyerType> BuyerTypes { get; } = new List<BuyerType>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<BuyerUnverified> BuyerUnverifieds { get; } = new List<BuyerUnverified>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Capacity> Capacities { get; } = new List<Capacity>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Caption> Captions { get; } = new List<Caption>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CashFlowCategorySetup> CashFlowCategorySetups { get; } = new List<CashFlowCategorySetup>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ChallanOrder> ChallanOrderApprovedByNavigations { get; } = new List<ChallanOrder>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<ChallanOrder> ChallanOrderCancelledByNavigations { get; } = new List<ChallanOrder>();

    [InverseProperty("ChallanOrderByNavigation")]
    public virtual ICollection<ChallanOrder> ChallanOrderChallanOrderByNavigations { get; } = new List<ChallanOrder>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ChallanReturn> ChallanReturnApprovedByNavigations { get; } = new List<ChallanReturn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<ChallanReturn> ChallanReturnCancelledByNavigations { get; } = new List<ChallanReturn>();

    [InverseProperty("User")]
    public virtual ICollection<ChallanReturn> ChallanReturnUsers { get; } = new List<ChallanReturn>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ChallanStock> ChallanStocks { get; } = new List<ChallanStock>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ChargeType> ChargeTypes { get; } = new List<ChargeType>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ChequeAwbpayment> ChequeAwbpayments { get; } = new List<ChequeAwbpayment>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ChequeAwb> ChequeAwbs { get; } = new List<ChequeAwb>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ChequeBook> ChequeBookApprovedByNavigations { get; } = new List<ChequeBook>();

    [InverseProperty("EnterdByNavigation")]
    public virtual ICollection<ChequeBook> ChequeBookEnterdByNavigations { get; } = new List<ChequeBook>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ChequeHistory> ChequeHistories { get; } = new List<ChequeHistory>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ChequePrintHistory> ChequePrintHistories { get; } = new List<ChequePrintHistory>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Collection> CollectionApprovedByNavigations { get; } = new List<Collection>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Collection> CollectionCancelledByNavigations { get; } = new List<Collection>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Collection> CollectionEntryByNavigations { get; } = new List<Collection>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Color> Colors { get; } = new List<Color>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityUsers")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("SecurityUser")]
    public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ComplainReceived> ComplainReceivedApprovedByNavigations { get; } = new List<ComplainReceived>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<ComplainReceived> ComplainReceivedCancelledByNavigations { get; } = new List<ComplainReceived>();

    [InverseProperty("TestingByNavigation")]
    public virtual ICollection<ComplainReceivedDetail> ComplainReceivedDetails { get; } = new List<ComplainReceivedDetail>();

    [InverseProperty("ReceivedByNavigation")]
    public virtual ICollection<ComplainReceived> ComplainReceivedReceivedByNavigations { get; } = new List<ComplainReceived>();

    [InverseProperty("CreditDaysChangedByNavigation")]
    public virtual ICollection<ConditionalCreditDay> ConditionalCreditDays { get; } = new List<ConditionalCreditDay>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ConditionalCreditLimitRequisition> ConditionalCreditLimitRequisitionApprovedByNavigations { get; } = new List<ConditionalCreditLimitRequisition>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ConditionalCreditLimitRequisitionDetail> ConditionalCreditLimitRequisitionDetails { get; } = new List<ConditionalCreditLimitRequisitionDetail>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ConditionalCreditLimitRequisition> ConditionalCreditLimitRequisitionEnteredByNavigations { get; } = new List<ConditionalCreditLimitRequisition>();

    [InverseProperty("LimitChangedByNavigation")]
    public virtual ICollection<ConditionalLimit> ConditionalLimits { get; } = new List<ConditionalLimit>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ControlAccount> ControlAccounts { get; } = new List<ControlAccount>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Conversion> ConversionApprovedByNavigations { get; } = new List<Conversion>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ConversionBatch> ConversionBatches { get; } = new List<ConversionBatch>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Conversion> ConversionCancelledByNavigations { get; } = new List<Conversion>();

    [InverseProperty("PreparedByNavigation")]
    public virtual ICollection<Conversion> ConversionPreparedByNavigations { get; } = new List<Conversion>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CorpQuotation> CorpQuotationApprovedByNavigations { get; } = new List<CorpQuotation>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CorpQuotationAttachment> CorpQuotationAttachments { get; } = new List<CorpQuotationAttachment>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<CorpQuotation> CorpQuotationCancelledByNavigations { get; } = new List<CorpQuotation>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CorpQuotation> CorpQuotationEntryByNavigations { get; } = new List<CorpQuotation>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisionApprovedByNavigations { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisionCancelledByNavigations { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisionEntryByNavigations { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("SampleProvidedByNavigation")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisionSampleProvidedByNavigations { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("SampleProvidedByNavigation")]
    public virtual ICollection<CorpQuotation> CorpQuotationSampleProvidedByNavigations { get; } = new List<CorpQuotation>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CostSheet> CostSheetApprovedByNavigations { get; } = new List<CostSheet>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CostSheetBc> CostSheetBcs { get; } = new List<CostSheetBc>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CostSheetBlcltr> CostSheetBlcltrs { get; } = new List<CostSheetBlcltr>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<CostSheet> CostSheetCancelledByNavigations { get; } = new List<CostSheet>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CostSheetDuty> CostSheetDuties { get; } = new List<CostSheetDuty>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CostSheet> CostSheetEnteredByNavigations { get; } = new List<CostSheet>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CostSheetFreight> CostSheetFreights { get; } = new List<CostSheetFreight>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CostSheetIn> CostSheetIns { get; } = new List<CostSheetIn>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CostSheetLimdetail> CostSheetLimdetails { get; } = new List<CostSheetLimdetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Country> Countries { get; } = new List<Country>();

    [InverseProperty("ClosedByNavigation")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitoringClosedByNavigations { get; } = new List<CreditCollectionMonitoring>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitoringEnteredByNavigations { get; } = new List<CreditCollectionMonitoring>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CreditManagementLog> CreditManagementLogs { get; } = new List<CreditManagementLog>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CreditNote> CreditNoteApprovedByNavigations { get; } = new List<CreditNote>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<CreditNote> CreditNoteCancelledByNavigations { get; } = new List<CreditNote>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CreditNoteRequisition> CreditNoteRequisitionApprovedByNavigations { get; } = new List<CreditNoteRequisition>();

    [InverseProperty("RequsitionByNavigation")]
    public virtual ICollection<CreditNoteRequisition> CreditNoteRequisitionRequsitionByNavigations { get; } = new List<CreditNoteRequisition>();

    [InverseProperty("User")]
    public virtual ICollection<CreditNote> CreditNoteUsers { get; } = new List<CreditNote>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CrmBuyerCommunication> CrmBuyerCommunicationApprovedByNavigations { get; } = new List<CrmBuyerCommunication>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CrmBuyerCommunication> CrmBuyerCommunicationEnteredByNavigations { get; } = new List<CrmBuyerCommunication>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CrmBuyerStatus> CrmBuyerStatuses { get; } = new List<CrmBuyerStatus>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CrmCommunicationType> CrmCommunicationTypes { get; } = new List<CrmCommunicationType>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CrmInstallationStatus> CrmInstallationStatuses { get; } = new List<CrmInstallationStatus>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CrmLeadForward> CrmLeadForwardEntryByNavigations { get; } = new List<CrmLeadForward>();

    [InverseProperty("ForwardFromNavigation")]
    public virtual ICollection<CrmLeadForward> CrmLeadForwardForwardFromNavigations { get; } = new List<CrmLeadForward>();

    [InverseProperty("ForwardToNavigation")]
    public virtual ICollection<CrmLeadForward> CrmLeadForwardForwardToNavigations { get; } = new List<CrmLeadForward>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<CrmSource> CrmSources { get; } = new List<CrmSource>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Cssheet> Cssheets { get; } = new List<Cssheet>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CurrentStock> CurrentStocks { get; } = new List<CurrentStock>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CustomerDelivery> CustomerDeliveryApprovedByNavigations { get; } = new List<CustomerDelivery>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<CustomerDelivery> CustomerDeliveryCancelledByNavigations { get; } = new List<CustomerDelivery>();

    [InverseProperty("DeliveryByNavigation")]
    public virtual ICollection<CustomerDelivery> CustomerDeliveryDeliveryByNavigations { get; } = new List<CustomerDelivery>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<CustomerDemandOrder> CustomerDemandOrderApprovedByNavigations { get; } = new List<CustomerDemandOrder>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<CustomerDemandOrder> CustomerDemandOrderCancelledByNavigations { get; } = new List<CustomerDemandOrder>();

    [InverseProperty("PriceTakenByNavigation")]
    public virtual ICollection<CustomerDemandOrderDetail> CustomerDemandOrderDetails { get; } = new List<CustomerDemandOrderDetail>();

    [InverseProperty("User")]
    public virtual ICollection<CustomerDemandOrder> CustomerDemandOrderUsers { get; } = new List<CustomerDemandOrder>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<CustomerInsurance> CustomerInsurances { get; } = new List<CustomerInsurance>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<DailyLedger> DailyLedgers { get; } = new List<DailyLedger>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<DebitNote> DebitNoteApprovedByNavigations { get; } = new List<DebitNote>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<DebitNote> DebitNoteCancelledByNavigations { get; } = new List<DebitNote>();

    [InverseProperty("User")]
    public virtual ICollection<DebitNote> DebitNoteUsers { get; } = new List<DebitNote>();

    [InverseProperty("User")]
    public virtual ICollection<DefaultSupportUser> DefaultSupportUsers { get; } = new List<DefaultSupportUser>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<DeliveryOrder> DeliveryOrderApprovedByNavigations { get; } = new List<DeliveryOrder>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<DeliveryOrder> DeliveryOrderCancelledByNavigations { get; } = new List<DeliveryOrder>();

    [InverseProperty("DeliveryByNavigation")]
    public virtual ICollection<DeliveryOrder> DeliveryOrderDeliveryByNavigations { get; } = new List<DeliveryOrder>();

    [ForeignKey("DepartmentId")]
    [InverseProperty("SecurityUsers")]
    public virtual Department Department { get; set; } = null!;

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Department> Departments { get; } = new List<Department>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<DepreciationPolicy> DepreciationPolicies { get; } = new List<DepreciationPolicy>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Designation> Designations { get; } = new List<Designation>();

    [InverseProperty("User")]
    public virtual ICollection<DiscountUser> DiscountUsers { get; } = new List<DiscountUser>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Discount> Discounts { get; } = new List<Discount>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<District> Districts { get; } = new List<District>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Division> Divisions { get; } = new List<Division>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("SecurityUsers")]
    public virtual Employee? Employee { get; set; }

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EmployeeAllAuthority> EmployeeAllAuthorityEntryByNavigations { get; } = new List<EmployeeAllAuthority>();

    [InverseProperty("User")]
    public virtual ICollection<EmployeeAllAuthority> EmployeeAllAuthorityUsers { get; } = new List<EmployeeAllAuthority>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EmployeeAssignToDistributor> EmployeeAssignToDistributors { get; } = new List<EmployeeAssignToDistributor>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EmployeeEmployeeAssign> EmployeeEmployeeAssignEntryByNavigations { get; } = new List<EmployeeEmployeeAssign>();

    [InverseProperty("User")]
    public virtual ICollection<EmployeeEmployeeAssign> EmployeeEmployeeAssignUsers { get; } = new List<EmployeeEmployeeAssign>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EmployeeGeneratedSalary> EmployeeGeneratedSalaries { get; } = new List<EmployeeGeneratedSalary>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPaymentApprovedByNavigations { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPaymentCancelledByNavigations { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPaymentEntryByNavigations { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EmployeeLocationAssign> EmployeeLocationAssignEntryByNavigations { get; } = new List<EmployeeLocationAssign>();

    [InverseProperty("User")]
    public virtual ICollection<EmployeeLocationAssign> EmployeeLocationAssignUsers { get; } = new List<EmployeeLocationAssign>();

    [InverseProperty("User")]
    public virtual ICollection<Employee> Employees { get; } = new List<Employee>();

    [ForeignKey("EntryBy")]
    [InverseProperty("InverseEntryByNavigation")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EventLedgerDetail> EventLedgerDetails { get; } = new List<EventLedgerDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EventTaskListMonitoring> EventTaskListMonitorings { get; } = new List<EventTaskListMonitoring>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<EventTask> EventTasks { get; } = new List<EventTask>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ExportLc> ExportLcs { get; } = new List<ExportLc>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<FinancialActivity> FinancialActivities { get; } = new List<FinancialActivity>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<FinancialSubActivity> FinancialSubActivities { get; } = new List<FinancialSubActivity>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<FixedAsset> FixedAssets { get; } = new List<FixedAsset>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<FixedTaskTemplateDocaccess> FixedTaskTemplateDocaccessAssignedUsers { get; } = new List<FixedTaskTemplateDocaccess>();

    [InverseProperty("User")]
    public virtual ICollection<FixedTaskTemplateDocaccess> FixedTaskTemplateDocaccessUsers { get; } = new List<FixedTaskTemplateDocaccess>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<FixedTaskTemplateEmail> FixedTaskTemplateEmailAssignedUsers { get; } = new List<FixedTaskTemplateEmail>();

    [InverseProperty("User")]
    public virtual ICollection<FixedTaskTemplateEmail> FixedTaskTemplateEmailUsers { get; } = new List<FixedTaskTemplateEmail>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<FixedTaskTemplateNotification> FixedTaskTemplateNotificationAssignedUsers { get; } = new List<FixedTaskTemplateNotification>();

    [InverseProperty("User")]
    public virtual ICollection<FixedTaskTemplateNotification> FixedTaskTemplateNotificationUsers { get; } = new List<FixedTaskTemplateNotification>();

    [InverseProperty("User")]
    public virtual ICollection<FixedTaskTemplateResource> FixedTaskTemplateResources { get; } = new List<FixedTaskTemplateResource>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<FixedTaskTemplateViewingOption> FixedTaskTemplateViewingOptionAssignedUsers { get; } = new List<FixedTaskTemplateViewingOption>();

    [InverseProperty("User")]
    public virtual ICollection<FixedTaskTemplateViewingOption> FixedTaskTemplateViewingOptionUsers { get; } = new List<FixedTaskTemplateViewingOption>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Grn> GrnApprovedByNavigations { get; } = new List<Grn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Grn> GrnCancelledByNavigations { get; } = new List<Grn>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Grn> GrnEnteredByNavigations { get; } = new List<Grn>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ImportIn> ImportInApprovedByNavigations { get; } = new List<ImportIn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<ImportIn> ImportInCancelledByNavigations { get; } = new List<ImportIn>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ImportIn> ImportInEnteredByNavigations { get; } = new List<ImportIn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<IndentDistributor> IndentDistributorCancelledByNavigations { get; } = new List<IndentDistributor>();

    [InverseProperty("IndentByNavigation")]
    public virtual ICollection<IndentDistributor> IndentDistributorIndentByNavigations { get; } = new List<IndentDistributor>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SecurityUser> InverseEntryByNavigation { get; } = new List<SecurityUser>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Language> Languages { get; } = new List<Language>();

    [ForeignKey("LevelId")]
    [InverseProperty("SecurityUsers")]
    public virtual Level Level { get; set; } = null!;

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Level> Levels { get; } = new List<Level>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Limstock> Limstocks { get; } = new List<Limstock>();

    [ForeignKey("LocationId")]
    [InverseProperty("SecurityUsers")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Location> Locations { get; } = new List<Location>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<LpurchaseInAdditional> LpurchaseInAdditionals { get; } = new List<LpurchaseInAdditional>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<LpurchaseIn> LpurchaseInApprovedByNavigations { get; } = new List<LpurchaseIn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<LpurchaseIn> LpurchaseInCancelledByNavigations { get; } = new List<LpurchaseIn>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<LpurchaseIn> LpurchaseInEnteredByNavigations { get; } = new List<LpurchaseIn>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<MobileBanner> MobileBanners { get; } = new List<MobileBanner>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<MobileCustomerGroupPointsLevel> MobileCustomerGroupPointsLevels { get; } = new List<MobileCustomerGroupPointsLevel>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<MobileMyList> MobileMyLists { get; } = new List<MobileMyList>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<MobileSalesOrderReview> MobileSalesOrderReviews { get; } = new List<MobileSalesOrderReview>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<MobileSendInvite> MobileSendInvites { get; } = new List<MobileSendInvite>();

    [InverseProperty("CanceledByNavigation")]
    public virtual ICollection<MobileWalletTransaction> MobileWalletTransactionCanceledByNavigations { get; } = new List<MobileWalletTransaction>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<MobileWalletTransaction> MobileWalletTransactionEnteredByNavigations { get; } = new List<MobileWalletTransaction>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<MultiLanguageCaption> MultiLanguageCaptions { get; } = new List<MultiLanguageCaption>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<NotificationConfiguration> NotificationConfigurations { get; } = new List<NotificationConfiguration>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<NotificationReceiver> NotificationReceivers { get; } = new List<NotificationReceiver>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Payment> PaymentApprovedByNavigations { get; } = new List<Payment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PaymentAttachment> PaymentAttachments { get; } = new List<PaymentAttachment>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Payment> PaymentCancelledByNavigations { get; } = new List<Payment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PaymentMode> PaymentModes { get; } = new List<PaymentMode>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<PaymentRequisition> PaymentRequisitionApprovedByNavigations { get; } = new List<PaymentRequisition>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<PaymentRequisition> PaymentRequisitionCancelledByNavigations { get; } = new List<PaymentRequisition>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PaymentRequisition> PaymentRequisitionEntryByNavigations { get; } = new List<PaymentRequisition>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PaymentTerm> PaymentTerms { get; } = new List<PaymentTerm>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PdtBatchDetail> PdtBatchDetails { get; } = new List<PdtBatchDetail>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<PdtJobOrder> PdtJobOrderApprovedByNavigations { get; } = new List<PdtJobOrder>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<PdtJobOrder> PdtJobOrderCancelledByNavigations { get; } = new List<PdtJobOrder>();

    [InverseProperty("SecurityUserNavigation")]
    public virtual ICollection<PdtJobOrder> PdtJobOrderSecurityUserNavigations { get; } = new List<PdtJobOrder>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<PdtProductionRatioInputMaterialDetailTax> PdtProductionRatioInputMaterialDetailTaxes { get; } = new List<PdtProductionRatioInputMaterialDetailTax>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PermanentJourneyPlanner> PermanentJourneyPlanners { get; } = new List<PermanentJourneyPlanner>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Pinvoice> PinvoiceApprovedByNavigations { get; } = new List<Pinvoice>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Pinvoice> PinvoiceCancelledByNavigations { get; } = new List<Pinvoice>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PinvoiceExportAdditional> PinvoiceExportAdditionals { get; } = new List<PinvoiceExportAdditional>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<PinvoiceExport> PinvoiceExportApprovedByNavigations { get; } = new List<PinvoiceExport>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<PinvoiceExport> PinvoiceExportCancelledByNavigations { get; } = new List<PinvoiceExport>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PinvoiceExport> PinvoiceExportEntryByNavigations { get; } = new List<PinvoiceExport>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Point> Points { get; } = new List<Point>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PortInformation> PortInformations { get; } = new List<PortInformation>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<PpmPackage> PpmPackageApprovedByNavigations { get; } = new List<PpmPackage>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<PpmPackage> PpmPackageCancelledByNavigations { get; } = new List<PpmPackage>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<PpmPackage> PpmPackageEntryByNavigations { get; } = new List<PpmPackage>();

    [InverseProperty("ProcessStartedByNavigation")]
    public virtual ICollection<PpmProcessLog> PpmProcessLogs { get; } = new List<PpmProcessLog>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<PreImportIn> PreImportInApprovedByNavigations { get; } = new List<PreImportIn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<PreImportIn> PreImportInCancelledByNavigations { get; } = new List<PreImportIn>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<PreImportIn> PreImportInEnteredByNavigations { get; } = new List<PreImportIn>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<PriceProductBuyer> PriceProductBuyers { get; } = new List<PriceProductBuyer>();

    [InverseProperty("User")]
    public virtual ICollection<PriceUser> PriceUsers { get; } = new List<PriceUser>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Price> Prices { get; } = new List<Price>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Problem> Problems { get; } = new List<Problem>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ProcurementRequisition> ProcurementRequisitionApprovedByNavigations { get; } = new List<ProcurementRequisition>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<ProcurementRequisition> ProcurementRequisitionCancelledByNavigations { get; } = new List<ProcurementRequisition>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ProcurementRequisitionDetail> ProcurementRequisitionDetails { get; } = new List<ProcurementRequisitionDetail>();

    [InverseProperty("RequisitionByNavigation")]
    public virtual ICollection<ProcurementRequisition> ProcurementRequisitionRequisitionByNavigations { get; } = new List<ProcurementRequisition>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductAccount> ProductAccounts { get; } = new List<ProductAccount>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductAdditional> ProductAdditionals { get; } = new List<ProductAdditional>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductAttachment> ProductAttachments { get; } = new List<ProductAttachment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductBonu> ProductBonus { get; } = new List<ProductBonu>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductCharge> ProductCharges { get; } = new List<ProductCharge>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductDimension> ProductDimensions { get; } = new List<ProductDimension>();

    [InverseProperty("EntrybyNavigation")]
    public virtual ICollection<ProductForecastMaster> ProductForecastMasters { get; } = new List<ProductForecastMaster>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductGroupAttachment> ProductGroupAttachments { get; } = new List<ProductGroupAttachment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductGroupTax> ProductGroupTaxes { get; } = new List<ProductGroupTax>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductGroup> ProductGroups { get; } = new List<ProductGroup>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductName> ProductNames { get; } = new List<ProductName>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductRelatedProduct> ProductRelatedProducts { get; } = new List<ProductRelatedProduct>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductStockControl> ProductStockControls { get; } = new List<ProductStockControl>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ProductTaxVmHscode> ProductTaxVmHscodes { get; } = new List<ProductTaxVmHscode>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<ProductTaxVm> ProductTaxVms { get; } = new List<ProductTaxVm>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProductWarranty> ProductWarranties { get; } = new List<ProductWarranty>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Product> Products { get; } = new List<Product>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Profession> Professions { get; } = new List<Profession>();

    [InverseProperty("SavedByNavigation")]
    public virtual ICollection<ProjectCostPhase> ProjectCostPhases { get; } = new List<ProjectCostPhase>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProjectInventoryExe> ProjectInventoryExes { get; } = new List<ProjectInventoryExe>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProjectResourceExe> ProjectResourceExeEntryByNavigations { get; } = new List<ProjectResourceExe>();

    [InverseProperty("User")]
    public virtual ICollection<ProjectResourceExe> ProjectResourceExeUsers { get; } = new List<ProjectResourceExe>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProjectTaskExeAttachment> ProjectTaskExeAttachments { get; } = new List<ProjectTaskExeAttachment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProjectTaskExe> ProjectTaskExes { get; } = new List<ProjectTaskExe>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProjectTaskOhexe> ProjectTaskOhexes { get; } = new List<ProjectTaskOhexe>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProjectTaskResource> ProjectTaskResourceEntryByNavigations { get; } = new List<ProjectTaskResource>();

    [InverseProperty("User")]
    public virtual ICollection<ProjectTaskResource> ProjectTaskResourceUsers { get; } = new List<ProjectTaskResource>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ProjectTask> ProjectTasks { get; } = new List<ProjectTask>();

    [InverseProperty("User")]
    public virtual ICollection<ProjectUser> ProjectUsers { get; } = new List<ProjectUser>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<Project> Projects { get; } = new List<Project>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderApprovedByNavigations { get; } = new List<PurchaseOrder>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderCancelledByNavigations { get; } = new List<PurchaseOrder>();

    [InverseProperty("OrderedByNavigation")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderOrderedByNavigations { get; } = new List<PurchaseOrder>();

    [InverseProperty("PoenteredByNavigation")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderPoenteredByNavigations { get; } = new List<PurchaseOrder>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<PurchaseReturn> PurchaseReturnApprovedByNavigations { get; } = new List<PurchaseReturn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<PurchaseReturn> PurchaseReturnCancelledByNavigations { get; } = new List<PurchaseReturn>();

    [InverseProperty("User")]
    public virtual ICollection<PurchaseReturn> PurchaseReturnUsers { get; } = new List<PurchaseReturn>();

    [InverseProperty("PreparedByNavigation")]
    public virtual ICollection<Quotation> Quotations { get; } = new List<Quotation>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Reason> Reasons { get; } = new List<Reason>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<RechargeManagement> RechargeManagements { get; } = new List<RechargeManagement>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<RegionMaster> RegionMasters { get; } = new List<RegionMaster>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Region> Regions { get; } = new List<Region>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ReplacedProductIn> ReplacedProductInApprovedByNavigations { get; } = new List<ReplacedProductIn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<ReplacedProductIn> ReplacedProductInCancelledByNavigations { get; } = new List<ReplacedProductIn>();

    [InverseProperty("ReceivedByNavigation")]
    public virtual ICollection<ReplacedProductIn> ReplacedProductInReceivedByNavigations { get; } = new List<ReplacedProductIn>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ReplacementOut> ReplacementOutApprovedByNavigations { get; } = new List<ReplacementOut>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<ReplacementOut> ReplacementOutCancelledByNavigations { get; } = new List<ReplacementOut>();

    [InverseProperty("IssuedByNavigation")]
    public virtual ICollection<ReplacementOut> ReplacementOutIssuedByNavigations { get; } = new List<ReplacementOut>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Rmaadjustment> RmaadjustmentApprovedByNavigations { get; } = new List<Rmaadjustment>();

    [InverseProperty("CancelByNavigation")]
    public virtual ICollection<Rmaadjustment> RmaadjustmentCancelByNavigations { get; } = new List<Rmaadjustment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Rmaadjustment> RmaadjustmentEntryByNavigations { get; } = new List<Rmaadjustment>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<RmastockAdjustment> RmastockAdjustmentApprovedByNavigations { get; } = new List<RmastockAdjustment>();

    [InverseProperty("CanceledByNavigation")]
    public virtual ICollection<RmastockAdjustment> RmastockAdjustmentCanceledByNavigations { get; } = new List<RmastockAdjustment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<RmastockAdjustmentDetail> RmastockAdjustmentDetails { get; } = new List<RmastockAdjustmentDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<RmastockAdjustment> RmastockAdjustmentEntryByNavigations { get; } = new List<RmastockAdjustment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Rmastock> Rmastocks { get; } = new List<Rmastock>();

    [InverseProperty("ApprovebyNavigation")]
    public virtual ICollection<Rmatransfer> RmatransferApprovebyNavigations { get; } = new List<Rmatransfer>();

    [InverseProperty("CanceledByNavigation")]
    public virtual ICollection<Rmatransfer> RmatransferCanceledByNavigations { get; } = new List<Rmatransfer>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<RmatransferDetail> RmatransferDetails { get; } = new List<RmatransferDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Rmatransfer> RmatransferEntryByNavigations { get; } = new List<Rmatransfer>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<RmatransferReceive> RmatransferReceives { get; } = new List<RmatransferReceive>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SalaryAllowance> SalaryAllowances { get; } = new List<SalaryAllowance>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SalesCharge> SalesCharges { get; } = new List<SalesCharge>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<SalesInvoice> SalesInvoiceCancelledByNavigations { get; } = new List<SalesInvoice>();

    [InverseProperty("User")]
    public virtual ICollection<SalesInvoice> SalesInvoiceUsers { get; } = new List<SalesInvoice>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<SalesOrder> SalesOrderApprovedByNavigations { get; } = new List<SalesOrder>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SalesOrderAttachment> SalesOrderAttachments { get; } = new List<SalesOrderAttachment>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<SalesOrder> SalesOrderCancelledByNavigations { get; } = new List<SalesOrder>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SalesOrderCharge> SalesOrderCharges { get; } = new List<SalesOrderCharge>();

    [InverseProperty("DeliveryByNavigation")]
    public virtual ICollection<SalesOrderDelivery> SalesOrderDeliveries { get; } = new List<SalesOrderDelivery>();

    [InverseProperty("DiscountTakenByNavigation")]
    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; } = new List<SalesOrderDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SalesOrderDownTime> SalesOrderDownTimes { get; } = new List<SalesOrderDownTime>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SalesOrderExchange> SalesOrderExchanges { get; } = new List<SalesOrderExchange>();

    [InverseProperty("InvoicedByNavigation")]
    public virtual ICollection<SalesOrder> SalesOrderInvoicedByNavigations { get; } = new List<SalesOrder>();

    [InverseProperty("PrmApprovedByNavigation")]
    public virtual ICollection<SalesOrder> SalesOrderPrmApprovedByNavigations { get; } = new List<SalesOrder>();

    [InverseProperty("User")]
    public virtual ICollection<SalesOrder> SalesOrderUsers { get; } = new List<SalesOrder>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<SalesReturn> SalesReturnApprovedByNavigations { get; } = new List<SalesReturn>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<SalesReturn> SalesReturnCancelledByNavigations { get; } = new List<SalesReturn>();

    [InverseProperty("User")]
    public virtual ICollection<SalesReturn> SalesReturnUsers { get; } = new List<SalesReturn>();

    [ForeignKey("SecretQuestionId")]
    [InverseProperty("SecurityUsers")]
    public virtual SecretQuestion? SecretQuestion { get; set; }

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SecretQuestion> SecretQuestions { get; } = new List<SecretQuestion>();

    [InverseProperty("User")]
    public virtual ICollection<SecurityActivityUserAccountsHead> SecurityActivityUserAccountsHeads { get; } = new List<SecurityActivityUserAccountsHead>();

    [InverseProperty("User")]
    public virtual ICollection<SecurityActivityUserBgpm> SecurityActivityUserBgpms { get; } = new List<SecurityActivityUserBgpm>();

    [InverseProperty("User")]
    public virtual ICollection<SecurityActivityUserBuyerBe> SecurityActivityUserBuyerBes { get; } = new List<SecurityActivityUserBuyerBe>();

    [InverseProperty("User")]
    public virtual ICollection<SecurityActivityUserProductGroup> SecurityActivityUserProductGroups { get; } = new List<SecurityActivityUserProductGroup>();

    [InverseProperty("SecurityUser")]
    public virtual ICollection<SecurityReportUser> SecurityReportUsers { get; } = new List<SecurityReportUser>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SecurityUserAttachment> SecurityUserAttachmentEntryByNavigations { get; } = new List<SecurityUserAttachment>();

    [InverseProperty("SecurityUserNavigation")]
    public virtual ICollection<SecurityUserAttachment> SecurityUserAttachmentSecurityUserNavigations { get; } = new List<SecurityUserAttachment>();

    [InverseProperty("SecurityUser")]
    public virtual ICollection<SecurityUserDetailLocation> SecurityUserDetailLocations { get; } = new List<SecurityUserDetailLocation>();

    [InverseProperty("SecurityUser")]
    public virtual ICollection<SecurityUserDetail> SecurityUserDetails { get; } = new List<SecurityUserDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SecurityUserMacaddress> SecurityUserMacaddressEntryByNavigations { get; } = new List<SecurityUserMacaddress>();

    [InverseProperty("SecurityUser")]
    public virtual ICollection<SecurityUserMacaddress> SecurityUserMacaddressSecurityUsers { get; } = new List<SecurityUserMacaddress>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SecurityUserOtpassword> SecurityUserOtpasswordEntryByNavigations { get; } = new List<SecurityUserOtpassword>();

    [InverseProperty("SecurityUser")]
    public virtual ICollection<SecurityUserOtpassword> SecurityUserOtpasswordSecurityUsers { get; } = new List<SecurityUserOtpassword>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<ServiceUpgradeDowngrade> ServiceUpgradeDowngrades { get; } = new List<ServiceUpgradeDowngrade>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Size> Sizes { get; } = new List<Size>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Sla> SlaCancelledByNavigations { get; } = new List<Sla>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Sla> SlaEntryByNavigations { get; } = new List<Sla>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SpareAddOn> SpareAddOns { get; } = new List<SpareAddOn>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<StockAdjustment> StockAdjustmentApprovedByNavigations { get; } = new List<StockAdjustment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockAdjustmentDetail> StockAdjustmentDetails { get; } = new List<StockAdjustmentDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockAdjustment> StockAdjustmentEntryByNavigations { get; } = new List<StockAdjustment>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockInTransit> StockInTransits { get; } = new List<StockInTransit>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<StockTransfer> StockTransferApprovedByNavigations { get; } = new List<StockTransfer>();

    [InverseProperty("CanceledByNavigation")]
    public virtual ICollection<StockTransfer> StockTransferCanceledByNavigations { get; } = new List<StockTransfer>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<StockTransferDetailTax> StockTransferDetailTaxes { get; } = new List<StockTransferDetailTax>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockTransferDetail> StockTransferDetails { get; } = new List<StockTransferDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockTransfer> StockTransferEntryByNavigations { get; } = new List<StockTransfer>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<StockTransferInvoice> StockTransferInvoiceApprovedByNavigations { get; } = new List<StockTransferInvoice>();

    [InverseProperty("CanceledByNavigation")]
    public virtual ICollection<StockTransferInvoice> StockTransferInvoiceCanceledByNavigations { get; } = new List<StockTransferInvoice>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockTransferInvoiceDetail> StockTransferInvoiceDetails { get; } = new List<StockTransferInvoiceDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockTransferInvoice> StockTransferInvoiceEntryByNavigations { get; } = new List<StockTransferInvoice>();

    [InverseProperty("TransferReceivedByNavigation")]
    public virtual ICollection<StockTransferInvoice> StockTransferInvoiceTransferReceivedByNavigations { get; } = new List<StockTransferInvoice>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<StockTransferReceive> StockTransferReceives { get; } = new List<StockTransferReceive>();

    [InverseProperty("TransferReceivedByNavigation")]
    public virtual ICollection<StockTransfer> StockTransferTransferReceivedByNavigations { get; } = new List<StockTransfer>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SubGroup> SubGroups { get; } = new List<SubGroup>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SubsidiaryAccount> SubsidiaryAccounts { get; } = new List<SubsidiaryAccount>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SupplierGroup> SupplierGroups { get; } = new List<SupplierGroup>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<SupplierMonthlyBalance> SupplierMonthlyBalances { get; } = new List<SupplierMonthlyBalance>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<Supplier> Suppliers { get; } = new List<Supplier>();

    [InverseProperty("CreatedBy1")]
    public virtual ICollection<SupportTicketComment> SupportTicketComments { get; } = new List<SupportTicketComment>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TargetBuyerProduct> TargetBuyerProducts { get; } = new List<TargetBuyerProduct>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TargetBuyer> TargetBuyers { get; } = new List<TargetBuyer>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TargetSpbuyerProduct> TargetSpbuyerProducts { get; } = new List<TargetSpbuyerProduct>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TargetSpproduct> TargetSpproducts { get; } = new List<TargetSpproduct>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TargetSp> TargetSps { get; } = new List<TargetSp>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<TaskDocaccess> TaskDocaccessAssignedUsers { get; } = new List<TaskDocaccess>();

    [InverseProperty("User")]
    public virtual ICollection<TaskDocaccess> TaskDocaccessUsers { get; } = new List<TaskDocaccess>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<TaskEmail> TaskEmailAssignedUsers { get; } = new List<TaskEmail>();

    [InverseProperty("User")]
    public virtual ICollection<TaskEmail> TaskEmailUsers { get; } = new List<TaskEmail>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<TaskNotification> TaskNotificationAssignedUsers { get; } = new List<TaskNotification>();

    [InverseProperty("User")]
    public virtual ICollection<TaskNotification> TaskNotificationUsers { get; } = new List<TaskNotification>();

    [InverseProperty("AssignedUser")]
    public virtual ICollection<TaskViewingOption> TaskViewingOptionAssignedUsers { get; } = new List<TaskViewingOption>();

    [InverseProperty("User")]
    public virtual ICollection<TaskViewingOption> TaskViewingOptionUsers { get; } = new List<TaskViewingOption>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TaxPriceConfiguration> TaxPriceConfigurations { get; } = new List<TaxPriceConfiguration>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<TaxendingBalance> TaxendingBalances { get; } = new List<TaxendingBalance>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<TaxincreaseDecreaseTransaction> TaxincreaseDecreaseTransactions { get; } = new List<TaxincreaseDecreaseTransaction>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<TaxincreaseDecreaseType> TaxincreaseDecreaseTypes { get; } = new List<TaxincreaseDecreaseType>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TemplateInformation> TemplateInformations { get; } = new List<TemplateInformation>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<ThinksToDo> ThinksToDos { get; } = new List<ThinksToDo>();

    [InverseProperty("User")]
    public virtual ICollection<TransactionAgingDetail> TransactionAgingDetails { get; } = new List<TransactionAgingDetail>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<TransferOrder> TransferOrderApprovedByNavigations { get; } = new List<TransferOrder>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<TransferOrder> TransferOrderCancelledByNavigations { get; } = new List<TransferOrder>();

    [InverseProperty("TransferByNavigation")]
    public virtual ICollection<TransferOrder> TransferOrderTransferByNavigations { get; } = new List<TransferOrder>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<TransferStock> TransferStocks { get; } = new List<TransferStock>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<UnitType> UnitTypes { get; } = new List<UnitType>();

    [InverseProperty("User")]
    public virtual ICollection<UserEntryExit> UserEntryExits { get; } = new List<UserEntryExit>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VattaxAdjustment> VattaxAdjustments { get; } = new List<VattaxAdjustment>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<VehicleExpense> VehicleExpenseApprovedByNavigations { get; } = new List<VehicleExpense>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleExpense> VehicleExpenseEnteredByNavigations { get; } = new List<VehicleExpense>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleFareChart> VehicleFareCharts { get; } = new List<VehicleFareChart>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleFuelConsumption> VehicleFuelConsumptions { get; } = new List<VehicleFuelConsumption>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleFuelRate> VehicleFuelRates { get; } = new List<VehicleFuelRate>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleGroup> VehicleGroups { get; } = new List<VehicleGroup>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleInformationAttachment> VehicleInformationAttachments { get; } = new List<VehicleInformationAttachment>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleInformation> VehicleInformations { get; } = new List<VehicleInformation>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<VehicleMovement> VehicleMovementApprovedByNavigations { get; } = new List<VehicleMovement>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleMovementDetailOverHead> VehicleMovementDetailOverHeads { get; } = new List<VehicleMovementDetailOverHead>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleMovementDetail> VehicleMovementDetails { get; } = new List<VehicleMovementDetail>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleMovement> VehicleMovementEnteredByNavigations { get; } = new List<VehicleMovement>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleRenewableCharge> VehicleRenewableCharges { get; } = new List<VehicleRenewableCharge>();

    [InverseProperty("EnteredByNavigation")]
    public virtual ICollection<VehicleType> VehicleTypes { get; } = new List<VehicleType>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<VisitConvence> VisitConvenceApprovedByNavigations { get; } = new List<VisitConvence>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<VisitConvence> VisitConvenceCancelledByNavigations { get; } = new List<VisitConvence>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<VisitConvenceDetail> VisitConvenceDetails { get; } = new List<VisitConvenceDetail>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<VisitConvence> VisitConvenceEntryByNavigations { get; } = new List<VisitConvence>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<VisitExecutionDetail> VisitExecutionDetails { get; } = new List<VisitExecutionDetail>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<VisitPlanExecution> VisitPlanExecutionApprovedByNavigations { get; } = new List<VisitPlanExecution>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<VisitPlanExecution> VisitPlanExecutionCancelledByNavigations { get; } = new List<VisitPlanExecution>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<VisitPlanExecution> VisitPlanExecutionEntryByNavigations { get; } = new List<VisitPlanExecution>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<Voucher> VoucherApprovedByNavigations { get; } = new List<Voucher>();

    [InverseProperty("CancelledByNavigation")]
    public virtual ICollection<Voucher> VoucherCancelledByNavigations { get; } = new List<Voucher>();

    [InverseProperty("PostedByNavigation")]
    public virtual ICollection<Voucher> VoucherPostedByNavigations { get; } = new List<Voucher>();

    [InverseProperty("PreparedByNavigation")]
    public virtual ICollection<Voucher> VoucherPreparedByNavigations { get; } = new List<Voucher>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<WeeklyHoliday> WeeklyHolidays { get; } = new List<WeeklyHoliday>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<YearEndClosing> YearEndClosings { get; } = new List<YearEndClosing>();

    [InverseProperty("EntryByNavigation")]
    public virtual ICollection<YearlyHoliday> YearlyHolidays { get; } = new List<YearlyHoliday>();
}
