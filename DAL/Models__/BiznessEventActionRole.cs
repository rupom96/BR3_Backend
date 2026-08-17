using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BiznessEvent_ActionRole")]
public partial class BiznessEventActionRole
{
    [Key]
    public long BiznessEventActionRoleId { get; set; }

    public long? BiznessEventId { get; set; }

    public long? ActionId { get; set; }

    public long? LevelId { get; set; }

    public long? DepartmentId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? AllowedDayPositive { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? AllowedDayNegative { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("BiznessEventActionRoles")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("BiznessEventActionRoles")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("BiznessEventActionRoles")]
    public virtual Department? Department { get; set; }

    [ForeignKey("LevelId")]
    [InverseProperty("BiznessEventActionRoles")]
    public virtual Level? Level { get; set; }
}
