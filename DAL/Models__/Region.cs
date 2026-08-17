using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Region")]
[Index("RegionMasterId", "RegionId", "Name", "CompanyId", Name = "Ind")]
public partial class Region
{
    public long RegionMasterId { get; set; }

    [Key]
    public long RegionId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long InchargeId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Regions")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Region")]
    public virtual ICollection<Division> Divisions { get; } = new List<Division>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Regions")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("InchargeId")]
    [InverseProperty("Regions")]
    public virtual Employee Incharge { get; set; } = null!;

    [ForeignKey("RegionMasterId")]
    [InverseProperty("Regions")]
    public virtual RegionMaster RegionMaster { get; set; } = null!;
}
