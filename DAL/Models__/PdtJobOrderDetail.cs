using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PDT_JobOrderDetail")]
public partial class PdtJobOrderDetail
{
    [Key]
    public Guid JobOrderDetailId { get; set; }

    public Guid JobOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? SalesOrderNo { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double JobOrderQuantity { get; set; }

    [InverseProperty("JobOrderDetail")]
    public virtual ICollection<DeliveryFromProductionFloorDetail> DeliveryFromProductionFloorDetails { get; } = new List<DeliveryFromProductionFloorDetail>();

    [ForeignKey("ProductId")]
    [InverseProperty("PdtJobOrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PdtJobOrderDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
