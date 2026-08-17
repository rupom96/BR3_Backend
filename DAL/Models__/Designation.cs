using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Designation")]
public partial class Designation
{
    [Key]
    public long DesignationId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Designations")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Designation")]
    public virtual ICollection<Employee> Employees { get; } = new List<Employee>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Designations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
