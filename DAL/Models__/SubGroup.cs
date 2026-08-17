using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SubGroup")]
public partial class SubGroup
{
    [Key]
    public long SubGroupId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SubGroups")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SubGroups")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("SubGroup")]
    public virtual ICollection<ProductAdditional> ProductAdditionals { get; } = new List<ProductAdditional>();
}
