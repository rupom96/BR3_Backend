using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReplacedProductIn")]
[Index("SupplierId", "Date", "Approved", Name = "Ind")]
public partial class ReplacedProductIn
{
    [Key]
    public long ReplacedProductInId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string ReplacedInNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long ReceivedBy { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceChallanNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long SupplierId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public double Cost { get; set; }

    public double CurrencyRate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ReplacedProductInApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("ReplacedProductInCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ReplacedProductIns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ReplacedProductIns")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ReceivedBy")]
    [InverseProperty("ReplacedProductInReceivedByNavigations")]
    public virtual SecurityUser ReceivedByNavigation { get; set; } = null!;

    [InverseProperty("ReplacedProductIn")]
    public virtual ICollection<ReplacedProductInDetail> ReplacedProductInDetails { get; } = new List<ReplacedProductInDetail>();

    [ForeignKey("SupplierId")]
    [InverseProperty("ReplacedProductIns")]
    public virtual Supplier Supplier { get; set; } = null!;
}
