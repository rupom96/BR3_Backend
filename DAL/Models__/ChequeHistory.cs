using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChequeHistory")]
[Index("ChequeType", "CollectionId", "ChequeNo", "ChequeDate", "BankId", Name = "Ind")]
[Index("CollectionId", Name = "Ind1")]
[Index("CollectionId", "BankId", "Treatment", "SendBankId", Name = "uyt")]
public partial class ChequeHistory
{
    [Key]
    public long ChequeHistoryId { get; set; }

    /// <summary>
    /// C=Collection, P=Payment
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ChequeType { get; set; } = null!;

    public Guid? CollectionId { get; set; }

    public long? PaymenyId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string ChequeNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ChequeDate { get; set; }

    public long BankId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Treatment { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TreatmentDate { get; set; }

    public long? SendBankId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public Guid? VoucherId { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("ChequeHistoryBanks")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("CollectionId")]
    [InverseProperty("ChequeHistories")]
    public virtual Collection? Collection { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("ChequeHistories")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("PaymenyId")]
    [InverseProperty("ChequeHistories")]
    public virtual Payment? Paymeny { get; set; }

    [ForeignKey("SendBankId")]
    [InverseProperty("ChequeHistorySendBanks")]
    public virtual Bank? SendBank { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("ChequeHistories")]
    public virtual Voucher? Voucher { get; set; }
}
