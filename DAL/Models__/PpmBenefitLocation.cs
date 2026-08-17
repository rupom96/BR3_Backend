using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitLocation")]
public partial class PpmBenefitLocation
{
    [Key]
    [Column("PPMBenefitLocationId")]
    public long PpmbenefitLocationId { get; set; }

    [Column("PPMBenefitId")]
    public long PpmbenefitId { get; set; }

    public long LocationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AmtPer { get; set; } = null!;

    public double Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("PpmBenefitLocations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PpmbenefitId")]
    [InverseProperty("PpmBenefitLocations")]
    public virtual PpmBenefit Ppmbenefit { get; set; } = null!;
}
