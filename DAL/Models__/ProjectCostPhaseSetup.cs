using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_CostPhaseSetup")]
public partial class ProjectCostPhaseSetup
{
    [Key]
    public long ProjectCostPhaseSetupId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public long? CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProjectCostPhaseSetups")]
    public virtual Company? Company { get; set; }
}
