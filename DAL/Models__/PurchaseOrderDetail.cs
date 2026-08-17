using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseOrderDetail")]
public partial class PurchaseOrderDetail
{
    [Key]
    public long PurchaseOrderDetailId { get; set; }

    public long PurchaseOrderId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    public double CurrencyRate { get; set; }

    public long? RequisitionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? ShippingMarks { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ForeignCurrencyCode { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TentativeDeliveryDate { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("PurchaseOrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("PurchaseOrderId")]
    [InverseProperty("PurchaseOrderDetails")]
    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;

    [InverseProperty("PurchaseOrderDetail")]
    public virtual ICollection<PurchaseOrderDetailTax> PurchaseOrderDetailTaxes { get; } = new List<PurchaseOrderDetailTax>();

    [ForeignKey("RequisitionId")]
    [InverseProperty("PurchaseOrderDetails")]
    public virtual ProcurementRequisition? Requisition { get; set; }

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PurchaseOrderDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
