using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("IndentDetailLPurchaseIn_Distributor")]
public partial class IndentDetailLpurchaseInDistributor
{
    [Key]
    [Column("IndentDetailLPurchaseInDistributorId")]
    public long IndentDetailLpurchaseInDistributorId { get; set; }

    public long? IndentId { get; set; }

    [Column("LPurchaseInId")]
    public Guid? LpurchaseInId { get; set; }

    public long? ProductId { get; set; }

    public long? UnitTypeId { get; set; }

    [ForeignKey("IndentId")]
    [InverseProperty("IndentDetailLpurchaseInDistributors")]
    public virtual IndentDistributor? Indent { get; set; }

    [ForeignKey("LpurchaseInId")]
    [InverseProperty("IndentDetailLpurchaseInDistributors")]
    public virtual LpurchaseIn? LpurchaseIn { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("IndentDetailLpurchaseInDistributors")]
    public virtual Product? Product { get; set; }
}
