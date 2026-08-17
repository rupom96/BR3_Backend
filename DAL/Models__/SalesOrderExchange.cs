using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_Exchange")]
public partial class SalesOrderExchange
{
    [Key]
    public long SalesOrderExchangeId { get; set; }

    public Guid? SalesOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? ExchangeInvoiceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExchangeInvoiceDate { get; set; }

    public long? SalesReturnId { get; set; }

    public double? ExchangeAmount { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SalesOrderExchanges")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SalesOrderExchanges")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderExchanges")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [ForeignKey("SalesReturnId")]
    [InverseProperty("SalesOrderExchanges")]
    public virtual SalesReturn? SalesReturn { get; set; }
}
