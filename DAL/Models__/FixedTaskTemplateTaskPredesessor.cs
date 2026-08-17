using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedTaskTemplateTaskPredesessor")]
public partial class FixedTaskTemplateTaskPredesessor
{
    [Key]
    public long FixedTaskTemplateTaskPredesessorId { get; set; }

    public long ProjectTaskId { get; set; }

    public long PredecessorId { get; set; }

    public long? CompanyId { get; set; }

    public long FixedTaskTemplateId { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? PredecessorType { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedTaskTemplateTaskPredesessors")]
    public virtual Company? Company { get; set; }

    [ForeignKey("FixedTaskTemplateId")]
    [InverseProperty("FixedTaskTemplateTaskPredesessors")]
    public virtual FixedTaskTemplate FixedTaskTemplate { get; set; } = null!;

    [ForeignKey("PredecessorId")]
    [InverseProperty("FixedTaskTemplateTaskPredesessorPredecessors")]
    public virtual FixedTaskTemplateTask Predecessor { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("FixedTaskTemplateTaskPredesessorProjectTasks")]
    public virtual FixedTaskTemplateTask ProjectTask { get; set; } = null!;
}
