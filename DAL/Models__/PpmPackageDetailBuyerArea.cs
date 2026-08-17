using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_PackageDetailBuyerArea")]
public partial class PpmPackageDetailBuyerArea
{
    [Key]
    [Column("PPMPackageDetailBuyerAreaId")]
    public long PpmpackageDetailBuyerAreaId { get; set; }

    public long PackageId { get; set; }

    public long? BuyerAreaId { get; set; }

    public long? BuyerLandMarkId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BuyerAreaId")]
    [InverseProperty("PpmPackageDetailBuyerAreas")]
    public virtual Area? BuyerArea { get; set; }

    [ForeignKey("BuyerLandMarkId")]
    [InverseProperty("PpmPackageDetailBuyerAreas")]
    public virtual AhLandMark? BuyerLandMark { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmPackageDetailBuyerAreas")]
    public virtual PpmPackage Package { get; set; } = null!;
}
