using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project")]
public partial class Project
{
    [Key]
    public long ProjectId { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    public long? EnteredBy { get; set; }

    public long? CompanyId { get; set; }

    public long? ProjectGroupId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? ContractValue { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BuyerAccountManager { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [Column("NOAAcceptanceLetterSubmissionDate", TypeName = "datetime")]
    public DateTime? NoaacceptanceLetterSubmissionDate { get; set; }

    public double? PerformanceSecurityAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ValidityOfPerformanceSecurityDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastDateOfPerformanceSecuritySubmission { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ContractSigningDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Priority { get; set; }

    public long? DefaultLocationId { get; set; }

    [InverseProperty("Project")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitions { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("Project")]
    public virtual ICollection<AssetStatusChange> AssetStatusChanges { get; } = new List<AssetStatusChange>();

    [InverseProperty("Project")]
    public virtual ICollection<BadStock> BadStocks { get; } = new List<BadStock>();

    [InverseProperty("Project")]
    public virtual ICollection<BadstockAdjustment> BadstockAdjustments { get; } = new List<BadstockAdjustment>();

    [ForeignKey("BuyerId")]
    [InverseProperty("Projects")]
    public virtual Buyer? Buyer { get; set; }

    [InverseProperty("Project")]
    public virtual ICollection<ChallanOrder> ChallanOrders { get; } = new List<ChallanOrder>();

    [InverseProperty("Project")]
    public virtual ICollection<ChallanReturn> ChallanReturns { get; } = new List<ChallanReturn>();

    [InverseProperty("Project")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Projects")]
    public virtual Company? Company { get; set; }

    [InverseProperty("Project")]
    public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

    [InverseProperty("Project")]
    public virtual ICollection<CurrentStock> CurrentStocks { get; } = new List<CurrentStock>();

    [InverseProperty("Project")]
    public virtual ICollection<CustomerDemandOrder> CustomerDemandOrders { get; } = new List<CustomerDemandOrder>();

    [InverseProperty("Project")]
    public virtual ICollection<DeliveryOrder> DeliveryOrders { get; } = new List<DeliveryOrder>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("Projects")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [InverseProperty("Project")]
    public virtual ICollection<IndentDistributor> IndentDistributors { get; } = new List<IndentDistributor>();

    [InverseProperty("ProjectNavigation")]
    public virtual ICollection<Limstock> Limstocks { get; } = new List<Limstock>();

    [InverseProperty("Project")]
    public virtual ICollection<MobileWalletTransaction> MobileWalletTransactions { get; } = new List<MobileWalletTransaction>();

    [InverseProperty("Project")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [InverseProperty("Project")]
    public virtual ICollection<PreImportIn> PreImportIns { get; } = new List<PreImportIn>();

    [InverseProperty("Project")]
    public virtual ICollection<ProcurementRequisition> ProcurementRequisitions { get; } = new List<ProcurementRequisition>();

    [InverseProperty("Project")]
    public virtual ICollection<ProjectCostPhase> ProjectCostPhases { get; } = new List<ProjectCostPhase>();

    [ForeignKey("ProjectGroupId")]
    [InverseProperty("Projects")]
    public virtual ProjectGroup? ProjectGroup { get; set; }

    [InverseProperty("Project")]
    public virtual ICollection<ProjectInventory> ProjectInventories { get; } = new List<ProjectInventory>();

    [InverseProperty("Project")]
    public virtual ICollection<ProjectTaskPredesessor> ProjectTaskPredesessors { get; } = new List<ProjectTaskPredesessor>();

    [InverseProperty("Project")]
    public virtual ICollection<ProjectTask> ProjectTasks { get; } = new List<ProjectTask>();

    [InverseProperty("Project")]
    public virtual ICollection<PurchaseReturn> PurchaseReturns { get; } = new List<PurchaseReturn>();

    [InverseProperty("ProjectNavigation")]
    public virtual ICollection<Rmaadjustment> Rmaadjustments { get; } = new List<Rmaadjustment>();

    [InverseProperty("Project")]
    public virtual ICollection<RmastockAdjustment> RmastockAdjustments { get; } = new List<RmastockAdjustment>();

    [InverseProperty("Project")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();

    [InverseProperty("Project")]
    public virtual ICollection<SalesReturn> SalesReturns { get; } = new List<SalesReturn>();

    [InverseProperty("Project")]
    public virtual ICollection<StockAdjustment> StockAdjustments { get; } = new List<StockAdjustment>();

    [InverseProperty("Project")]
    public virtual ICollection<StockInTransit> StockInTransits { get; } = new List<StockInTransit>();

    [InverseProperty("Project")]
    public virtual ICollection<StockTransferInvoice> StockTransferInvoices { get; } = new List<StockTransferInvoice>();

    [InverseProperty("Project")]
    public virtual ICollection<StockTransferReceive> StockTransferReceives { get; } = new List<StockTransferReceive>();

    [InverseProperty("Project")]
    public virtual ICollection<StockTransfer> StockTransfers { get; } = new List<StockTransfer>();

    [InverseProperty("Project")]
    public virtual ICollection<TaskDocaccess> TaskDocaccesses { get; } = new List<TaskDocaccess>();

    [InverseProperty("Project")]
    public virtual ICollection<TaskEmail> TaskEmails { get; } = new List<TaskEmail>();

    [InverseProperty("Project")]
    public virtual ICollection<TaskNotification> TaskNotifications { get; } = new List<TaskNotification>();

    [InverseProperty("Project")]
    public virtual ICollection<TaskViewingOption> TaskViewingOptions { get; } = new List<TaskViewingOption>();

    [InverseProperty("Project")]
    public virtual ICollection<TransferOrder> TransferOrders { get; } = new List<TransferOrder>();

    [InverseProperty("Project")]
    public virtual ICollection<TransferStock> TransferStocks { get; } = new List<TransferStock>();

    [InverseProperty("Project")]
    public virtual ICollection<VoucherDetail> VoucherDetails { get; } = new List<VoucherDetail>();

    [InverseProperty("Project")]
    public virtual ICollection<Voucher> Vouchers { get; } = new List<Voucher>();

    [InverseProperty("Project")]
    public virtual ICollection<WeeklyHoliday> WeeklyHolidays { get; } = new List<WeeklyHoliday>();

    [InverseProperty("Project")]
    public virtual ICollection<YearlyHoliday> YearlyHolidays { get; } = new List<YearlyHoliday>();
}
