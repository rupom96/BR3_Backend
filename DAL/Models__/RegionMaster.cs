using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RegionMaster")]
[Index("RegionMasterId", "Name", "CompanyId", Name = "Ind")]
public partial class RegionMaster
{
    [Key]
    public long RegionMasterId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long InchargeId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("RegionMasters")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("RegionMasters")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("InchargeId")]
    [InverseProperty("RegionMasters")]
    public virtual Employee Incharge { get; set; } = null!;

    [InverseProperty("RegionMaster")]
    public virtual ICollection<Region> Regions { get; } = new List<Region>();
}
