using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_PdtComb3")]
public partial class PpmPdtComb3
{
    [Key]
    [Column("PPMPdtComb3Id")]
    public long PpmpdtComb3Id { get; set; }

    public long PackageId { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string CardLevel { get; set; } = null!;

    public long ProductGroupId { get; set; }

    public long ProductBrandId { get; set; }

    public long ProductCategoryId { get; set; }

    public double Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmPdtComb3s")]
    public virtual PpmPackage Package { get; set; } = null!;

    [ForeignKey("ProductBrandId")]
    [InverseProperty("PpmPdtComb3s")]
    public virtual Brand ProductBrand { get; set; } = null!;

    [ForeignKey("ProductCategoryId")]
    [InverseProperty("PpmPdtComb3s")]
    public virtual Category ProductCategory { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("PpmPdtComb3s")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
