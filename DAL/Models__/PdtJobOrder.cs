using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PDT_JobOrder")]
public partial class PdtJobOrder
{
    [Key]
    public Guid JobOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string JobOrderNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? JobDescription { get; set; }

    public long? JobOrderTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChainId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? JobOrderDeadline { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Settled { get; set; }

    public long SecurityUser { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PdtJobOrderApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("PdtJobOrderCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PdtJobOrders")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("PdtJobOrders")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("SecurityUser")]
    [InverseProperty("PdtJobOrderSecurityUserNavigations")]
    public virtual SecurityUser SecurityUserNavigation { get; set; } = null!;
}
