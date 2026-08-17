using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_PdtComb2")]
public partial class PpmPdtComb2
{
    [Key]
    [Column("PPMPdtComb2Id")]
    public long PpmpdtComb2Id { get; set; }

    public long PackageId { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string CardLevel { get; set; } = null!;

    public long ProductGroupId { get; set; }

    public long ProductBrandId { get; set; }

    public double Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmPdtComb2s")]
    public virtual PpmPackage Package { get; set; } = null!;

    [ForeignKey("ProductBrandId")]
    [InverseProperty("PpmPdtComb2s")]
    public virtual Brand ProductBrand { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("PpmPdtComb2s")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
