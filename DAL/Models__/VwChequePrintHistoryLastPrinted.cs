using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Keyless]
public partial class VwChequePrintHistoryLastPrinted
{
    public long ChequePrintHistoryId { get; set; }

    public long ConnectionTableId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string ChequeType { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string? PayTo { get; set; }

    public double? Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long? EntryBy { get; set; }
}
