using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempCorpVatTaxLedger")]
public partial class TempCorpVatTaxLedger
{
    public long? BuyerId { get; set; }

    public string? BuyerName { get; set; }

    public double? OpeningBalance { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OpeningDate { get; set; }

    public long? CorpQuotationId { get; set; }

    [StringLength(50)]
    public string? QuotationNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public long? TaxId { get; set; }

    public double? Debit { get; set; }

    public double? Credit { get; set; }

    public double? Balance { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    public long? UserId { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(50)]
    public string? ReportName { get; set; }

    [Key]
    public long RowId { get; set; }
}
