using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_PackageDetailSalesType")]
public partial class PpmPackageDetailSalesType
{
    [Key]
    [Column("PPMPackageDetailSalesTypeId")]
    public long PpmpackageDetailSalesTypeId { get; set; }

    public long PackageId { get; set; }

    public long SalesTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmPackageDetailSalesTypes")]
    public virtual PpmPackage Package { get; set; } = null!;

    [ForeignKey("SalesTypeId")]
    [InverseProperty("PpmPackageDetailSalesTypes")]
    public virtual BiznessEventType SalesType { get; set; } = null!;
}
