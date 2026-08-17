using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_PdtComb1")]
public partial class PpmPdtComb1
{
    [Key]
    [Column("PPMPdtComb1Id")]
    public long PpmpdtComb1Id { get; set; }

    public long PackageId { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string CardLevel { get; set; } = null!;

    public long ProductGroupId { get; set; }

    public double Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmPdtComb1s")]
    public virtual PpmPackage Package { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("PpmPdtComb1s")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
