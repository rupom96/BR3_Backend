using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChequeAWBPayment")]
[Index("SupplierId", "AdjustmentDate", Name = "Ind")]
public partial class ChequeAwbpayment
{
    [Key]
    [Column("ChequeAWBPaymentId")]
    public long ChequeAwbpaymentId { get; set; }

    public long PaymentId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string ChequeNo { get; set; } = null!;

    public double ChequeAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ChequeDate { get; set; }

    public long BankId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime AdjustmentDate { get; set; }

    public long SupplierId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("ChequeAwbpayments")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("ChequeAwbpayments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("ChequeAwbpayments")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ChequeAwbpayments")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PaymentId")]
    [InverseProperty("ChequeAwbpayments")]
    public virtual Payment Payment { get; set; } = null!;

    [ForeignKey("SupplierId")]
    [InverseProperty("ChequeAwbpayments")]
    public virtual Supplier Supplier { get; set; } = null!;
}
