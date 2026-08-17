using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder")]
[Index("InvoiceNo", "SalesOrderId", "SalesOrderNo", "Date", "Approved", "BuyerId", "CompanyId", "LocationId", Name = "SO4")]
[Index("ProjectId", "CompanyId", "LocationId", "DeliveryFrom", "StockLocationId", "SalesOrderId", "SalesOrderNo", "EmployeeId", "Date", "Approved", "BuyerId", "InvoiceNo", "QuotationYn", "QuotationId", "PaymentModeId", "BiznessEventTypeId", Name = "SO5")]
[Index("CorpQuotationId", Name = "kjuu")]
public partial class SalesOrder
{
    [Key]
    public Guid SalesOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string SalesOrderNo { get; set; } = null!;

    public long UserId { get; set; }

    public long EmployeeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long BuyerId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public double TotalAmount { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [Column("QuotationYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? QuotationYn { get; set; }

    public long? QuotationId { get; set; }

    public long PaymentModeId { get; set; }

    public long PaymentTermsId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PaymentPromiseDate { get; set; }

    public long BiznessEventTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ApprovalNote { get; set; }

    public double? InvoiceDiscount { get; set; }

    public double? PreviousDues { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column("DateOFEntry", TypeName = "datetime")]
    public DateTime DateOfentry { get; set; }

    public Guid? VoucherId { get; set; }

    public long ProjectId { get; set; }

    [Column("CarriageoutwardYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? CarriageoutwardYn { get; set; }

    public double? Carriageoutward { get; set; }

    public double CurrencyRate { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? MessageToCustomer { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InstallationDate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? InvoiceDiscountType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OrderTrackingStartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OrderTrackingEndTime { get; set; }

    public long? InvoicedBy { get; set; }

    public long? BiznessEventForVoucher { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    public Guid? OriginalSalesOrderId { get; set; }

    public double OrderAmount { get; set; }

    public long? DeliveryFrom { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? PrimaryApproval { get; set; }

    public long? PrmApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PrmApprovalTime { get; set; }

    public long? CorpQuotationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string FullCollected { get; set; } = null!;

    public long? StockLocationId { get; set; }

    public double? Settled { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullySettled { get; set; }

    public double? TotalDiscountOfProducts { get; set; }

    [Column("TotalPPMDiscount")]
    public double? TotalPpmdiscount { get; set; }

    public double? TotalCharge { get; set; }

    public double? TotalTax { get; set; }

    public double? TotalBonusCost { get; set; }

    [Column("TotalPPMFreeProductCost")]
    public double? TotalPpmfreeProductCost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Exchanged { get; set; }

    public double? ExchangedAmount { get; set; }

    [Column("OverDueYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? OverDueYn { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? CarryingCostIncluded { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SampleOrder { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? CommissionType { get; set; }

    public double? CommisionAmount { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    public double? SecurityMoney { get; set; }

    [Column("VatPostingByAPI")]
    [StringLength(1)]
    [Unicode(false)]
    public string? VatPostingByApi { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? MonitoringStatus { get; set; }

    public double? ReceiveAmount { get; set; }

    public double? DeductibleAtSource { get; set; }

    public long? ReferenceId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("SalesOrderApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventForVoucher")]
    [InverseProperty("SalesOrders")]
    public virtual BiznessEvent? BiznessEventForVoucherNavigation { get; set; }

    [InverseProperty("SalesOrder")]
    public virtual ICollection<BookingSold> BookingSolds { get; } = new List<BookingSold>();

    [ForeignKey("BuyerId")]
    [InverseProperty("SalesOrders")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("SalesOrderCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [InverseProperty("SalesOrder")]
    public virtual ICollection<CollectionHire> CollectionHires { get; } = new List<CollectionHire>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<CollectionInvoice> CollectionInvoices { get; } = new List<CollectionInvoice>();

    [ForeignKey("CompanyId")]
    [InverseProperty("SalesOrders")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("LinkedSalesOrderNavigation")]
    public virtual ICollection<ConditionalCreditLimitRequisitionDetail> ConditionalCreditLimitRequisitionDetails { get; } = new List<ConditionalCreditLimitRequisitionDetail>();

    [ForeignKey("CorpQuotationId")]
    [InverseProperty("SalesOrders")]
    public virtual CorpQuotation? CorpQuotation { get; set; }

    [InverseProperty("SalesOrder")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitorings { get; } = new List<CreditCollectionMonitoring>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetails { get; } = new List<CrmBuyerSurveyDetail>();

    [ForeignKey("DeliveryFrom")]
    [InverseProperty("SalesOrderDeliveryFromNavigations")]
    public virtual Location? DeliveryFromNavigation { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("SalesOrders")]
    public virtual Employee Employee { get; set; } = null!;

    [InverseProperty("SalesOrder")]
    public virtual ICollection<IndentDetailSalesOrderDistributor> IndentDetailSalesOrderDistributors { get; } = new List<IndentDetailSalesOrderDistributor>();

    [ForeignKey("InvoicedBy")]
    [InverseProperty("SalesOrderInvoicedByNavigations")]
    public virtual SecurityUser? InvoicedByNavigation { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("SalesOrderLocations")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("SalesOrder")]
    public virtual ICollection<MobileSalesOrderReview> MobileSalesOrderReviews { get; } = new List<MobileSalesOrderReview>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<PinvoiceExportDetail> PinvoiceExportDetails { get; } = new List<PinvoiceExportDetail>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<Pinvoice> Pinvoices { get; } = new List<Pinvoice>();

    [InverseProperty("IncurredOnSalesOrderNoNavigation")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurredIncurredOnSalesOrderNoNavigations { get; } = new List<PpmBenefitIncurred>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurredSalesOrders { get; } = new List<PpmBenefitIncurred>();

    [InverseProperty("SettledSalesOrder")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurredSettledSalesOrders { get; } = new List<PpmBenefitIncurred>();

    [ForeignKey("PrmApprovedBy")]
    [InverseProperty("SalesOrderPrmApprovedByNavigations")]
    public virtual SecurityUser? PrmApprovedByNavigation { get; set; }

    [InverseProperty("SalesOrder")]
    public virtual ICollection<ProductReview> ProductReviews { get; } = new List<ProductReview>();

    [ForeignKey("ProjectId")]
    [InverseProperty("SalesOrders")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("SalesOrder")]
    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; } = new List<PurchaseOrder>();

    [ForeignKey("QuotationId")]
    [InverseProperty("SalesOrders")]
    public virtual Quotation? Quotation { get; set; }

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesCharge> SalesCharges { get; } = new List<SalesCharge>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesDeliveryPlan> SalesDeliveryPlans { get; } = new List<SalesDeliveryPlan>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesDetail> SalesDetails { get; } = new List<SalesDetail>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderDelivery> SalesOrderDeliveries { get; } = new List<SalesOrderDelivery>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; } = new List<SalesOrderDetail>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderDownTime> SalesOrderDownTimes { get; } = new List<SalesOrderDownTime>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderExchange> SalesOrderExchanges { get; } = new List<SalesOrderExchange>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderHirePaymentSchedule> SalesOrderHirePaymentSchedules { get; } = new List<SalesOrderHirePaymentSchedule>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderHire> SalesOrderHires { get; } = new List<SalesOrderHire>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderIsp> SalesOrderIsps { get; } = new List<SalesOrderIsp>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderOrderMonitoring> SalesOrderOrderMonitorings { get; } = new List<SalesOrderOrderMonitoring>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesOrderPo> SalesOrderPos { get; } = new List<SalesOrderPo>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<SalesReturnDetail> SalesReturnDetails { get; } = new List<SalesReturnDetail>();

    [InverseProperty("NewSalesOrder")]
    public virtual ICollection<SalesReturn> SalesReturns { get; } = new List<SalesReturn>();

    [InverseProperty("SalesOrder")]
    public virtual ICollection<Sla> Slas { get; } = new List<Sla>();

    [ForeignKey("StockLocationId")]
    [InverseProperty("SalesOrderStockLocations")]
    public virtual Location? StockLocation { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SalesOrderUsers")]
    public virtual SecurityUser User { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("SalesOrders")]
    public virtual Voucher? Voucher { get; set; }
}
