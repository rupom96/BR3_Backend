using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ImportIn")]
[Index("ImportInNo", Name = "NonClusteredIndex-20150222-152845")]
[Index("Lcno", "Date", Name = "NonClusteredIndex-20150505-171836")]
[Index("ImportInId", "Date", "LocationId", "CompanyId", "Approved", Name = "NonClusteredIndex-20150505-172025")]
public partial class ImportIn
{
    [Key]
    public Guid ImportInId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string ImportInNo { get; set; } = null!;

    [Column("LCNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string Lcno { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long EnteredBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ApprovalNote { get; set; }

    public long ProjectId { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    public long? StockFrom { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PartShipmentNo { get; set; }

    [Column("VatPostingByAPI")]
    [StringLength(1)]
    [Unicode(false)]
    public string? VatPostingByApi { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ImportInApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("ImportInCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ImportIns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("ImportInEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("ImportIn")]
    public virtual ICollection<ImportInDetailSerial> ImportInDetailSerials { get; } = new List<ImportInDetailSerial>();

    [InverseProperty("ImportIn")]
    public virtual ICollection<ImportInDetail> ImportInDetails { get; } = new List<ImportInDetail>();

    [ForeignKey("LocationId")]
    [InverseProperty("ImportInLocations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("StockFrom")]
    [InverseProperty("ImportInStockFromNavigations")]
    public virtual Location? StockFromNavigation { get; set; }
}
