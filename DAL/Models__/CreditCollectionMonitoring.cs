using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CreditCollectionMonitoring")]
public partial class CreditCollectionMonitoring
{
    [Key]
    public long CreditCollectionMonitoringId { get; set; }

    public long BuyerId { get; set; }

    public long? ConditionalCreditLimitRequisitionDetailId { get; set; }

    public Guid? SalesOrderId { get; set; }

    public long? ResponsibleEmployeeId { get; set; }

    public double AmountToBePaid { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Comment { get; set; }

    public bool? Closed { get; set; }

    public long? ClosedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ClosingDateTime { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    public long? PaymentModeId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CreditCollectionMonitorings")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("ClosedBy")]
    [InverseProperty("CreditCollectionMonitoringClosedByNavigations")]
    public virtual SecurityUser? ClosedByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CreditCollectionMonitorings")]
    public virtual Company? Company { get; set; }

    [ForeignKey("ConditionalCreditLimitRequisitionDetailId")]
    [InverseProperty("CreditCollectionMonitorings")]
    public virtual ConditionalCreditLimitRequisitionDetail? ConditionalCreditLimitRequisitionDetail { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("CreditCollectionMonitoringEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("PaymentModeId")]
    [InverseProperty("CreditCollectionMonitorings")]
    public virtual PaymentMode? PaymentMode { get; set; }

    [ForeignKey("ResponsibleEmployeeId")]
    [InverseProperty("CreditCollectionMonitorings")]
    public virtual Employee? ResponsibleEmployee { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("CreditCollectionMonitorings")]
    public virtual SalesOrder? SalesOrder { get; set; }
}
