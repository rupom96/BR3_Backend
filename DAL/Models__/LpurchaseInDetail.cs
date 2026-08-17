using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LPurchaseInDetail")]
[Index("LpurchaseId", Name = "NonClusteredIndex-20150501-190926")]
[Index("LpurchaseInDetailId", "LpurchaseId", "ProductId", "Cost", Name = "NonClusteredIndex-20150531-134906")]
[Index("ProductId", Name = "NonClusteredIndex-20150616-213117")]
public partial class LpurchaseInDetail
{
    [Key]
    [Column("LPurchaseInDetailId")]
    public Guid LpurchaseInDetailId { get; set; }

    [Column("LPurchaseId")]
    public Guid LpurchaseId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public double Cost { get; set; }

    public double NetCost { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? DiscountAmount { get; set; }

    public double? DiscountPercentage { get; set; }

    public long? LocationId { get; set; }

    [Column("GRId")]
    public long? Grid { get; set; }

    [ForeignKey("Grid")]
    [InverseProperty("LpurchaseInDetails")]
    public virtual Grn? Gr { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("LpurchaseInDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("LpurchaseId")]
    [InverseProperty("LpurchaseInDetails")]
    public virtual LpurchaseIn Lpurchase { get; set; } = null!;

    [InverseProperty("LpurchaseInDetail")]
    public virtual ICollection<LpurchaseInDetailSerial> LpurchaseInDetailSerials { get; } = new List<LpurchaseInDetailSerial>();

    [InverseProperty("LpurchaseInDetail")]
    public virtual ICollection<LpurchaseInDetailTax> LpurchaseInDetailTaxes { get; } = new List<LpurchaseInDetailTax>();

    [ForeignKey("ProductId")]
    [InverseProperty("LpurchaseInDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("LpurchaseInDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
