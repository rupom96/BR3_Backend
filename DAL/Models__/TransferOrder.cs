using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TransferOrder")]
public partial class TransferOrder
{
    [Key]
    public long TransferOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string TransferOrderNo { get; set; } = null!;

    public long TransferBy { get; set; }

    public long? EmployeeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public double? TotalAmount { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    public long TransferFrom { get; set; }

    public long TransferTo { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? ProjectId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("TransferOrderApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("TransferOrderCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TransferOrders")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("TransferOrders")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("TransferOrderLocations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("TransferOrders")]
    public virtual Project? Project { get; set; }

    [ForeignKey("TransferBy")]
    [InverseProperty("TransferOrderTransferByNavigations")]
    public virtual SecurityUser TransferByNavigation { get; set; } = null!;

    [ForeignKey("TransferFrom")]
    [InverseProperty("TransferOrderTransferFromNavigations")]
    public virtual Location TransferFromNavigation { get; set; } = null!;

    [InverseProperty("TrasferOrder")]
    public virtual ICollection<TransferOrderDetailSerial> TransferOrderDetailSerials { get; } = new List<TransferOrderDetailSerial>();

    [InverseProperty("TransferOrder")]
    public virtual ICollection<TransferOrderDetail> TransferOrderDetails { get; } = new List<TransferOrderDetail>();

    [ForeignKey("TransferTo")]
    [InverseProperty("TransferOrderTransferToNavigations")]
    public virtual Location TransferToNavigation { get; set; } = null!;
}
