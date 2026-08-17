using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Dimension")]
public partial class ProductDimension
{
    [Key]
    public long ProductDimensionId { get; set; }

    public long ProductId { get; set; }

    public double? Height { get; set; }

    public long? HeightUnitTypeId { get; set; }

    public double? Width { get; set; }

    public long? WidthUnitTypeId { get; set; }

    public double? Thickness { get; set; }

    public long? ThicknessUnitTypeId { get; set; }

    public double? Weight { get; set; }

    public long? WeightUnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductDimensions")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("HeightUnitTypeId")]
    [InverseProperty("ProductDimensionHeightUnitTypes")]
    public virtual UnitType? HeightUnitType { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductDimensions")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ThicknessUnitTypeId")]
    [InverseProperty("ProductDimensionThicknessUnitTypes")]
    public virtual UnitType? ThicknessUnitType { get; set; }

    [ForeignKey("WidthUnitTypeId")]
    [InverseProperty("ProductDimensionWidthUnitTypes")]
    public virtual UnitType? WidthUnitType { get; set; }
}
