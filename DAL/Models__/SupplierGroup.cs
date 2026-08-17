using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupplierGroup")]
public partial class SupplierGroup
{
    [Key]
    public long SupplierGroupId { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SupplierGroups")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SupplierGroups")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("Group")]
    public virtual ICollection<Supplier> Suppliers { get; } = new List<Supplier>();
}
