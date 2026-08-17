using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Tower")]
public partial class Tower
{
    [Key]
    public long TowerId { get; set; }

    public long AreaId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string TowerName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Cancelled { get; set; }

    public long? CanceledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDateTime { get; set; }

    [ForeignKey("AreaId")]
    [InverseProperty("Towers")]
    public virtual Area Area { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("Towers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Towers")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Tower")]
    public virtual ICollection<Pop> Pops { get; } = new List<Pop>();
}
