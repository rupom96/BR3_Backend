using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VisitPlanExecution")]
public partial class VisitPlanExecution
{
    [Key]
    public long VisitPlanId { get; set; }

    public long EmployeeId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? CustomerStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VisitDate { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? Plan { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? Execution { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("VisitPlanExecutionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("VisitPlanExecutions")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("VisitPlanExecutionCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VisitPlanExecutions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("VisitPlanExecutions")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("VisitPlanExecutionEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("VisitPlan")]
    public virtual ICollection<VisitExecutionDetail> VisitExecutionDetails { get; } = new List<VisitExecutionDetail>();
}
