using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempLIMStockLedgerDetail")]
public partial class TempLimstockLedgerDetail
{
    [Key]
    [Column("TempLIMStockLedgerDetailId")]
    public long TempLimstockLedgerDetailId { get; set; }

    public long? ProductId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Type { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Particulars { get; set; }

    public double? Qty { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? InOrOut { get; set; }

    public long? LocationId { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }
}
