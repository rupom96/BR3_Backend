using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerDemandOrder")]
public partial class CustomerDemandOrder
{
    [Key]
    public long CustomerDemandOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string CustomerDemandOrderNo { get; set; } = null!;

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

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public double TotalAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string PaymentMode { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime PaymentPromiseDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ApprovalNote { get; set; }

    public double PreviousDues { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column("DateOFEntry", TypeName = "datetime")]
    public DateTime DateOfentry { get; set; }

    public long? ProjectId { get; set; }

    public long? OrderSlipNo { get; set; }

    public double? CurrencyRate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long? NextCustomerDemandOrderNo { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CustomerDemandOrderApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CustomerDemandOrders")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("CustomerDemandOrderCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CustomerDemandOrders")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CustomerDemandOrder")]
    public virtual ICollection<CustomerDemandOrderDetail> CustomerDemandOrderDetails { get; } = new List<CustomerDemandOrderDetail>();

    [InverseProperty("CustomerDemandOrder")]
    public virtual ICollection<CustomerDemandOrderHirePaymentSchedule> CustomerDemandOrderHirePaymentSchedules { get; } = new List<CustomerDemandOrderHirePaymentSchedule>();

    [InverseProperty("CustomerDemandOrder")]
    public virtual ICollection<CustomerDemandOrderHire> CustomerDemandOrderHires { get; } = new List<CustomerDemandOrderHire>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("CustomerDemandOrders")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CustomerDemandOrders")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("CustomerDemandOrders")]
    public virtual Project? Project { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("CustomerDemandOrderUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
