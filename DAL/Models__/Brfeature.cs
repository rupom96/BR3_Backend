using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BRFeature")]
public partial class Brfeature
{
    [Key]
    public long FeatureId { get; set; }

    [StringLength(50)]
    public string? ModuleName { get; set; }

    [StringLength(50)]
    public string? Name { get; set; }

    [StringLength(50)]
    public string? Caption { get; set; }

    public long? CompanyId { get; set; }

    public bool? IsAllowed { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Brfeatures")]
    public virtual Company? Company { get; set; }
}
