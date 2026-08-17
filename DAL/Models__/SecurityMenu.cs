using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityMenu")]
[Index("SecurityMenuId", "Name", "Caption", "Serial", Name = "NonClusteredIndex-20150531-140448")]
[Index("SecurityMenuId", "Name", "Caption", Name = "NonClusteredIndex-20150531-140501")]
public partial class SecurityMenu
{
    [Key]
    public long SecurityMenuId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string Caption { get; set; } = null!;

    public long? FormRootId { get; set; }

    public double Serial { get; set; }

    [StringLength(50)]
    public string? Path { get; set; }

    public long ModuleId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? BiznessEventId { get; set; }

    public long? MenuNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VersionNumber { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("SecurityMenus")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("ModuleId")]
    [InverseProperty("SecurityMenus")]
    public virtual SecurityModule Module { get; set; } = null!;

    [InverseProperty("SecurityMenu")]
    public virtual ICollection<SecurityMenuAudit> SecurityMenuAudits { get; } = new List<SecurityMenuAudit>();

    [InverseProperty("Menu")]
    public virtual ICollection<SecurityMenuBiznessEvent> SecurityMenuBiznessEvents { get; } = new List<SecurityMenuBiznessEvent>();
}
