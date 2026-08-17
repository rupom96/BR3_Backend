using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class FeatureLoadingOption
{
    [Key]
    public long FeatureLoadingOptionsId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [InverseProperty("FeatureLoadingOptions")]
    public virtual ICollection<FeatureDetail> FeatureDetails { get; } = new List<FeatureDetail>();
}
