using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_BackDatedCombinedStockDetails")]
public partial class TempBackDatedCombinedStockDetail
{
    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [StringLength(500)]
    public string? ProductDescription { get; set; }

    [Column("GStock", TypeName = "decimal(18, 2)")]
    public decimal? Gstock { get; set; }

    [Column("GCost", TypeName = "decimal(18, 2)")]
    public decimal? Gcost { get; set; }

    [Column("GValue", TypeName = "decimal(18, 2)")]
    public decimal? Gvalue { get; set; }

    [Column("LStock", TypeName = "decimal(18, 2)")]
    public decimal? Lstock { get; set; }

    [Column("LCost", TypeName = "decimal(18, 2)")]
    public decimal? Lcost { get; set; }

    [Column("LValue", TypeName = "decimal(18, 2)")]
    public decimal? Lvalue { get; set; }

    [Column("RStock", TypeName = "decimal(18, 2)")]
    public decimal? Rstock { get; set; }

    [Column("RCost", TypeName = "decimal(18, 2)")]
    public decimal? Rcost { get; set; }

    [Column("RValue", TypeName = "decimal(18, 2)")]
    public decimal? Rvalue { get; set; }

    [Column("BStock", TypeName = "decimal(18, 2)")]
    public decimal? Bstock { get; set; }

    [Column("BCost", TypeName = "decimal(18, 2)")]
    public decimal? Bcost { get; set; }

    [Column("BValue", TypeName = "decimal(18, 2)")]
    public decimal? Bvalue { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalCost { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalValue { get; set; }

    [StringLength(200)]
    public string? CompanyName { get; set; }

    [StringLength(200)]
    public string? ComAddress { get; set; }

    [StringLength(200)]
    public string? ComEmail { get; set; }

    [Key]
    public long RowId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ProductGroupName { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? BrandName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CategoryName { get; set; }
}
