using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferInvoiceNo")]
[Index("InvoiceNoId", "InvoiceNo", "Year", "CompanyId", "CountryId", "LocationId", Name = "NonClusteredIndex-20150531-140823")]
[Index("InvoiceNoId", "InvoiceNo", Name = "NonClusteredIndex-20150531-140838")]
public partial class StockTransferInvoiceNo
{
    [Key]
    public long InvoiceNoId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string InvoiceNo { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string Year { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long CountryId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("StockTransferInvoiceNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("StockTransferInvoiceNos")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("StockTransferInvoiceNos")]
    public virtual Location Location { get; set; } = null!;
}
