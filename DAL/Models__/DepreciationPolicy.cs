using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DepreciationPolicy")]
public partial class DepreciationPolicy
{
    [Key]
    public long DepreciationPolicyId { get; set; }

    public long? AssetGroupId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string DepreciationMethod { get; set; } = null!;

    public double? DepreciationRate { get; set; }

    [Column("CompanyID")]
    public long? CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("AssetGroupId")]
    [InverseProperty("DepreciationPolicies")]
    public virtual AssetGroup? AssetGroup { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("DepreciationPolicies")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("DepreciationPolicies")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
