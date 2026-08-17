using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Division")]
[Index("Code", "Name", "RegionId", "DateOfEntry", "CompanyId", Name = "112")]
public partial class Division
{
    [Key]
    public long DivisionId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long RegionId { get; set; }

    public long InChargeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Divisions")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Division")]
    public virtual ICollection<District> Districts { get; } = new List<District>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Divisions")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("InChargeId")]
    [InverseProperty("Divisions")]
    public virtual Employee InCharge { get; set; } = null!;

    [ForeignKey("RegionId")]
    [InverseProperty("Divisions")]
    public virtual Region Region { get; set; } = null!;
}
