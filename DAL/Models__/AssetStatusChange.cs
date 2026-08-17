using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AssetStatusChange")]
public partial class AssetStatusChange
{
    [Key]
    public long AssetStatusChangeId { get; set; }

    public long? AssetEventId { get; set; }

    public long? FixedAssetId { get; set; }

    public long ProjectId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string TranstionCode { get; set; } = null!;

    public long? EntryBy { get; set; }

    public long RequestedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RequestedDate { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    public long? PreviousStatus { get; set; }

    public long? RequiredStatus { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Reason { get; set; }

    public long? PreviousUser { get; set; }

    public long RequiredUser { get; set; }

    public long? PreviousLocation { get; set; }

    public long? PreviousDepartment { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SerialNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RequisitionNo { get; set; }

    public long? RequiredDepartment { get; set; }

    public long? RequiredLocation { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("AssetStatusChangeApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("AssetEventId")]
    [InverseProperty("AssetStatusChangeAssetEvents")]
    public virtual BiznessEvent? AssetEvent { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("AssetStatusChangeCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("AssetStatusChangeEntryByNavigations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("FixedAssetId")]
    [InverseProperty("AssetStatusChanges")]
    public virtual FixedAsset? FixedAsset { get; set; }

    [ForeignKey("PreviousDepartment")]
    [InverseProperty("AssetStatusChangePreviousDepartmentNavigations")]
    public virtual Department? PreviousDepartmentNavigation { get; set; }

    [ForeignKey("PreviousLocation")]
    [InverseProperty("AssetStatusChangePreviousLocationNavigations")]
    public virtual Location? PreviousLocationNavigation { get; set; }

    [ForeignKey("PreviousStatus")]
    [InverseProperty("AssetStatusChangePreviousStatusNavigations")]
    public virtual BiznessEvent? PreviousStatusNavigation { get; set; }

    [ForeignKey("PreviousUser")]
    [InverseProperty("AssetStatusChangePreviousUserNavigations")]
    public virtual Employee? PreviousUserNavigation { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("AssetStatusChanges")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("RequestedBy")]
    [InverseProperty("AssetStatusChangeRequestedByNavigations")]
    public virtual Employee RequestedByNavigation { get; set; } = null!;

    [ForeignKey("RequiredDepartment")]
    [InverseProperty("AssetStatusChangeRequiredDepartmentNavigations")]
    public virtual Department? RequiredDepartmentNavigation { get; set; }

    [ForeignKey("RequiredLocation")]
    [InverseProperty("AssetStatusChangeRequiredLocationNavigations")]
    public virtual Location? RequiredLocationNavigation { get; set; }

    [ForeignKey("RequiredStatus")]
    [InverseProperty("AssetStatusChangeRequiredStatusNavigations")]
    public virtual BiznessEvent? RequiredStatusNavigation { get; set; }

    [ForeignKey("RequiredUser")]
    [InverseProperty("AssetStatusChangeRequiredUserNavigations")]
    public virtual Employee RequiredUserNavigation { get; set; } = null!;
}
