using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedAsset")]
public partial class FixedAsset
{
    [Key]
    public long FixedAssetId { get; set; }

    public long ProductId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    public long? AssetGroupId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? AdditionalSerial { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PurchaseDate { get; set; }

    public long CurrentUserId { get; set; }

    public long LocationId { get; set; }

    public long? DepartmentId { get; set; }

    public double? Amount { get; set; }

    public double? Bookvalue { get; set; }

    public long AccountHeadVoucherId { get; set; }

    public long AccumulatedDepreciationHeadId { get; set; }

    [Column("Under_AMC")]
    [StringLength(1)]
    [Unicode(false)]
    public string? UnderAmc { get; set; }

    [Column("AMC_Period")]
    [StringLength(20)]
    [Unicode(false)]
    public string? AmcPeriod { get; set; }

    [Column("AMC_Amount")]
    public double? AmcAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AssetLastStatus { get; set; } = null!;

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AssetInputStatus { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CurrentStockSerial { get; set; }

    public double? SalvageValue { get; set; }

    public double? UsefulLife { get; set; }

    public long? DepreciationHeadId { get; set; }

    public byte[]? Attachment { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FileName { get; set; }

    [StringLength(200)]
    public string? ContentType { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AssetStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Code { get; set; }

    public Guid? VoucherId { get; set; }

    [ForeignKey("AccountHeadVoucherId")]
    [InverseProperty("FixedAssetAccountHeadVouchers")]
    public virtual Account AccountHeadVoucher { get; set; } = null!;

    [ForeignKey("AccumulatedDepreciationHeadId")]
    [InverseProperty("FixedAssetAccumulatedDepreciationHeads")]
    public virtual Account AccumulatedDepreciationHead { get; set; } = null!;

    [InverseProperty("FixedAsset")]
    public virtual ICollection<Amc> Amcs { get; } = new List<Amc>();

    [InverseProperty("Asset")]
    public virtual ICollection<AssetDepreciation> AssetDepreciations { get; } = new List<AssetDepreciation>();

    [InverseProperty("FixedAsset")]
    public virtual ICollection<AssetDisposal> AssetDisposals { get; } = new List<AssetDisposal>();

    [ForeignKey("AssetGroupId")]
    [InverseProperty("FixedAssets")]
    public virtual AssetGroup? AssetGroup { get; set; }

    [InverseProperty("FixedAsset")]
    public virtual ICollection<AssetStatusChange> AssetStatusChanges { get; } = new List<AssetStatusChange>();

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedAssets")]
    public virtual Company? Company { get; set; }

    [ForeignKey("CurrentUserId")]
    [InverseProperty("FixedAssets")]
    public virtual Employee CurrentUser { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("FixedAssets")]
    public virtual Department? Department { get; set; }

    [ForeignKey("DepreciationHeadId")]
    [InverseProperty("FixedAssetDepreciationHeads")]
    public virtual Account? DepreciationHead { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("FixedAssets")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("FixedAssets")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("FixedAssets")]
    public virtual Product Product { get; set; } = null!;

    [InverseProperty("FixedAsset")]
    public virtual ICollection<SpareAddOn> SpareAddOns { get; } = new List<SpareAddOn>();

    [InverseProperty("FixedAsset")]
    public virtual ICollection<VehicleInformation> VehicleInformations { get; } = new List<VehicleInformation>();

    [ForeignKey("VoucherId")]
    [InverseProperty("FixedAssets")]
    public virtual Voucher? Voucher { get; set; }
}
