using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("IndentDetail_Distributor")]
[Index("IndentDetailDistributorId", "IndentDistributorId", "ProductId", "Price", "Quantity", "UnitTypeId", Name = "NonClusteredIndex-20160107-111142")]
[Index("ProductId", Name = "NonClusteredIndex-20160107-111200")]
public partial class IndentDetailDistributor
{
    [Key]
    public long IndentDetailDistributorId { get; set; }

    public long? IndentDistributorId { get; set; }

    public long? ProductId { get; set; }

    public double? Price { get; set; }

    public double? Quantity { get; set; }

    public long? UnitTypeId { get; set; }

    public double? Discount { get; set; }

    [Column("Parent_ProductId")]
    public long? ParentProductId { get; set; }

    [Column("Parent_UnitTypeId")]
    public long? ParentUnitTypeId { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    [ForeignKey("IndentDistributorId")]
    [InverseProperty("IndentDetailDistributors")]
    public virtual IndentDistributor? IndentDistributor { get; set; }

    [ForeignKey("ParentProductId")]
    [InverseProperty("IndentDetailDistributorParentProducts")]
    public virtual Product? ParentProduct { get; set; }

    [ForeignKey("ParentUnitTypeId")]
    [InverseProperty("IndentDetailDistributors")]
    public virtual UnitType? ParentUnitType { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("IndentDetailDistributorProducts")]
    public virtual Product? Product { get; set; }
}
