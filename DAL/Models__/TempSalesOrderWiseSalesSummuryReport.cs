using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_SalesOrderWiseSalesSummuryReport")]
public partial class TempSalesOrderWiseSalesSummuryReport
{
    [Key]
    public long Id { get; set; }

    [StringLength(150)]
    public string? SalesOrderNo { get; set; }

    public string? Address { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SalesDate { get; set; }

    [StringLength(50)]
    public string? CustomerCode { get; set; }

    [StringLength(500)]
    public string? CustomerName { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Discount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Amount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? InvoiceDiscount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Payable { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CashAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CreditAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DueDate { get; set; }

    [StringLength(50)]
    public string? PaymentMode { get; set; }

    [StringLength(500)]
    public string? GroupName { get; set; }

    [StringLength(50)]
    public string? LogInUser { get; set; }

    public string? CompanyName { get; set; }

    [StringLength(50)]
    public string? CompanyCode { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }
}
