using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DeliveryOrder")]
public partial class DeliveryOrder
{
    [Key]
    public long DeliveryOrderId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string DeliveryNo { get; set; } = null!;

    public long ProjectId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long DeliveryBy { get; set; }

    public long? EmployeeId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("DeliveryOrderApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("DeliveryOrderCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("DeliveryOrders")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DeliveryBy")]
    [InverseProperty("DeliveryOrderDeliveryByNavigations")]
    public virtual SecurityUser DeliveryByNavigation { get; set; } = null!;

    [InverseProperty("DeliveryOrder")]
    public virtual ICollection<DeliveryOrderDetailSerial> DeliveryOrderDetailSerials { get; } = new List<DeliveryOrderDetailSerial>();

    [InverseProperty("DeliveryOrder")]
    public virtual ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; } = new List<DeliveryOrderDetail>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("DeliveryOrders")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("DeliveryOrders")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("DeliveryOrders")]
    public virtual Project Project { get; set; } = null!;
}
