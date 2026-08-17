using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PreImportInDetail")]
[Index("PreImportInId", Name = "NonClusteredIndex-20150322-173506")]
[Index("PreImportInDetailId", "PreImportInId", "ProductId", "Quantity", Name = "NonClusteredIndex-20150531-135259")]
[Index("ProductId", Name = "PID")]
public partial class PreImportInDetail
{
    [Key]
    public long PreImportInDetailId { get; set; }

    public long PreImportInId { get; set; }

    public long ProductId { get; set; }

    public double Cost { get; set; }

    public double Quantity { get; set; }

    public long? SpecificSupplierId { get; set; }

    public long UnitTypeId { get; set; }

    public long StockLocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double CurrencyRate { get; set; }

    public double? NonCostableQuantity { get; set; }

    [ForeignKey("PreImportInId")]
    [InverseProperty("PreImportInDetails")]
    public virtual PreImportIn PreImportIn { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("PreImportInDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SpecificSupplierId")]
    [InverseProperty("PreImportInDetails")]
    public virtual Supplier? SpecificSupplier { get; set; }

    [ForeignKey("StockLocationId")]
    [InverseProperty("PreImportInDetails")]
    public virtual Location StockLocation { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PreImportInDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
