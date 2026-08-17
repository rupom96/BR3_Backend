using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProjectGroup")]
public partial class ProjectGroup
{
    [Key]
    public long ProjectGroupId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Description { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProjectGroups")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("ProjectGroup")]
    public virtual ICollection<Project> Projects { get; } = new List<Project>();
}
