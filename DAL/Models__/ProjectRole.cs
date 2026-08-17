using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_Role")]
public partial class ProjectRole
{
    [Key]
    public long ProjectRoleId { get; set; }

    public long RoleId { get; set; }

    [StringLength(50)]
    public string RoleName { get; set; } = null!;

    public long? UnitId { get; set; }

    public double? Cost { get; set; }

    [Column("OTCost")]
    public double? Otcost { get; set; }

    public double? CurrencyRate { get; set; }

    public long? DepartmentId { get; set; }

    public long? LevelId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProjectRoles")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("ProjectRoles")]
    public virtual Department? Department { get; set; }

    [ForeignKey("LevelId")]
    [InverseProperty("ProjectRoles")]
    public virtual Level? Level { get; set; }

    [InverseProperty("Role")]
    public virtual ICollection<ProjectTaskResource> ProjectTaskResources { get; } = new List<ProjectTaskResource>();
}
