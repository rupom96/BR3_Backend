using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TmpPendingDeliveryReport")]
public partial class TmpPendingDeliveryReport
{
    [Key]
    public long RowId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ProductName { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? PurchaseOrderNo { get; set; }

    public double? Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TentativeDeliveryDate { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }
}
