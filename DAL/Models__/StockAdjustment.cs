using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockAdjustment")]
[Index("StockAdjustmentId", "BiznessEventTypeId", "ProjectId", "AdjustmentNo", "Date", "LocationId", "CompanyId", "Approved", "AdjustmentNature", "StockLocationId", "ReferenceNo", Name = "NonClusteredIndex-20190212-113115")]
[Index("StockAdjustmentId", "BiznessEventTypeId", "AdjustmentNo", "Date", "LocationId", "CompanyId", "Approved", Name = "NonClusteredIndex-20190212-113147")]
public partial class StockAdjustment
{
    [Key]
    public Guid StockAdjustmentId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long ProjectId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string AdjustmentNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDateTime { get; set; }

    /// <summary>
    /// A = Addition
    /// S = Subtraction
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? AdjustmentType { get; set; }

    public Guid? VoucherId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AdjustmentNature { get; set; } = null!;

    public long? StockLocationId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PurchaseNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemark { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("StockAdjustmentApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("StockAdjustments")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("StockAdjustments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("StockAdjustmentEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("StockAdjustmentLocations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("StockAdjustments")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("StockAdjustment")]
    public virtual ICollection<StockAdjustmentDetail> StockAdjustmentDetails { get; } = new List<StockAdjustmentDetail>();

    [ForeignKey("StockLocationId")]
    [InverseProperty("StockAdjustmentStockLocations")]
    public virtual Location? StockLocation { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("StockAdjustments")]
    public virtual Voucher? Voucher { get; set; }
}
