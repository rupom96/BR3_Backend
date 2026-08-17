using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Feature")]
public partial class Feature
{
    [Key]
    public long FeatureId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Category { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    public bool? IsMaster { get; set; }

    public bool? IsDefault { get; set; }

    public int? MasterGroupLevel { get; set; }

    [InverseProperty("Feature")]
    public virtual ICollection<FeatureDetail> FeatureDetails { get; } = new List<FeatureDetail>();

    [InverseProperty("Feature")]
    public virtual ICollection<FeatureValue> FeatureValues { get; } = new List<FeatureValue>();
}
