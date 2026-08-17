using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LPurchaseInDetail_AdditionalCost")]
public partial class LpurchaseInDetailAdditionalCost
{
    [Key]
    [Column("LPurchaseInDetailAdditionalCostId")]
    public long LpurchaseInDetailAdditionalCostId { get; set; }

    [Column("LPurchaseInDetailId")]
    public Guid LpurchaseInDetailId { get; set; }

    public double AdditionalCostAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long PurchaseAdditionalCostId { get; set; }

    [ForeignKey("PurchaseAdditionalCostId")]
    [InverseProperty("LpurchaseInDetailAdditionalCosts")]
    public virtual PurchaseAdditionalCost PurchaseAdditionalCost { get; set; } = null!;
}
