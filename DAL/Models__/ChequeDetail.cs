using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChequeDetail")]
[Index("CollectionId", "BankId", "CqdCollected", "SendBankId", Name = "CQD")]
[Index("ChequeNo", Name = "Ind1")]
[Index("ChequeDate", "CqdCollected", Name = "_dta_index_ChequeDetail_20_1122103038__K5_K7_1_2_3_4_6_8_9")]
[Index("ChequeDate", "CqdCollected", "HonorDate", "ChequeDetailId", "BankId", "CollectionId", Name = "_dta_index_ChequeDetail_20_1122103038__K5_K7_K9_K1_K4_K2_3_6_8")]
[Index("CollectionId", "ChequeNo", Name = "gssr")]
public partial class ChequeDetail
{
    [Key]
    public Guid ChequeDetailId { get; set; }

    public Guid CollectionId { get; set; }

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

    [Column("EMIId")]
    public long? Emiid { get; set; }

    [Column("EMIDeductionPercentage")]
    public double? EmideductionPercentage { get; set; }

    [Column("POSMachineBankId")]
    public long? PosmachineBankId { get; set; }

    public double? BankCharge { get; set; }

    public double? CashBackAmount { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("ChequeDetailBanks")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("CollectionId")]
    [InverseProperty("ChequeDetails")]
    public virtual Collection Collection { get; set; } = null!;

    [ForeignKey("Emiid")]
    [InverseProperty("ChequeDetails")]
    public virtual CardEmideduction? Emi { get; set; }

    [ForeignKey("PosmachineBankId")]
    [InverseProperty("ChequeDetailPosmachineBanks")]
    public virtual Bank? PosmachineBank { get; set; }

    [ForeignKey("SendBankId")]
    [InverseProperty("ChequeDetailSendBanks")]
    public virtual Bank? SendBank { get; set; }
}
