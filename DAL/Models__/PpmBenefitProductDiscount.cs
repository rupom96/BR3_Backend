using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitProductDiscount")]
public partial class PpmBenefitProductDiscount
{
    [Key]
    [Column("PPMBenefitProductDiscountId")]
    public long PpmbenefitProductDiscountId { get; set; }

    [Column("PPMBenefitId")]
    public long PpmbenefitId { get; set; }

    public long ProductId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AmtPer { get; set; } = null!;

    public double Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PpmbenefitId")]
    [InverseProperty("PpmBenefitProductDiscounts")]
    public virtual PpmBenefit Ppmbenefit { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("PpmBenefitProductDiscounts")]
    public virtual Product Product { get; set; } = null!;
}
