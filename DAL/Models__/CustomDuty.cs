using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomDuty")]
public partial class CustomDuty
{
    [Key]
    public long CustomsDutyId { get; set; }

    public long ProductGroupId { get; set; }

    public double Duty { get; set; }

    public double DutyIns { get; set; }

    public double SupDuty { get; set; }

    public double SupDutyIns { get; set; }

    [Column("VAT")]
    public double Vat { get; set; }

    [Column("VATIns")]
    public double Vatins { get; set; }

    public double Ait { get; set; }

    public double AitIns { get; set; }

    public double Lf { get; set; }

    public double LfIns { get; set; }

    [Column("PSI")]
    public double Psi { get; set; }

    [Column("PSIIns")]
    public double Psiins { get; set; }

    public double Dsi { get; set; }

    public double DsiIns { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CustomDuties")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("CustomDuties")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
