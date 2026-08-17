using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConditionalCreditLimitRequisition")]
public partial class ConditionalCreditLimitRequisition
{
    [Key]
    public long ConditionalCreditLimitRequisitionId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string ConditionalCreditLimitRequisitionNo { get; set; } = null!;

    public long RequestedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public bool Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDateTime { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ConditionalCreditLimitRequisitionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ConditionalCreditLimitRequisitions")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("ConditionalCreditLimitRequisition")]
    public virtual ICollection<ConditionalCreditLimitRequisitionDetail> ConditionalCreditLimitRequisitionDetails { get; } = new List<ConditionalCreditLimitRequisitionDetail>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("ConditionalCreditLimitRequisitionEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ConditionalCreditLimitRequisitions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("RequestedBy")]
    [InverseProperty("ConditionalCreditLimitRequisitions")]
    public virtual Employee RequestedByNavigation { get; set; } = null!;
}
