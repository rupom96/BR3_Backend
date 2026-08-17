using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempLCWiseProfitability")]
public partial class TempLcwiseProfitability
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    public long? ProductId { get; set; }

    [StringLength(100)]
    public string? SerialAvailable { get; set; }

    [StringLength(100)]
    public string? SerialNo { get; set; }

    public int? Quantity { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? SalesPrice { get; set; }

    [StringLength(100)]
    public string? LcOrPurchaseNo { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? PurchasePrice { get; set; }

    [Column("OHRate")]
    public double? Ohrate { get; set; }

    [Column("PurchasePriceWithOH", TypeName = "numeric(18, 2)")]
    public decimal? PurchasePriceWithOh { get; set; }

    public double? InterestRate { get; set; }

    [Column("PDate", TypeName = "datetime")]
    public DateTime? Pdate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [StringLength(150)]
    public string? ProductName { get; set; }

    public long? GroupId { get; set; }

    [StringLength(150)]
    public string? GroupName { get; set; }

    public long? BrandId { get; set; }

    [StringLength(150)]
    public string? BrandName { get; set; }

    public long? CategoryId { get; set; }

    [StringLength(150)]
    public string? CategoryName { get; set; }

    [StringLength(150)]
    public string? LocationName { get; set; }

    [StringLength(150)]
    public string? CompanyName { get; set; }

    public long? LocationId { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? CreditNoteUnitPrice { get; set; }

    public long? CreditNoteQuantity { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? ReturnUnitPrice { get; set; }

    public long? ReturnQuantity { get; set; }

    public Guid? SalesOrderId { get; set; }
}
