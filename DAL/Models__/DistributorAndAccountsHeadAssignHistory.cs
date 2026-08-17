using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DistributorAndAccountsHeadAssignHistory")]
public partial class DistributorAndAccountsHeadAssignHistory
{
    [Key]
    public long Id { get; set; }

    public long EmployeeId { get; set; }

    public long BuyerId { get; set; }

    public long? AccountsId { get; set; }

    public double? MonthlySalary { get; set; }

    public double? SalesCommPecentage { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EffectiveFrom { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("DistributorAndAccountsHeadAssignHistories")]
    public virtual Account? Accounts { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("DistributorAndAccountsHeadAssignHistories")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("DistributorAndAccountsHeadAssignHistories")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("DistributorAndAccountsHeadAssignHistories")]
    public virtual Employee Employee { get; set; } = null!;
}
