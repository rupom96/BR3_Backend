using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("District")]
[Index("Name", "DivisionId", "DateOfEntry", "CompanyId", Name = "4425")]
public partial class District
{
    [Key]
    public long DistrictId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long DivisionId { get; set; }

    public long InChargeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    [InverseProperty("District")]
    public virtual ICollection<Area> Areas { get; } = new List<Area>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Districts")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DivisionId")]
    [InverseProperty("Districts")]
    public virtual Division Division { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("Districts")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("InChargeId")]
    [InverseProperty("Districts")]
    public virtual Employee InCharge { get; set; } = null!;
}
