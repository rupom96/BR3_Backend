using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_TaskOH")]
public partial class ProjectTaskOh
{
    [Key]
    [Column("ProjectTaskOHId")]
    public long ProjectTaskOhid { get; set; }

    public long ProjectTaskId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    public long AccountsId { get; set; }

    public double? Cost { get; set; }

    public double? CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LatestPossibleTime { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ProductOwnership { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("ProjectTaskOhs")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectTaskOhs")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectTaskOhs")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;
}
