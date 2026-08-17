using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitFreeProduct")]
public partial class PpmBenefitFreeProduct
{
    [Key]
    [Column("PPMBenefitFreeProductId")]
    public long PpmbenefitFreeProductId { get; set; }

    [Column("PPMBenefitId")]
    public long PpmbenefitId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    [ForeignKey("PpmbenefitId")]
    [InverseProperty("PpmBenefitFreeProducts")]
    public virtual PpmBenefit Ppmbenefit { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("PpmBenefitFreeProducts")]
    public virtual Product Product { get; set; } = null!;
}
