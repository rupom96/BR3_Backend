using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrderDetail_Bonus")]
public partial class SalesOrderDetailBonu
{
    [Key]
    public long SalesOrderDetailBonusId { get; set; }

    public Guid SalesOrderDetailId { get; set; }

    public long BonusProductId { get; set; }

    public double Quantity { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? BonusRemarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? BonusSattled { get; set; }

    [ForeignKey("BonusProductId")]
    [InverseProperty("SalesOrderDetailBonus")]
    public virtual Product BonusProduct { get; set; } = null!;

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("SalesOrderDetailBonus")]
    public virtual SalesOrderDetail SalesOrderDetail { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("SalesOrderDetailBonus")]
    public virtual UnitType UnitType { get; set; } = null!;
}
