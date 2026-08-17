using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_PackageDetailBuyerGroupGrade")]
public partial class PpmPackageDetailBuyerGroupGrade
{
    [Key]
    [Column("PPMPackageDetailBuyerGroupGradeId")]
    public long PpmpackageDetailBuyerGroupGradeId { get; set; }

    public long PackageId { get; set; }

    public long? BuyerGroupId { get; set; }

    public long? BuyerGradeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BuyerGradeId")]
    [InverseProperty("PpmPackageDetailBuyerGroupGrades")]
    public virtual BuyerGrading? BuyerGrade { get; set; }

    [ForeignKey("BuyerGroupId")]
    [InverseProperty("PpmPackageDetailBuyerGroupGrades")]
    public virtual BuyerGroup? BuyerGroup { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmPackageDetailBuyerGroupGrades")]
    public virtual PpmPackage Package { get; set; } = null!;
}
