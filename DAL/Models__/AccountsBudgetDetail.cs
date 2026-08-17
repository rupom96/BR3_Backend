using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AccountsBudgetDetail")]
public partial class AccountsBudgetDetail
{
    [Key]
    public long BudgetDetailId { get; set; }

    public long BudgetId { get; set; }

    public long AccountHeadId { get; set; }

    public double? BudgetAmount { get; set; }

    [ForeignKey("AccountHeadId")]
    [InverseProperty("AccountsBudgetDetails")]
    public virtual Account AccountHead { get; set; } = null!;

    [ForeignKey("BudgetId")]
    [InverseProperty("AccountsBudgetDetails")]
    public virtual AccountsBudget Budget { get; set; } = null!;
}
