using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitQuantityRange")]
public partial class PpmBenefitQuantityRange
{
    [Key]
    [Column("PPMBenefitQuantityRangeId")]
    public long PpmbenefitQuantityRangeId { get; set; }

    [Column("PPMBenefitId")]
    public long PpmbenefitId { get; set; }

    public double QuantityLower { get; set; }

    public double QuantityHigher { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AmtPer { get; set; } = null!;

    public double Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PpmbenefitId")]
    [InverseProperty("PpmBenefitQuantityRanges")]
    public virtual PpmBenefit Ppmbenefit { get; set; } = null!;
}
