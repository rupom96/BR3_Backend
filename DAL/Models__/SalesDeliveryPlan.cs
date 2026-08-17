using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesDeliveryPlan")]
public partial class SalesDeliveryPlan
{
    [Key]
    public long SalesDeliveryPlanId { get; set; }

    public Guid SalesOrderDetailDeliveryId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? ProposedDeliveryDate { get; set; }

    public long? DeliveryFromLocationId { get; set; }

    public long? ChallanOrderId { get; set; }

    [Column("EmployeeID")]
    public long? EmployeeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeliveryDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DeliveryRemarks { get; set; }

    [InverseProperty("SalesDeliveryPlan")]
    public virtual ICollection<ChallanOrderDetail> ChallanOrderDetails { get; } = new List<ChallanOrderDetail>();

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesDeliveryPlans")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
