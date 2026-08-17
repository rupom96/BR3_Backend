using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferInvoiceDetail")]
[Index("StockTransferInvoiceId", "StockTransferInvoiceDetailId", "ProductId", "UnitTypeId", Name = "NonClusteredIndex-20150312-132636")]
[Index("StockTransferInvoiceId", "ProductId", Name = "NonClusteredIndex-20150524-125534")]
public partial class StockTransferInvoiceDetail
{
    [Key]
    public Guid StockTransferInvoiceDetailId { get; set; }

    public Guid StockTransferInvoiceId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("StockTransferInvoiceDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("StockTransferInvoiceDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("StockTransferInvoiceDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("StockTransferInvoiceId")]
    [InverseProperty("StockTransferInvoiceDetails")]
    public virtual StockTransferInvoice StockTransferInvoice { get; set; } = null!;

    [InverseProperty("StockTransferInvoiceDetail")]
    public virtual ICollection<StockTransferInvoiceDetailSerial> StockTransferInvoiceDetailSerials { get; } = new List<StockTransferInvoiceDetailSerial>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("StockTransferInvoiceDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
