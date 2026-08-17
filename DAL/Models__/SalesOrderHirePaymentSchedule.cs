using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_HirePaymentSchedule")]
public partial class SalesOrderHirePaymentSchedule
{
    [Key]
    public long SalesOrderHirePaymentScheduleId { get; set; }

    public Guid SalesOrderId { get; set; }

    [Column("Down_Installment")]
    [StringLength(1)]
    [Unicode(false)]
    public string DownInstallment { get; set; } = null!;

    [Column("Down_Installment_No")]
    public int DownInstallmentNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime Date { get; set; }

    public double Amount { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? ProductId { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("SalesOrderHirePaymentSchedules")]
    public virtual Product? Product { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderHirePaymentSchedules")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
