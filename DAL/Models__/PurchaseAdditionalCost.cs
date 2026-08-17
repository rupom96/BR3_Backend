using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseAdditionalCost")]
public partial class PurchaseAdditionalCost
{
    [Key]
    public long PurchaseAdditionalCostId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [InverseProperty("PurchaseAdditionalCost")]
    public virtual ICollection<LpurchaseInDetailAdditionalCost> LpurchaseInDetailAdditionalCosts { get; } = new List<LpurchaseInDetailAdditionalCost>();
}
