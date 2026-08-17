using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_Package")]
public partial class PpmPackage
{
    [Key]
    [Column("PPMPackageId")]
    public long PpmpackageId { get; set; }

    [StringLength(50)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime OpeningDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndingDate { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal CutOffPeriodDays { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Packagetype { get; set; } = null!;

    public bool Active { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDate { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? CalculationStyle { get; set; }

    public bool? OnProcess { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PpmPackageApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("PpmPackageCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PpmPackages")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CreatedBy")]
    [InverseProperty("PpmPackages")]
    public virtual Employee CreatedByNavigation { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("PpmPackageEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("PpmPackages")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Package")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurreds { get; } = new List<PpmBenefitIncurred>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmBenefit> PpmBenefits { get; } = new List<PpmBenefit>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPackageDetailBuyerArea> PpmPackageDetailBuyerAreas { get; } = new List<PpmPackageDetailBuyerArea>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPackageDetailBuyerGroupGrade> PpmPackageDetailBuyerGroupGrades { get; } = new List<PpmPackageDetailBuyerGroupGrade>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPackageDetailSalesType> PpmPackageDetailSalesTypes { get; } = new List<PpmPackageDetailSalesType>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPdtComb1> PpmPdtComb1s { get; } = new List<PpmPdtComb1>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPdtComb2> PpmPdtComb2s { get; } = new List<PpmPdtComb2>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPdtComb3> PpmPdtComb3s { get; } = new List<PpmPdtComb3>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPdtComb4> PpmPdtComb4s { get; } = new List<PpmPdtComb4>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmPdtComb6> PpmPdtComb6s { get; } = new List<PpmPdtComb6>();

    [InverseProperty("Package")]
    public virtual ICollection<PpmProcessLogDetail> PpmProcessLogDetails { get; } = new List<PpmProcessLogDetail>();
}
