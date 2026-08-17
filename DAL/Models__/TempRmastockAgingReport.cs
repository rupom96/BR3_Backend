using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_RMAStockAgingReport")]
public partial class TempRmastockAgingReport
{
    [Key]
    public Guid TmpRowId { get; set; }

    public long ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    public long UserId { get; set; }

    public long CompanyId { get; set; }
}
