using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_Charges")]
public partial class SalesOrderCharge
{
    [Key]
    public long SalesOrderChargeId { get; set; }

    public Guid SalesOrderDetailId { get; set; }

    public long ChargeId { get; set; }

    public double ChargeAmount { get; set; }

    public long? ChallanOrderDetailId { get; set; }

    public Guid? SalesInvoiceDetailId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("ChallanOrderDetailId")]
    [InverseProperty("SalesOrderCharges")]
    public virtual ChallanOrderDetail? ChallanOrderDetail { get; set; }

    [ForeignKey("ChargeId")]
    [InverseProperty("SalesOrderCharges")]
    public virtual ChargeType Charge { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SalesOrderCharges")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SalesInvoiceDetailId")]
    [InverseProperty("SalesOrderCharges")]
    public virtual SalesInvoiceDetail? SalesInvoiceDetail { get; set; }

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("SalesOrderCharges")]
    public virtual SalesOrderDetail SalesOrderDetail { get; set; } = null!;
}
