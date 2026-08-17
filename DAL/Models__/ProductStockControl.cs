using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_StockControl")]
[Index("ProductId", Name = "PSC")]
public partial class ProductStockControl
{
    [Key]
    public long ProductStockControlId { get; set; }

    public long ProductId { get; set; }

    public double ReorderPoint { get; set; }

    public double MinimumStockQuantity { get; set; }

    public double MinimumOrderQty { get; set; }

    public double? DaysRequiredforPurchase { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductStockControls")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductStockControls")]
    public virtual Product Product { get; set; } = null!;
}
