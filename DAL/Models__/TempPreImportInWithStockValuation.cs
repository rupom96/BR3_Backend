using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_PreImportInWithStockValuation")]
public partial class TempPreImportInWithStockValuation
{
    [Key]
    public long RowId { get; set; }

    public long? EntryBy { get; set; }

    public long? CompanyId { get; set; }

    public long? LocationId { get; set; }

    public long? ProductId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UnitType { get; set; }

    public long? UnitTypeId { get; set; }

    public long? PriceTypeId { get; set; }

    public double? Quantity { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? Price { get; set; }
}
