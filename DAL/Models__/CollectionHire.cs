using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Collection_Hire")]
public partial class CollectionHire
{
    [Key]
    public long CollectionHireId { get; set; }

    public Guid CollectionId { get; set; }

    public Guid SalesOrderId { get; set; }

    [Column("Downpayment_Installment")]
    [StringLength(1)]
    [Unicode(false)]
    public string DownpaymentInstallment { get; set; } = null!;

    [Column("Downpayment_Installment_No", TypeName = "numeric(18, 0)")]
    public decimal DownpaymentInstallmentNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime CollectionDate { get; set; }

    public double Amount { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CollectionId")]
    [InverseProperty("CollectionHires")]
    public virtual Collection Collection { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("CollectionHires")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
