using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DebitNote")]
public partial class DebitNote
{
    [Key]
    public long DebitNoteId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string DebitNoteNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long UserId { get; set; }

    [Column("LPurchaseId")]
    public Guid LpurchaseId { get; set; }

    [Column("SupplierID")]
    public long SupplierId { get; set; }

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

    [ForeignKey("ApprovedBy")]
    [InverseProperty("DebitNoteApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("DebitNoteCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("DebitNotes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("DebitNote")]
    public virtual ICollection<DebitNoteDetailSerial> DebitNoteDetailSerials { get; } = new List<DebitNoteDetailSerial>();

    [InverseProperty("DebitNote")]
    public virtual ICollection<DebitNoteDetail> DebitNoteDetails { get; } = new List<DebitNoteDetail>();

    [ForeignKey("LocationId")]
    [InverseProperty("DebitNotes")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("LpurchaseId")]
    [InverseProperty("DebitNotes")]
    public virtual LpurchaseIn Lpurchase { get; set; } = null!;

    [ForeignKey("SupplierId")]
    [InverseProperty("DebitNotes")]
    public virtual Supplier Supplier { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("DebitNoteUsers")]
    public virtual SecurityUser User { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("DebitNotes")]
    public virtual Voucher? Voucher { get; set; }
}
