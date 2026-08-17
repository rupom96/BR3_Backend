using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VoucherDetailCheque")]
public partial class VoucherDetailCheque
{
    [Key]
    public long VoucherDetailChequeId { get; set; }

    public Guid VoucherDetailId { get; set; }

    public Guid VoucherId { get; set; }

    public long BankId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ChequeNo { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime ChequeDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("VoucherDetailCheques")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("VoucherDetailCheques")]
    public virtual Voucher Voucher { get; set; } = null!;

    [ForeignKey("VoucherDetailId")]
    [InverseProperty("VoucherDetailCheques")]
    public virtual VoucherDetail VoucherDetail { get; set; } = null!;
}
