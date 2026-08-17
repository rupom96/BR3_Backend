using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tmpCurrentStockPosition")]
public partial class TmpCurrentStockPosition
{
    [Key]
    public long RowId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal CurrentStockQty { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal ChallanStockQty { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal BookingStockQty { get; set; }

    public long LocationId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }
}
