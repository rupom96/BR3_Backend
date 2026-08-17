using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityMenuAudit")]
public partial class SecurityMenuAudit
{
    [Key]
    public long SecurityMenuAuditId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string VersionNo { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string ActionType { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? DataStatus { get; set; }

    public long? LinkedMenu { get; set; }

    public long SecurityMenuId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal MenuNumber { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string Caption { get; set; } = null!;

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? FormRootId { get; set; }

    public double Serial { get; set; }

    [StringLength(50)]
    public string? Path { get; set; }

    public long ModuleId { get; set; }

    public long? BiznessEventId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("SecurityMenuAudits")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("ModuleId")]
    [InverseProperty("SecurityMenuAudits")]
    public virtual SecurityModule Module { get; set; } = null!;

    [ForeignKey("SecurityMenuId")]
    [InverseProperty("SecurityMenuAudits")]
    public virtual SecurityMenu SecurityMenu { get; set; } = null!;
}
