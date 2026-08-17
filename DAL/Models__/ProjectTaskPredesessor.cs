using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_TaskPredesessor")]
public partial class ProjectTaskPredesessor
{
    [Key]
    public long ProjectTaskPredecessorId { get; set; }

    public long ProjectTaskId { get; set; }

    public long PredecessorId { get; set; }

    public long? CompanyId { get; set; }

    public long ProjectId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? PredecessorType { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProjectTaskPredesessors")]
    public virtual Company? Company { get; set; }

    [ForeignKey("PredecessorId")]
    [InverseProperty("ProjectTaskPredesessorPredecessors")]
    public virtual ProjectTask Predecessor { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("ProjectTaskPredesessors")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectTaskPredesessors")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectTaskPredesessorProjectTasks")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;
}
