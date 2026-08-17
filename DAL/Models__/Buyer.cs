using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer")]
[Index("Name", Name = "Buy1")]
[Index("CompanyId", "GroupId", Name = "Buy2")]
[Index("Active", Name = "Buy3")]
public partial class Buyer
{
    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Key]
    public long BuyerId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Code { get; set; }

    public long GroupId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Initial { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Designation { get; set; }

    public long? ProfessionId { get; set; }

    [Column("CPPhone")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Cpphone { get; set; }

    [Column("CPEmail")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Cpemail { get; set; }

    [Column("CPNID")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Cpnid { get; set; }

    public long EmployeeId { get; set; }

    public long? DealingDepartmentId { get; set; }

    public long? AreaId { get; set; }

    public double? Lat { get; set; }

    public double? Longitude { get; set; }

    public bool Active { get; set; }

    public bool Combind { get; set; }

    public long? BuyerGradingId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? AsCompanyId { get; set; }

    public long? SupplierId { get; set; }

    public long? AhLandMarkId { get; set; }

    public long? SourceId { get; set; }

    public long? FollowerId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ReferenceName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReferenceNumber { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? OrganizationName { get; set; }

    public long? StatusId { get; set; }

    public long? SalesTeamId { get; set; }

    public byte[]? BuisnessCard { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Attention { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ClientCompanyId { get; set; }

    [StringLength(100)]
    public string? NativeNameBangla { get; set; }

    public long? BuyerTypeId { get; set; }

    [Column("BIN")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Bin { get; set; }

    public long? BuyerSubGroupId { get; set; }

    public long? SupervisorId { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitions { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("Buyer")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [ForeignKey("AhLandMarkId")]
    [InverseProperty("Buyers")]
    public virtual AhLandMark? AhLandMark { get; set; }

    [ForeignKey("AreaId")]
    [InverseProperty("Buyers")]
    public virtual Area? Area { get; set; }

    [ForeignKey("AsCompanyId")]
    [InverseProperty("BuyerAsCompanies")]
    public virtual Company? AsCompany { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerAdditional> BuyerAdditionals { get; } = new List<BuyerAdditional>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerAgreementCredit> BuyerAgreementCredits { get; } = new List<BuyerAgreementCredit>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerAttachment> BuyerAttachments { get; } = new List<BuyerAttachment>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerBooking> BuyerBookings { get; } = new List<BuyerBooking>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerBusiness> BuyerBusinesses { get; } = new List<BuyerBusiness>();

    [InverseProperty("Buyer")]
    public virtual BuyerCredential? BuyerCredential { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerCreditCard> BuyerCreditCards { get; } = new List<BuyerCreditCard>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerCreditManagementPg> BuyerCreditManagementPgs { get; } = new List<BuyerCreditManagementPg>();

    [InverseProperty("Buyer")]
    public virtual BuyerFinancial? BuyerFinancial { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerIntroducerNote> BuyerIntroducerNotes { get; } = new List<BuyerIntroducerNote>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerLedgerGroupAssign> BuyerLedgerGroupAssigns { get; } = new List<BuyerLedgerGroupAssign>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerMedicalRequest> BuyerMedicalRequests { get; } = new List<BuyerMedicalRequest>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerMonthlyBalance> BuyerMonthlyBalances { get; } = new List<BuyerMonthlyBalance>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerOverDueInterestLogDetail> BuyerOverDueInterestLogDetails { get; } = new List<BuyerOverDueInterestLogDetail>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerOverDueInterestLog> BuyerOverDueInterestLogs { get; } = new List<BuyerOverDueInterestLog>();

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerPersonal> BuyerPersonals { get; } = new List<BuyerPersonal>();

    [ForeignKey("BuyerSubGroupId")]
    [InverseProperty("Buyers")]
    public virtual BuyerSubGroup? BuyerSubGroup { get; set; }

    [ForeignKey("BuyerTypeId")]
    [InverseProperty("Buyers")]
    public virtual BuyerType? BuyerType { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<ChallanOrder> ChallanOrders { get; } = new List<ChallanOrder>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ChallanReturn> ChallanReturns { get; } = new List<ChallanReturn>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ChequeAwb> ChequeAwbs { get; } = new List<ChequeAwb>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CollectionBuyer> CollectionBuyers { get; } = new List<CollectionBuyer>();

    [InverseProperty("Buyer")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerCompanies")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Buyer")]
    public virtual ICollection<ComplainReceivedDetail> ComplainReceivedDetails { get; } = new List<ComplainReceivedDetail>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ComplainReceived> ComplainReceiveds { get; } = new List<ComplainReceived>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ConditionalCreditDay> ConditionalCreditDays { get; } = new List<ConditionalCreditDay>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ConditionalCreditLimitRequisitionDetail> ConditionalCreditLimitRequisitionDetails { get; } = new List<ConditionalCreditLimitRequisitionDetail>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ConditionalLimit> ConditionalLimits { get; } = new List<ConditionalLimit>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisions { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CorpQuotation> CorpQuotations { get; } = new List<CorpQuotation>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitorings { get; } = new List<CreditCollectionMonitoring>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CreditManagementLog> CreditManagementLogs { get; } = new List<CreditManagementLog>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CreditNote> CreditNotes { get; } = new List<CreditNote>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CrmBuyerCommunication> CrmBuyerCommunications { get; } = new List<CrmBuyerCommunication>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetails { get; } = new List<CrmBuyerSurveyDetail>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CrmLeadForward> CrmLeadForwards { get; } = new List<CrmLeadForward>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CustomerDelivery> CustomerDeliveries { get; } = new List<CustomerDelivery>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CustomerDeliveryDetail> CustomerDeliveryDetails { get; } = new List<CustomerDeliveryDetail>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CustomerDemandOrder> CustomerDemandOrders { get; } = new List<CustomerDemandOrder>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CustomerInsuranceHistory> CustomerInsuranceHistories { get; } = new List<CustomerInsuranceHistory>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CustomerInsurance> CustomerInsurances { get; } = new List<CustomerInsurance>();

    [InverseProperty("Buyer")]
    public virtual ICollection<CustomerStatus> CustomerStatuses { get; } = new List<CustomerStatus>();

    [InverseProperty("Buyer")]
    public virtual ICollection<DiscountProductGroupBuyer> DiscountProductGroupBuyers { get; } = new List<DiscountProductGroupBuyer>();

    [InverseProperty("Buyer")]
    public virtual ICollection<DistributorAndAccountsHeadAssignHistory> DistributorAndAccountsHeadAssignHistories { get; } = new List<DistributorAndAccountsHeadAssignHistory>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("BuyerEmployees")]
    public virtual Employee Employee { get; set; } = null!;

    [InverseProperty("Distributor")]
    public virtual ICollection<EmployeeAssignToDistributor> EmployeeAssignToDistributors { get; } = new List<EmployeeAssignToDistributor>();

    [InverseProperty("Buyer")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPayments { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [InverseProperty("Buyer")]
    public virtual ICollection<Employee> Employees { get; } = new List<Employee>();

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("Buyer")]
    public virtual ICollection<EventLedgerDetail> EventLedgerDetails { get; } = new List<EventLedgerDetail>();

    [InverseProperty("B2bbuyer")]
    public virtual ICollection<ExportLc> ExportLcB2bbuyers { get; } = new List<ExportLc>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ExportLc> ExportLcBuyers { get; } = new List<ExportLc>();

    [ForeignKey("FollowerId")]
    [InverseProperty("BuyerFollowers")]
    public virtual SecurityUser? Follower { get; set; }

    [ForeignKey("GroupId")]
    [InverseProperty("Buyers")]
    public virtual BuyerGroup Group { get; set; } = null!;

    [InverseProperty("Buyer")]
    public virtual ICollection<IndentDistributor> IndentDistributors { get; } = new List<IndentDistributor>();

    [InverseProperty("Buyer")]
    public virtual ICollection<InvoiceTemplate> InvoiceTemplates { get; } = new List<InvoiceTemplate>();

    [ForeignKey("LocationId")]
    [InverseProperty("Buyers")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Buyer")]
    public virtual ICollection<MobileMyList> MobileMyLists { get; } = new List<MobileMyList>();

    [InverseProperty("FromUser")]
    public virtual ICollection<MobileNotification> MobileNotificationFromUsers { get; } = new List<MobileNotification>();

    [InverseProperty("ToUser")]
    public virtual ICollection<MobileNotification> MobileNotificationToUsers { get; } = new List<MobileNotification>();

    [InverseProperty("Buyer")]
    public virtual ICollection<MobileSendInvite> MobileSendInvites { get; } = new List<MobileSendInvite>();

    [InverseProperty("Distributor")]
    public virtual ICollection<PermanentJourneyPlanner> PermanentJourneyPlanners { get; } = new List<PermanentJourneyPlanner>();

    [InverseProperty("B2bBuyer")]
    public virtual ICollection<PinvoiceExport> PinvoiceExportB2bBuyers { get; } = new List<PinvoiceExport>();

    [InverseProperty("Buyer")]
    public virtual ICollection<PinvoiceExport> PinvoiceExportBuyers { get; } = new List<PinvoiceExport>();

    [InverseProperty("Buyer")]
    public virtual ICollection<Point> Points { get; } = new List<Point>();

    [InverseProperty("Buyer")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurreds { get; } = new List<PpmBenefitIncurred>();

    [InverseProperty("Buyer")]
    public virtual ICollection<PriceProductBuyer> PriceProductBuyers { get; } = new List<PriceProductBuyer>();

    [InverseProperty("Buyer")]
    public virtual ICollection<PriceProductGroupBuyer> PriceProductGroupBuyers { get; } = new List<PriceProductGroupBuyer>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ProductReview> ProductReviews { get; } = new List<ProductReview>();

    [InverseProperty("Buyer")]
    public virtual ICollection<ProductTax> ProductTaxes { get; } = new List<ProductTax>();

    [ForeignKey("ProfessionId")]
    [InverseProperty("Buyers")]
    public virtual Profession? Profession { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<Project> Projects { get; } = new List<Project>();

    [InverseProperty("Customer")]
    public virtual ICollection<RechargeManagement> RechargeManagements { get; } = new List<RechargeManagement>();

    [InverseProperty("Buyer")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [InverseProperty("Buyer")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();

    [InverseProperty("Buyer")]
    public virtual ICollection<SalesReturn> SalesReturns { get; } = new List<SalesReturn>();

    [ForeignKey("SalesTeamId")]
    [InverseProperty("Buyers")]
    public virtual SalesTeam? SalesTeam { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<SecurityActivityUserBgpm> SecurityActivityUserBgpms { get; } = new List<SecurityActivityUserBgpm>();

    [InverseProperty("Buyer")]
    public virtual ICollection<SecurityActivityUserBuyerBe> SecurityActivityUserBuyerBes { get; } = new List<SecurityActivityUserBuyerBe>();

    [InverseProperty("Buyer")]
    public virtual ICollection<Sla> Slas { get; } = new List<Sla>();

    [ForeignKey("SourceId")]
    [InverseProperty("Buyers")]
    public virtual CrmSource? Source { get; set; }

    [ForeignKey("StatusId")]
    [InverseProperty("Buyers")]
    public virtual CrmBuyerStatus? Status { get; set; }

    [ForeignKey("SupervisorId")]
    [InverseProperty("BuyerSupervisors")]
    public virtual Employee? Supervisor { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("Buyers")]
    public virtual Supplier? Supplier { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<TargetBuyerProduct> TargetBuyerProducts { get; } = new List<TargetBuyerProduct>();

    [InverseProperty("Buyer")]
    public virtual ICollection<TargetBuyer> TargetBuyers { get; } = new List<TargetBuyer>();

    [InverseProperty("Buyer")]
    public virtual ICollection<TargetSpbuyerProduct> TargetSpbuyerProducts { get; } = new List<TargetSpbuyerProduct>();

    [InverseProperty("Buyer")]
    public virtual ICollection<TempCreditRealizationMatrixLeft> TempCreditRealizationMatrixLefts { get; } = new List<TempCreditRealizationMatrixLeft>();

    [InverseProperty("Buyer")]
    public virtual ICollection<TempCreditRealizationMatrixRight> TempCreditRealizationMatrixRights { get; } = new List<TempCreditRealizationMatrixRight>();

    [InverseProperty("Buyer")]
    public virtual ICollection<TransactionAging> TransactionAgings { get; } = new List<TransactionAging>();

    [InverseProperty("Buyer")]
    public virtual ICollection<VataitopeningBalance> VataitopeningBalances { get; } = new List<VataitopeningBalance>();

    [InverseProperty("Buyer")]
    public virtual ICollection<VehicleMovement> VehicleMovements { get; } = new List<VehicleMovement>();

    [InverseProperty("Buyer")]
    public virtual ICollection<VisitPlanExecution> VisitPlanExecutions { get; } = new List<VisitPlanExecution>();
}
