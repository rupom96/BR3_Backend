using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BankExpense")]
public partial class BankExpense
{
    [Key]
    public long BankExpenseId { get; set; }

    public long BankId { get; set; }

    [Column("LCOpeningCost")]
    public double? LcopeningCost { get; set; }

    public double? UrgentOpeningCharge { get; set; }

    public double? CommissionPercentage { get; set; }

    public double? TelexCharge { get; set; }

    [Column("DHLCharge")]
    public double? Dhlcharge { get; set; }

    public double? Swift { get; set; }

    [Column("VATPercentage")]
    public double? Vatpercentage { get; set; }

    public double? ReinbursementCharge { get; set; }

    public double? AddConfirmationCharge { get; set; }

    public double? Courrier { get; set; }

    [Column("FCC")]
    public double? Fcc { get; set; }

    public double? Stamp { get; set; }

    public double? Others { get; set; }

    [Column("BLCInterest")]
    public double? Blcinterest { get; set; }

    [Column("LIMInterest")]
    public double? Liminterest { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("BankExpenses")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BankExpenses")]
    public virtual Company Company { get; set; } = null!;
}
