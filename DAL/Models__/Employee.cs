using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Employee")]
[Index("Code", "Name", Name = "CN")]
public partial class Employee
{
    [Key]
    public long EmployeeId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long UserId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string SalesPerson { get; set; } = null!;

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long DesignationId { get; set; }

    [Column("IMEINo")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Imeino { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DeliveryMan { get; set; }

    public long? DepartmentId { get; set; }

    public long? BuyerId { get; set; }

    public long? AccountsId { get; set; }

    public double? MonthlySalary { get; set; }

    public double? SalesCommPecentage { get; set; }

    [Required]
    public bool? Active { get; set; }

    public double? CostToCompany { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("Employees")]
    public virtual Account? Accounts { get; set; }

    [InverseProperty("Employee")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [InverseProperty("InchargeNavigation")]
    public virtual ICollection<Area> Areas { get; } = new List<Area>();

    [InverseProperty("PreviousUserNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangePreviousUserNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("RequestedByNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeRequestedByNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("RequiredUserNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeRequiredUserNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("BrandManager")]
    public virtual ICollection<Brand> Brands { get; } = new List<Brand>();

    [ForeignKey("BuyerId")]
    [InverseProperty("Employees")]
    public virtual Buyer? Buyer { get; set; }

    [InverseProperty("RequestedByNavigation")]
    public virtual ICollection<BuyerBooking> BuyerBookings { get; } = new List<BuyerBooking>();

    [InverseProperty("Employee")]
    public virtual ICollection<Buyer> BuyerEmployees { get; } = new List<Buyer>();

    [InverseProperty("Supervisor")]
    public virtual ICollection<Buyer> BuyerSupervisors { get; } = new List<Buyer>();

    [InverseProperty("Employee")]
    public virtual ICollection<CampaignDetail> CampaignDetails { get; } = new List<CampaignDetail>();

    [InverseProperty("CategoryManager")]
    public virtual ICollection<Category> Categories { get; } = new List<Category>();

    [InverseProperty("ChallanRequestedByNavigation")]
    public virtual ICollection<ChallanOrder> ChallanOrderChallanRequestedByNavigations { get; } = new List<ChallanOrder>();

    [InverseProperty("DeliveryPersonNavigation")]
    public virtual ICollection<ChallanOrder> ChallanOrderDeliveryPersonNavigations { get; } = new List<ChallanOrder>();

    [InverseProperty("Employee")]
    public virtual ICollection<ChallanOrder> ChallanOrderEmployees { get; } = new List<ChallanOrder>();

    [InverseProperty("ReceivedByNavigation")]
    public virtual ICollection<ChallanOrder> ChallanOrderReceivedByNavigations { get; } = new List<ChallanOrder>();

    [InverseProperty("SalesPerson")]
    public virtual ICollection<ChallanOrder> ChallanOrderSalesPeople { get; } = new List<ChallanOrder>();

    [InverseProperty("ReceiveByNavigation")]
    public virtual ICollection<ChallanReturn> ChallanReturnReceiveByNavigations { get; } = new List<ChallanReturn>();

    [InverseProperty("ReturnByNavigation")]
    public virtual ICollection<ChallanReturn> ChallanReturnReturnByNavigations { get; } = new List<ChallanReturn>();

    [InverseProperty("CollectedByNavigation")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Employees")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Employee")]
    public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

    [InverseProperty("ProposedByNavigation")]
    public virtual ICollection<ConditionalCreditDay> ConditionalCreditDays { get; } = new List<ConditionalCreditDay>();

    [InverseProperty("RequestedByNavigation")]
    public virtual ICollection<ConditionalCreditLimitRequisition> ConditionalCreditLimitRequisitions { get; } = new List<ConditionalCreditLimitRequisition>();

    [InverseProperty("LimitRequestedByNavigation")]
    public virtual ICollection<ConditionalLimit> ConditionalLimits { get; } = new List<ConditionalLimit>();

    [InverseProperty("RequestedByNavigation")]
    public virtual ICollection<CorpQuotation> CorpQuotationRequestedByNavigations { get; } = new List<CorpQuotation>();

    [InverseProperty("RequestedByNavigation")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisionRequestedByNavigations { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("SampleRequestedByNavigation")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisionSampleRequestedByNavigations { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("SampleRequestedByNavigation")]
    public virtual ICollection<CorpQuotation> CorpQuotationSampleRequestedByNavigations { get; } = new List<CorpQuotation>();

    [InverseProperty("ResponsibleEmployee")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitorings { get; } = new List<CreditCollectionMonitoring>();

    [InverseProperty("RequisitionRequestedByNavigation")]
    public virtual ICollection<CreditNoteRequisition> CreditNoteRequisitions { get; } = new List<CreditNoteRequisition>();

    [InverseProperty("AssignedEngineerNavigation")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetailAssignedEngineerNavigations { get; } = new List<CrmBuyerSurveyDetail>();

    [InverseProperty("BillCollector")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetailBillCollectors { get; } = new List<CrmBuyerSurveyDetail>();

    [InverseProperty("Employee")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetailEmployees { get; } = new List<CrmBuyerSurveyDetail>();

    [InverseProperty("CscreatedByNavigation")]
    public virtual ICollection<Cssheet> Cssheets { get; } = new List<Cssheet>();

    [InverseProperty("Employee")]
    public virtual ICollection<CustomerDemandOrder> CustomerDemandOrders { get; } = new List<CustomerDemandOrder>();

    [InverseProperty("Employee")]
    public virtual ICollection<CustomerStatus> CustomerStatuses { get; } = new List<CustomerStatus>();

    [InverseProperty("Employee")]
    public virtual ICollection<DeliveryOrder> DeliveryOrders { get; } = new List<DeliveryOrder>();

    [ForeignKey("DepartmentId")]
    [InverseProperty("Employees")]
    public virtual Department? Department { get; set; }

    [ForeignKey("DesignationId")]
    [InverseProperty("Employees")]
    public virtual Designation Designation { get; set; } = null!;

    [InverseProperty("Employee")]
    public virtual ICollection<DistributorAndAccountsHeadAssignHistory> DistributorAndAccountsHeadAssignHistories { get; } = new List<DistributorAndAccountsHeadAssignHistory>();

    [InverseProperty("InCharge")]
    public virtual ICollection<District> Districts { get; } = new List<District>();

    [InverseProperty("InCharge")]
    public virtual ICollection<Division> Divisions { get; } = new List<Division>();

    [InverseProperty("MasterEmployee")]
    public virtual ICollection<EmployeeAssignToDistributor> EmployeeAssignToDistributors { get; } = new List<EmployeeAssignToDistributor>();

    [InverseProperty("EmployeeEmployee")]
    public virtual ICollection<EmployeeEmployeeAssign> EmployeeEmployeeAssigns { get; } = new List<EmployeeEmployeeAssign>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeGeneratedSalary> EmployeeGeneratedSalaries { get; } = new List<EmployeeGeneratedSalary>();

    [InverseProperty("CurrentUser")]
    public virtual ICollection<FixedAsset> FixedAssets { get; } = new List<FixedAsset>();

    [InverseProperty("IndentRequestedByNavigation")]
    public virtual ICollection<IndentDistributor> IndentDistributors { get; } = new List<IndentDistributor>();

    [ForeignKey("LocationId")]
    [InverseProperty("Employees")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("RequestedByNavigation")]
    public virtual ICollection<PaymentRequisition> PaymentRequisitions { get; } = new List<PaymentRequisition>();

    [InverseProperty("PaymentByNavigation")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [InverseProperty("Employee")]
    public virtual ICollection<PermanentJourneyPlanner> PermanentJourneyPlanners { get; } = new List<PermanentJourneyPlanner>();

    [InverseProperty("Employee")]
    public virtual ICollection<PinvoiceExport> PinvoiceExports { get; } = new List<PinvoiceExport>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<PpmPackage> PpmPackages { get; } = new List<PpmPackage>();

    [InverseProperty("Employee")]
    public virtual ICollection<ProcurementRequisition> ProcurementRequisitions { get; } = new List<ProcurementRequisition>();

    [InverseProperty("GroupManager")]
    public virtual ICollection<ProductGroup> ProductGroups { get; } = new List<ProductGroup>();

    [InverseProperty("ProductManager")]
    public virtual ICollection<Product> Products { get; } = new List<Product>();

    [InverseProperty("Employee")]
    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; } = new List<PurchaseOrder>();

    [InverseProperty("Incharge")]
    public virtual ICollection<RegionMaster> RegionMasters { get; } = new List<RegionMaster>();

    [InverseProperty("Incharge")]
    public virtual ICollection<Region> Regions { get; } = new List<Region>();

    [InverseProperty("Employee")]
    public virtual ICollection<SalesOrderDelivery> SalesOrderDeliveries { get; } = new List<SalesOrderDelivery>();

    [InverseProperty("Employee")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();

    [InverseProperty("Employee")]
    public virtual ICollection<SecurityUser> SecurityUsers { get; } = new List<SecurityUser>();

    [InverseProperty("Employee")]
    public virtual ICollection<Supplier> Suppliers { get; } = new List<Supplier>();

    [InverseProperty("AssignedToNavigation")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();

    [InverseProperty("Employee")]
    public virtual ICollection<TargetSpbuyerProduct> TargetSpbuyerProducts { get; } = new List<TargetSpbuyerProduct>();

    [InverseProperty("Employee")]
    public virtual ICollection<TargetSpproduct> TargetSpproducts { get; } = new List<TargetSpproduct>();

    [InverseProperty("Employee")]
    public virtual ICollection<TargetSp> TargetSps { get; } = new List<TargetSp>();

    [InverseProperty("AssignToNavigation")]
    public virtual ICollection<TicketAssign> TicketAssignAssignToNavigations { get; } = new List<TicketAssign>();

    [InverseProperty("ExistingAssignNavigation")]
    public virtual ICollection<TicketAssign> TicketAssignExistingAssignNavigations { get; } = new List<TicketAssign>();

    [InverseProperty("SettledByNavigation")]
    public virtual ICollection<TransactionAgingDetail> TransactionAgingDetails { get; } = new List<TransactionAgingDetail>();

    [InverseProperty("Employee")]
    public virtual ICollection<TransferOrder> TransferOrders { get; } = new List<TransferOrder>();

    [ForeignKey("UserId")]
    [InverseProperty("Employees")]
    public virtual SecurityUser User { get; set; } = null!;

    [InverseProperty("Driver")]
    public virtual ICollection<VehicleInformation> VehicleInformations { get; } = new List<VehicleInformation>();

    [InverseProperty("Employee")]
    public virtual ICollection<VisitPlanExecution> VisitPlanExecutions { get; } = new List<VisitPlanExecution>();
}
