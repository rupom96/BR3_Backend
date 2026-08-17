using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FeatureValue")]
public partial class FeatureValue
{
    [Key]
    public long FeatureValueId { get; set; }

    public long? FeatureId { get; set; }

    public long? FeatureDetailId { get; set; }

    public bool? IsAssigned { get; set; }

    [StringLength(50)]
    public string? Value { get; set; }

    [ForeignKey("FeatureId")]
    [InverseProperty("FeatureValues")]
    public virtual Feature? Feature { get; set; }

    [ForeignKey("FeatureDetailId")]
    [InverseProperty("FeatureValues")]
    public virtual FeatureDetail? FeatureDetail { get; set; }
}
