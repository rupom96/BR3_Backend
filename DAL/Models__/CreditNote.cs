using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CreditNote")]
[Index("CreditNoteId", "Date", "BuyerId", "Approved", Name = "Ind")]
[Index("BuyerId", "Date", "Approved", Name = "Ind1")]
public partial class CreditNote
{
    [Key]
    public long CreditNoteId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string CreditNoteNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long UserId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long BuyerId { get; set; }

    public double Total { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public Guid? VoucherId { get; set; }

    public double? CurrencyRate { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CreditNoteApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CreditNotes")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("CreditNoteCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CreditNotes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CreditNote")]
    public virtual ICollection<CreditNoteDetailSerial> CreditNoteDetailSerials { get; } = new List<CreditNoteDetailSerial>();

    [InverseProperty("CreditNote")]
    public virtual ICollection<CreditNoteDetail> CreditNoteDetails { get; } = new List<CreditNoteDetail>();

    [ForeignKey("LocationId")]
    [InverseProperty("CreditNotes")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("CreditNoteUsers")]
    public virtual SecurityUser User { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("CreditNotes")]
    public virtual Voucher? Voucher { get; set; }
}
