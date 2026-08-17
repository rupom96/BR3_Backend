using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Level")]
public partial class Level
{
    [Key]
    public long LevelId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [InverseProperty("Level")]
    public virtual ICollection<BiznessEventActionRole> BiznessEventActionRoles { get; } = new List<BiznessEventActionRole>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Levels")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("Levels")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("Level")]
    public virtual ICollection<ProjectRole> ProjectRoles { get; } = new List<ProjectRole>();

    [InverseProperty("Level")]
    public virtual ICollection<SecurityReportLevel> SecurityReportLevels { get; } = new List<SecurityReportLevel>();

    [InverseProperty("Level")]
    public virtual ICollection<SecurityUser> SecurityUsers { get; } = new List<SecurityUser>();
}
