using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Additional")]
public partial class ProductAdditional
{
    [Key]
    public long ProductAdditionalId { get; set; }

    public long ProductId { get; set; }

    public long? SubGroupId { get; set; }

    public long? ColorId { get; set; }

    public long? CapacityId { get; set; }

    public long? CountryofOrigionId { get; set; }

    public long? MakersId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? StyleNo { get; set; }

    public long? SizeId { get; set; }

    [Column("HSCode")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Hscode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PartNo { get; set; }

    public long? PreferredSupplierId { get; set; }

    public double? PreferredCost { get; set; }

    public double CurrencyRate { get; set; }

    public long? PreferredWarehouseId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? EffectivityDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpirationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HorsePower { get; set; }

    [Column("RPM")]
    public double? Rpm { get; set; }

    public double? NoOfStandee { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? WheelBase { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TyresInfo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? LadenTrainWeight { get; set; }

    [Unicode(false)]
    public string? SpecificationValue { get; set; }

    [ForeignKey("CapacityId")]
    [InverseProperty("ProductAdditionals")]
    public virtual Capacity? Capacity { get; set; }

    [ForeignKey("ColorId")]
    [InverseProperty("ProductAdditionals")]
    public virtual Color? Color { get; set; }

    [ForeignKey("CountryofOrigionId")]
    [InverseProperty("ProductAdditionals")]
    public virtual Country? CountryofOrigion { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductAdditionals")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("MakersId")]
    [InverseProperty("ProductAdditionalMakers")]
    public virtual Supplier? Makers { get; set; }

    [ForeignKey("PreferredSupplierId")]
    [InverseProperty("ProductAdditionalPreferredSuppliers")]
    public virtual Supplier? PreferredSupplier { get; set; }

    [ForeignKey("PreferredWarehouseId")]
    [InverseProperty("ProductAdditionals")]
    public virtual Location? PreferredWarehouse { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductAdditionals")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SizeId")]
    [InverseProperty("ProductAdditionals")]
    public virtual Size? Size { get; set; }

    [ForeignKey("SubGroupId")]
    [InverseProperty("ProductAdditionals")]
    public virtual SubGroup? SubGroup { get; set; }
}
