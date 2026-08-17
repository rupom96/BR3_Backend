using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_RMAStockWithAvgCostAndReference")]
public partial class TempRmastockWithAvgCostAndReference
{
    [Key]
    [Column("temp_RMAStockWACARId")]
    public long TempRmastockWacarid { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? LocationName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? GroupName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? BrandName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? CategoryName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string ProductName { get; set; } = null!;

    public double Quantity { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }
}
