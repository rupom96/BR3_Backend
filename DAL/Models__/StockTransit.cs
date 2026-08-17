using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransit")]
public partial class StockTransit
{
    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string StrTransitNo { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string? StrTransferNo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? StrGodownSend { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? StrGodownReceive { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? StrComplete { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string StrStatus { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? CompanyId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? CountryId { get; set; }
}
