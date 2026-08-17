using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChequeDetailPayment")]
[Index("ChequeDetailPaymentId", "PaymentId", "ChequeNo", "BankId", "ChequeDate", "HonorDate", "Date", Name = "NonClusteredIndex-20150531-133211")]
[Index("BankId", "Date", "ExpiryDate", Name = "NonClusteredIndex-20150531-133226")]
public partial class ChequeDetailPayment
{
    [Key]
    public long ChequeDetailPaymentId { get; set; }

    public long? PaymentId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string ChequeNo { get; set; } = null!;

    public long BankId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ChequeDate { get; set; }

    public double ChequeAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? CqdCollected { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SendDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? HonorDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Dateofentry { get; set; }

    public long? SendBankId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Disreason { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Frequency { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CommitmentDate { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CardType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpiryDate { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? AuthorizationNo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? PrintStatus { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("ChequeDetailPaymentBanks")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("PaymentId")]
    [InverseProperty("ChequeDetailPayments")]
    public virtual Payment? Payment { get; set; }

    [ForeignKey("SendBankId")]
    [InverseProperty("ChequeDetailPaymentSendBanks")]
    public virtual Bank? SendBank { get; set; }
}
