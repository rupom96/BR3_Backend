using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_Delivery")]
public partial class SalesOrderDelivery
{
    [Key]
    public Guid SalesOrderDeliveryId { get; set; }

    public Guid SalesOrderId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string DeliveryPending { get; set; } = null!;

    public long? CarrierId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? CarrierNo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DriverName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DeliveryNo { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? ProposedDeliveryDate { get; set; }

    public long? DeliveryFromLocationId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? DeliveryAddress { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string DeliveryChallanNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DeliveryChallanDate { get; set; }

    public long? DeliveryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? ChallanOrderId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DriverCellNo { get; set; }

    [Column("EmployeeID")]
    public long? EmployeeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DeliveryRemarks { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? DeliveryPlace { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeliveryTime { get; set; }

    [ForeignKey("CarrierId")]
    [InverseProperty("SalesOrderDeliveries")]
    public virtual AllCompany? Carrier { get; set; }

    [ForeignKey("ChallanOrderId")]
    [InverseProperty("SalesOrderDeliveries")]
    public virtual ChallanOrder? ChallanOrder { get; set; }

    [ForeignKey("DeliveryBy")]
    [InverseProperty("SalesOrderDeliveries")]
    public virtual SecurityUser? DeliveryByNavigation { get; set; }

    [ForeignKey("DeliveryFromLocationId")]
    [InverseProperty("SalesOrderDeliveries")]
    public virtual Location? DeliveryFromLocation { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("SalesOrderDeliveries")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderDeliveries")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
