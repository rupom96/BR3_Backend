using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_Hire")]
public partial class SalesOrderHire
{
    [Key]
    public long SalesOrderHireId { get; set; }

    public Guid SalesOrderId { get; set; }

    public double HireDays { get; set; }

    public int? DownPaymentNo { get; set; }

    public double? DownPayment { get; set; }

    public double? InstallmentNo { get; set; }

    public double? ServiceChargeP { get; set; }

    public double? ServiceCharge { get; set; }

    public double? HireInterestP { get; set; }

    public double? HireInterest { get; set; }

    [Column(TypeName = "date")]
    public DateTime? InterestStartingDate { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? ProductId { get; set; }

    public double? TotalAmount { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("SalesOrderHires")]
    public virtual Product? Product { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderHires")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
