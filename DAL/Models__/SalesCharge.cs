using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Sales_Charges")]
public partial class SalesCharge
{
    [Key]
    public long SalesOrderChargeId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long ChargeId { get; set; }

    public long? ChallanOrderId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    public double Amount { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? CarryingResponsibility { get; set; }

    [ForeignKey("ChallanOrderId")]
    [InverseProperty("SalesCharges")]
    public virtual ChallanOrder? ChallanOrder { get; set; }

    [ForeignKey("ChargeId")]
    [InverseProperty("SalesCharges")]
    public virtual ChargeType Charge { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SalesCharges")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesCharges")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
