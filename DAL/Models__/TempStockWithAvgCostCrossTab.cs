using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_StockWithAvgCostCrossTab")]
public partial class TempStockWithAvgCostCrossTab
{
    [Key]
    public long RowId { get; set; }

    public long ProductId { get; set; }

    public int HeaderIndex { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string HeaderValue { get; set; } = null!;

    [Column(TypeName = "numeric(18, 2)")]
    public decimal QtyOrCost { get; set; }

    public long CompanyId { get; set; }

    public long UserId { get; set; }
}
