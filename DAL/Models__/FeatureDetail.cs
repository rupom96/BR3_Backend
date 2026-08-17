using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FeatureDetail")]
public partial class FeatureDetail
{
    [Key]
    public long FeatureDetailId { get; set; }

    public long? FeatureId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Caption { get; set; }

    public long? FixedValueTypeId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? DefaultValue { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? AssignedValue { get; set; }

    public long? CompanyId { get; set; }

    public bool? IsAssigned { get; set; }

    public bool? IsMandatory { get; set; }

    public int? GroupLevel { get; set; }

    public long? FeatureLoadingOptionsId { get; set; }

    [Unicode(false)]
    public string? Help { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FeatureNo { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("FeatureDetails")]
    public virtual Company? Company { get; set; }

    [ForeignKey("FeatureId")]
    [InverseProperty("FeatureDetails")]
    public virtual Feature? Feature { get; set; }

    [ForeignKey("FeatureLoadingOptionsId")]
    [InverseProperty("FeatureDetails")]
    public virtual FeatureLoadingOption? FeatureLoadingOptions { get; set; }

    [InverseProperty("FeatureDetail")]
    public virtual ICollection<FeatureValue> FeatureValues { get; } = new List<FeatureValue>();
}
