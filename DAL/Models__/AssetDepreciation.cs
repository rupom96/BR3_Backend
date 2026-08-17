using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AssetDepreciation")]
public partial class AssetDepreciation
{
    [Key]
    public long AssetDepreciationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DepreciatedDate { get; set; }

    public double? BookValue { get; set; }

    public double? DepreciatedAmount { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Method { get; set; } = null!;

    public double? Rate { get; set; }

    public Guid? VoucherId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    [Column("CompanyID")]
    public long? CompanyId { get; set; }

    public long AssetId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Code { get; set; }

    [ForeignKey("AssetId")]
    [InverseProperty("AssetDepreciations")]
    public virtual FixedAsset Asset { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("AssetDepreciations")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("AssetDepreciations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("AssetDepreciations")]
    public virtual Voucher? Voucher { get; set; }
}
