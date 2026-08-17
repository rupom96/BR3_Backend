using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Collection_Invoice")]
[Index("CollectionId", "SalesOrderId", Name = "Ind")]
[Index("CollectionInvoiceId", "SalesOrderId", "FullCollected", Name = "Ind1")]
public partial class CollectionInvoice
{
    [Key]
    public Guid CollectionInvoiceId { get; set; }

    public Guid CollectionId { get; set; }

    public Guid? SalesOrderId { get; set; }

    [StringLength(32)]
    public string? InvoiceNoM { get; set; }

    public double InvoiceTotal { get; set; }

    public double PreviousDue { get; set; }

    public double CollectedAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullCollected { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CollectionId")]
    [InverseProperty("CollectionInvoices")]
    public virtual Collection Collection { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("CollectionInvoices")]
    public virtual SalesOrder? SalesOrder { get; set; }
}
