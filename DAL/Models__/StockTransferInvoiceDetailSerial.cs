using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferInvoiceDetailSerial")]
[Index("StockTransferInvoiceDetailId", "SerialNo", Name = "Ind")]
[Index("StockTransferInvoiceId", Name = "NonClusteredIndex-20150312-132647")]
[Index("StockTransferInvoiceId", "StockTransferInvoiceDetailId", "SerialNo", Name = "NonClusteredIndex-20150524-125504")]
[Index("SerialNo", Name = "NonClusteredIndex-20150524-125520")]
public partial class StockTransferInvoiceDetailSerial
{
    [Key]
    public Guid StockTransferInvoiceDetailSerialId { get; set; }

    public Guid StockTransferInvoiceId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public Guid? StockTransferInvoiceDetailId { get; set; }

    [ForeignKey("StockTransferInvoiceId")]
    [InverseProperty("StockTransferInvoiceDetailSerials")]
    public virtual StockTransferInvoice StockTransferInvoice { get; set; } = null!;

    [ForeignKey("StockTransferInvoiceDetailId")]
    [InverseProperty("StockTransferInvoiceDetailSerials")]
    public virtual StockTransferInvoiceDetail? StockTransferInvoiceDetail { get; set; }
}
