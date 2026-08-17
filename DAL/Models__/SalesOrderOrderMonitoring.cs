using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_OrderMonitoring")]
public partial class SalesOrderOrderMonitoring
{
    [Key]
    public Guid SalesOrderMonitoringId { get; set; }

    public Guid SalesOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OrderClosedDate { get; set; }

    public long OrderClosedBy { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderOrderMonitorings")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
