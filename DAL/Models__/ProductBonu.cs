using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Bonus")]
public partial class ProductBonu
{
    [Key]
    public long ProductBonusId { get; set; }

    public long? ProductId { get; set; }

    public long? BonusProductId { get; set; }

    public double? Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? BonusRemarks { get; set; }

    [ForeignKey("BonusProductId")]
    [InverseProperty("ProductBonuBonusProducts")]
    public virtual Product? BonusProduct { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductBonus")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductBonuProducts")]
    public virtual Product? Product { get; set; }
}
