using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Profession")]
public partial class Profession
{
    [Key]
    public long ProfessionId { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [InverseProperty("Profession")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Professions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("Professions")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("Profession")]
    public virtual ICollection<Supplier> Suppliers { get; } = new List<Supplier>();
}
