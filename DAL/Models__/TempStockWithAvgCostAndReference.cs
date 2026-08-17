using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_StockWithAvgCostAndReference")]
public partial class TempStockWithAvgCostAndReference
{
    [Key]
    public long SerialNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? LocationName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string GroupName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string BrandName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string CategoryName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string ModelNo { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string ProductDescription { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? ProductSerialNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReferenceDate { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal RetainingDays { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal InitialCost { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal PresentCost { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal CurrentStockQty { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? SecQuantity { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? PackQuantity { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SecUnitName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PackUnitName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PriUnitName { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? ConversionQty { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConversionUnitName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PurchaseDate { get; set; }

    [Column("DPPrice")]
    public double? Dpprice { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? LocationCode { get; set; }
}
