using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_CreditManagementPG")]
[Index("BuyerCreditManagementPgid", "BuyerId", Name = "Ind7")]
public partial class BuyerCreditManagementPg
{
    [Key]
    [Column("BuyerCreditManagementPGId")]
    public long BuyerCreditManagementPgid { get; set; }

    public long BuyerId { get; set; }

    public long ProductGroupId { get; set; }

    public double? CreditDaysAllowed { get; set; }

    public double? CreditDaysAllowedSlack { get; set; }

    public double? MaxCreditApplicablePercentage { get; set; }

    public double? MaxCreditApplicablePercentageSlack { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BillingCycleDay { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerCreditManagementPgs")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerCreditManagementPgs")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("BuyerCreditManagementPgs")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
