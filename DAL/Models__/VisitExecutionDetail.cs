using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class VisitExecutionDetail
{
    [Key]
    public long VisitExecutionDetailId { get; set; }

    public long VisitPlanId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ModeOfTransport { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ArrivalTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FinishTime { get; set; }

    public double? VisitCostTotal { get; set; }

    public double? OrderAmount { get; set; }

    public double? CollectedAmount { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Description { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? VisitFrom { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? VisitTo { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("VisitExecutionDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("VisitExecutionDetail")]
    public virtual ICollection<VisitConvenceDetail> VisitConvenceDetails { get; } = new List<VisitConvenceDetail>();

    [ForeignKey("VisitPlanId")]
    [InverseProperty("VisitExecutionDetails")]
    public virtual VisitPlanExecution VisitPlan { get; set; } = null!;
}
