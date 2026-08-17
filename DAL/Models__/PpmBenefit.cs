using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_Benefit")]
public partial class PpmBenefit
{
    [Key]
    [Column("PPMBenefitId")]
    public long PpmbenefitId { get; set; }

    public long BenefitTypeId { get; set; }

    public long PackageId { get; set; }

    public bool IsPointBenefit { get; set; }

    public double? PointAmountCalculationSlab { get; set; }

    public double? PointsEarned { get; set; }

    public bool IsDetail { get; set; }

    public long? DiscountTypeId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AmtPer { get; set; }

    public double? Amount { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? OrderInInvoice { get; set; }

    public bool? CalculateOnSubTotal { get; set; }

    public bool? ApplicableOnNextInvoice { get; set; }

    public bool? ApplicableThisInvoiceAmount { get; set; }

    public double? MinimumApplicableAmountInInvoice { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? ApplicableWithinNextDays { get; set; }

    public bool? RecursiveEffect { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? IsCarry { get; set; }

    public long? UnitTypeId { get; set; }

    [ForeignKey("BenefitTypeId")]
    [InverseProperty("PpmBenefits")]
    public virtual PpmBenefitType BenefitType { get; set; } = null!;

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("PpmBenefits")]
    public virtual DiscountType? DiscountType { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmBenefits")]
    public virtual PpmPackage Package { get; set; } = null!;

    [InverseProperty("Ppmbenefit")]
    public virtual ICollection<PpmBenefitFreeProduct> PpmBenefitFreeProducts { get; } = new List<PpmBenefitFreeProduct>();

    [InverseProperty("Ppmbenefit")]
    public virtual ICollection<PpmBenefitInvoiceRange> PpmBenefitInvoiceRanges { get; } = new List<PpmBenefitInvoiceRange>();

    [InverseProperty("Ppmbenefit")]
    public virtual ICollection<PpmBenefitLocation> PpmBenefitLocations { get; } = new List<PpmBenefitLocation>();

    [InverseProperty("Ppmbenefit")]
    public virtual ICollection<PpmBenefitProductDiscount> PpmBenefitProductDiscounts { get; } = new List<PpmBenefitProductDiscount>();

    [InverseProperty("Ppmbenefit")]
    public virtual ICollection<PpmBenefitQuantityRange> PpmBenefitQuantityRanges { get; } = new List<PpmBenefitQuantityRange>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PpmBenefits")]
    public virtual UnitType? UnitType { get; set; }
}
