using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AssetDisposal")]
public partial class AssetDisposal
{
    [Key]
    public long AssetDisposalId { get; set; }

    public long FixedAssetId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    public double BookValue { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DisposalDate { get; set; }

    public long? RequestedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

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

    public long? CompanyId { get; set; }

    public long LocationId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Code { get; set; }

    public Guid? VoucherId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("AssetDisposalApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("AssetDisposalCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("AssetDisposals")]
    public virtual Company? Company { get; set; }

    [ForeignKey("FixedAssetId")]
    [InverseProperty("AssetDisposals")]
    public virtual FixedAsset FixedAsset { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("AssetDisposals")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("RequestedBy")]
    [InverseProperty("AssetDisposalRequestedByNavigations")]
    public virtual SecurityUser? RequestedByNavigation { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("AssetDisposals")]
    public virtual Voucher? Voucher { get; set; }
}
