using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PreImportIn")]
[Index("PreImportInId", "Lcno", "SupplierId", "LcsupplierId", "Date", "EnteredBy", "Approved", "ApprovalNote", "LocationId", "CompanyId", Name = "NonClusteredIndex-20150531-135152")]
[Index("PreImportInId", "Lcno", "Approved", "ApprovalDate", "InvoiceNo", "LocationId", Name = "NonClusteredIndex-20150531-135210")]
[Index("Lcno", "Approved", "ApprovalDate", Name = "NonClusteredIndex-20150531-135237")]
[Index("PreImportInId", "Lcno", "Approved", Name = "PLCA")]
public partial class PreImportIn
{
    [Key]
    public long PreImportInId { get; set; }

    [Column("LCNo")]
    [StringLength(25)]
    [Unicode(false)]
    public string Lcno { get; set; } = null!;

    public long SupplierId { get; set; }

    [Column("LCSupplierId")]
    public long? LcsupplierId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long EnteredBy { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long? BankId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ApprovalNote { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PurchaseRefNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long? ProjectId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PartShipmentNo { get; set; }

    public long? PurchaseOrderId { get; set; }

    [Column("VatPostingByAPI")]
    [StringLength(1)]
    [Unicode(false)]
    public string? VatPostingByApi { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PreImportInApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("PreImportIns")]
    public virtual Bank? Bank { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("PreImportInCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PreImportIns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("PreImportInEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LcsupplierId")]
    [InverseProperty("PreImportInLcsuppliers")]
    public virtual Supplier? Lcsupplier { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("PreImportIns")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("PreImportIn")]
    public virtual ICollection<PreImportInDetail> PreImportInDetails { get; } = new List<PreImportInDetail>();

    [ForeignKey("ProjectId")]
    [InverseProperty("PreImportIns")]
    public virtual Project? Project { get; set; }

    [ForeignKey("PurchaseOrderId")]
    [InverseProperty("PreImportIns")]
    public virtual PurchaseOrder? PurchaseOrder { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("PreImportInSuppliers")]
    public virtual Supplier Supplier { get; set; } = null!;
}
