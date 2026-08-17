using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanOrder")]
public partial class ChallanOrder
{
    [Key]
    public long ChallanOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string ChallanNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long ChallanOrderBy { get; set; }

    public long? ChallanRequestedBy { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long LocationId { get; set; }

    public long ProjectId { get; set; }

    public Guid? VoucherId { get; set; }

    public long CompanyId { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double TotalAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? GatePassNo { get; set; }

    public long? DeliveryPerson { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DriverName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? CarrierNo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DeliveryNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? GatePassRemarks { get; set; }

    public long? EmployeeId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    public long? BuyerSurveyDetailId { get; set; }

    public long? ReceivedBy { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? ChallanAddress { get; set; }

    public long? PaymentModeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PromiseDate { get; set; }

    public long? SalesPersonId { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? DeliveryAddress { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ChallanOrderApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("ChallanOrders")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("BuyerId")]
    [InverseProperty("ChallanOrders")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("ChallanOrderCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("ChallanOrderBy")]
    [InverseProperty("ChallanOrderChallanOrderByNavigations")]
    public virtual SecurityUser ChallanOrderByNavigation { get; set; } = null!;

    [InverseProperty("ChallanOrder")]
    public virtual ICollection<ChallanOrderDetailSerial> ChallanOrderDetailSerials { get; } = new List<ChallanOrderDetailSerial>();

    [InverseProperty("ChallanOrder")]
    public virtual ICollection<ChallanOrderDetail> ChallanOrderDetails { get; } = new List<ChallanOrderDetail>();

    [ForeignKey("ChallanRequestedBy")]
    [InverseProperty("ChallanOrderChallanRequestedByNavigations")]
    public virtual Employee? ChallanRequestedByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ChallanOrders")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DeliveryPerson")]
    [InverseProperty("ChallanOrderDeliveryPersonNavigations")]
    public virtual Employee? DeliveryPersonNavigation { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("ChallanOrderEmployees")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("ChallanOrders")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PaymentModeId")]
    [InverseProperty("ChallanOrders")]
    public virtual PaymentMode? PaymentMode { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("ChallanOrders")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("ReceivedBy")]
    [InverseProperty("ChallanOrderReceivedByNavigations")]
    public virtual Employee? ReceivedByNavigation { get; set; }

    [InverseProperty("ChallanOrder")]
    public virtual ICollection<SalesCharge> SalesCharges { get; } = new List<SalesCharge>();

    [InverseProperty("ChallanOrder")]
    public virtual ICollection<SalesOrderDelivery> SalesOrderDeliveries { get; } = new List<SalesOrderDelivery>();

    [ForeignKey("SalesPersonId")]
    [InverseProperty("ChallanOrderSalesPeople")]
    public virtual Employee? SalesPerson { get; set; }

    [InverseProperty("Challan")]
    public virtual ICollection<VehicleMovement> VehicleMovements { get; } = new List<VehicleMovement>();

    [ForeignKey("VoucherId")]
    [InverseProperty("ChallanOrders")]
    public virtual Voucher? Voucher { get; set; }
}
