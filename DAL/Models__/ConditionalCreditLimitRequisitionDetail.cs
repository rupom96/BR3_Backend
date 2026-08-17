using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConditionalCreditLimitRequisitionDetail")]
public partial class ConditionalCreditLimitRequisitionDetail
{
    [Key]
    public long ConditionalCreditLimitRequisitionDetailId { get; set; }

    public long ConditionalCreditLimitRequisitionId { get; set; }

    public long BuyerId { get; set; }

    public double RequestedLimitChange { get; set; }

    public double ExistingLimit { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Purpose { get; set; }

    public Guid? LinkedSalesOrder { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? CommentFromApprover { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpiryDate { get; set; }

    public bool Approved { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ConditionalCreditLimitRequisitionDetails")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("ConditionalCreditLimitRequisitionId")]
    [InverseProperty("ConditionalCreditLimitRequisitionDetails")]
    public virtual ConditionalCreditLimitRequisition ConditionalCreditLimitRequisition { get; set; } = null!;

    [InverseProperty("ConditionalCreditLimitRequisitionDetail")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitorings { get; } = new List<CreditCollectionMonitoring>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("ConditionalCreditLimitRequisitionDetails")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LinkedSalesOrder")]
    [InverseProperty("ConditionalCreditLimitRequisitionDetails")]
    public virtual SalesOrder? LinkedSalesOrderNavigation { get; set; }
}
