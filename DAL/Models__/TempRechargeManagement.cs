using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempRechargeManagement")]
public partial class TempRechargeManagement
{
    public long? CompanyId { get; set; }

    [Column("CustomerID")]
    public long? CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public long? ProductId { get; set; }

    public double? UnitTypeId { get; set; }

    public double? Quantity { get; set; }

    public double? UnitConversionRatio { get; set; }

    public long? UserId { get; set; }

    [StringLength(20)]
    public string? UserName { get; set; }

    [StringLength(20)]
    public string? CustomerName { get; set; }

    [StringLength(20)]
    public string? PorductName { get; set; }

    public double? Balance { get; set; }

    public double? CapacityRatio { get; set; }

    [Key]
    [Column("RowID")]
    public long RowId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Recharge { get; set; }

    public double? RechargeAmount { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? SecondaryUnitCode { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Serial { get; set; }
}
