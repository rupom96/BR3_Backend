using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AssetGroup")]
public partial class AssetGroup
{
    [Key]
    public long AssetGroupId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    public long? CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("AssetGroups")]
    public virtual Company? Company { get; set; }

    [InverseProperty("AssetGroup")]
    public virtual ICollection<DepreciationPolicy> DepreciationPolicies { get; } = new List<DepreciationPolicy>();

    [InverseProperty("AssetGroup")]
    public virtual ICollection<FixedAsset> FixedAssets { get; } = new List<FixedAsset>();
}
