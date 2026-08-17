using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitIncurredDetail")]
public partial class PpmBenefitIncurredDetail
{
    [Key]
    [Column("PPMBenefitIncurredDetailId")]
    public long PpmbenefitIncurredDetailId { get; set; }

    public long BenefitIncurredId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public double PriceInvoicedTotal { get; set; }

    public double BenefitAmount { get; set; }

    public double? CarryOnQuantity { get; set; }

    [ForeignKey("BenefitIncurredId")]
    [InverseProperty("PpmBenefitIncurredDetails")]
    public virtual PpmBenefitIncurred BenefitIncurred { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("PpmBenefitIncurredDetails")]
    public virtual Product Product { get; set; } = null!;
}
