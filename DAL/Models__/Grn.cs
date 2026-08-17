using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("GRN")]
public partial class Grn
{
    [Key]
    [Column("GRId")]
    public long Grid { get; set; }

    [Column("GRNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string Grno { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string ReferenceNo { get; set; } = null!;

    public long SupplierId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long EnteredBy { get; set; }

    public long PaymentModeId { get; set; }

    public long PaymentTermsId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public double TotalAmount { get; set; }

    public long CompanyId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PurchaseOrderNo { get; set; }

    public long ProjectId { get; set; }

    public double? PreviousDues { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ChallanNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ChallanDate { get; set; }

    public double CurrencyRate { get; set; }

    public double? AdditionalCost { get; set; }

    public Guid? VoucherId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long BiznessEventTypeId { get; set; }

    [Column("LocationID")]
    public long LocationId { get; set; }

    public double? TotalVat { get; set; }

    [Column("TotalSD")]
    public double? TotalSd { get; set; }

    public double? TotalTax { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? OrderType { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("GrnApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("Grns")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("GrnCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Grns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("GrnEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("Gr")]
    public virtual ICollection<GrndetailSerial> GrndetailSerials { get; } = new List<GrndetailSerial>();

    [InverseProperty("Gr")]
    public virtual ICollection<Grndetail> Grndetails { get; } = new List<Grndetail>();

    [InverseProperty("Gr")]
    public virtual ICollection<LpurchaseInDetail> LpurchaseInDetails { get; } = new List<LpurchaseInDetail>();

    [ForeignKey("SupplierId")]
    [InverseProperty("Grns")]
    public virtual Supplier Supplier { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("Grns")]
    public virtual Voucher? Voucher { get; set; }
}
