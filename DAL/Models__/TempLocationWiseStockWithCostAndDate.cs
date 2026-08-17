using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempLocationWiseStockWithCostAndDate")]
public partial class TempLocationWiseStockWithCostAndDate
{
    [Key]
    public long TmpId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string TmpOption { get; set; } = null!;

    public long TmpProductId { get; set; }

    public long? TmpOrder1 { get; set; }

    public long? TmpOrder2 { get; set; }

    public long? TmpOrder3 { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? TmpStatus { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? TmpValue { get; set; }

    public long? TmpCompanyId { get; set; }

    public long? TmpUser { get; set; }

    [Column(TypeName = "date")]
    public DateTime? TmpProcessDate { get; set; }
}
