using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_SparePart")]
public partial class ProductSparePart
{
    [Key]
    public long ProductSparePartId { get; set; }

    public long ProductId { get; set; }

    public long SpareProductId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public double? CapacityRatio { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductSparePartProducts")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SpareProductId")]
    [InverseProperty("ProductSparePartSpareProducts")]
    public virtual Product SpareProduct { get; set; } = null!;
}
