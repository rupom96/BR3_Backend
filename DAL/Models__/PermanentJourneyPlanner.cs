using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PermanentJourneyPlanner")]
public partial class PermanentJourneyPlanner
{
    [Key]
    [Column("PermanentJourneyPlanner")]
    public long PermanentJourneyPlanner1 { get; set; }

    public long DistributorId { get; set; }

    public long AreaId { get; set; }

    public long EmployeeId { get; set; }

    public double? Days { get; set; }

    public long CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EffectiveDate { get; set; }

    [ForeignKey("AreaId")]
    [InverseProperty("PermanentJourneyPlanners")]
    public virtual Area Area { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("PermanentJourneyPlanners")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DistributorId")]
    [InverseProperty("PermanentJourneyPlanners")]
    public virtual Buyer Distributor { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("PermanentJourneyPlanners")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("PermanentJourneyPlanners")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
