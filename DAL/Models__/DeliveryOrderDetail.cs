using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DeliveryOrderDetail")]
public partial class DeliveryOrderDetail
{
    [Key]
    public long DeliveryOrderDetailId { get; set; }

    public long DeliveryOrderId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double Quantity { get; set; }

    public double Price { get; set; }

    public double Cost { get; set; }

    public long? RequisitionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    [ForeignKey("DeliveryOrderId")]
    [InverseProperty("DeliveryOrderDetails")]
    public virtual DeliveryOrder DeliveryOrder { get; set; } = null!;

    [InverseProperty("DeliveryOrderDetail")]
    public virtual ICollection<DeliveryOrderDetailSerial> DeliveryOrderDetailSerials { get; } = new List<DeliveryOrderDetailSerial>();

    [ForeignKey("ProductId")]
    [InverseProperty("DeliveryOrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("RequisitionId")]
    [InverseProperty("DeliveryOrderDetails")]
    public virtual ProcurementRequisition? Requisition { get; set; }

    [ForeignKey("UnitTypeId")]
    [InverseProperty("DeliveryOrderDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
