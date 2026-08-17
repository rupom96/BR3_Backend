using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class ConditionalCreditDay
{
    [Key]
    public long ConditionalCreditDaysId { get; set; }

    public long BuyerId { get; set; }

    public double ExistingCreditDays { get; set; }

    public double Change { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExpDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Reason { get; set; }

    public long CreditDaysChangedBy { get; set; }

    public long? ProposedBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Complete { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ConditionalCreditDays")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CreditDaysChangedBy")]
    [InverseProperty("ConditionalCreditDays")]
    public virtual SecurityUser CreditDaysChangedByNavigation { get; set; } = null!;

    [ForeignKey("ProposedBy")]
    [InverseProperty("ConditionalCreditDays")]
    public virtual Employee? ProposedByNavigation { get; set; }
}
