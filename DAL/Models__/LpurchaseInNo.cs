using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LPurchaseInNo")]
public partial class LpurchaseInNo
{
    [Key]
    [Column("LPurchaseInNoId")]
    public long LpurchaseInNoId { get; set; }

    [Column("LPurchaseInNo")]
    [StringLength(50)]
    public string LpurchaseInNo1 { get; set; } = null!;

    [StringLength(4)]
    public string Year { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string Initial { get; set; } = null!;

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("LpurchaseInNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("LpurchaseInNos")]
    public virtual Location Location { get; set; } = null!;
}
