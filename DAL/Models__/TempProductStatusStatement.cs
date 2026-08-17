using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_ProductStatusStatement")]
public partial class TempProductStatusStatement
{
    [Key]
    public int SlNo { get; set; }

    [Column("LCNo")]
    [StringLength(25)]
    [Unicode(false)]
    public string Lcno { get; set; } = null!;

    public long ProductId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal SoldQty { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal ImportQty { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal StockQty { get; set; }

    public long UserId { get; set; }

    [StringLength(200)]
    public string ReportName { get; set; } = null!;
}
