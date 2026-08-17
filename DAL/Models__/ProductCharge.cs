using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Charge")]
public partial class ProductCharge
{
    [Key]
    public long ProductChargeId { get; set; }

    public long ProductId { get; set; }

    public long ChargeId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    public double? Amount { get; set; }

    public double? Percentage { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? UnitTypeId { get; set; }

    [ForeignKey("ChargeId")]
    [InverseProperty("ProductCharges")]
    public virtual ChargeType Charge { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductCharges")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductCharges")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ProductCharges")]
    public virtual UnitType? UnitType { get; set; }
}
