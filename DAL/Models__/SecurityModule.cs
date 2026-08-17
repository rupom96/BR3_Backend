using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityModule")]
public partial class SecurityModule
{
    [Key]
    public long SecuirtyModuleId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public double Serial { get; set; }

    [StringLength(100)]
    public string Caption { get; set; } = null!;

    public long? NumberStartsWith { get; set; }

    [InverseProperty("Module")]
    public virtual ICollection<SecurityMenuAudit> SecurityMenuAudits { get; } = new List<SecurityMenuAudit>();

    [InverseProperty("Module")]
    public virtual ICollection<SecurityMenu> SecurityMenus { get; } = new List<SecurityMenu>();

    [InverseProperty("Module")]
    public virtual ICollection<Template> Templates { get; } = new List<Template>();
}
