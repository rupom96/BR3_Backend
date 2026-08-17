using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_PdtComb6")]
public partial class PpmPdtComb6
{
    [Key]
    [Column("PPMPdtComb6Id")]
    public long PpmpdtComb6Id { get; set; }

    public long PackageId { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string CardLevel { get; set; } = null!;

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmPdtComb6s")]
    public virtual PpmPackage Package { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("PpmPdtComb6s")]
    public virtual Product Product { get; set; } = null!;
}
