using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_TaskOHExe")]
public partial class ProjectTaskOhexe
{
    [Key]
    [Column("ProjectTaskOHExeId")]
    public long ProjectTaskOhexeId { get; set; }

    public long ProjectTaskId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    public long AccountsId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfVoucher { get; set; }

    public double ActualValue { get; set; }

    public Guid? VoucherId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryTime { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("ProjectTaskOhexes")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("ProjectTaskOhexes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectTaskOhexes")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectTaskOhexes")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;
}
