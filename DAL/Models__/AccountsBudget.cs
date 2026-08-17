using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AccountsBudget")]
public partial class AccountsBudget
{
    [Key]
    public long BudgetId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateTo { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    public long CompanyId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [InverseProperty("Budget")]
    public virtual ICollection<AccountsBudgetDetail> AccountsBudgetDetails { get; } = new List<AccountsBudgetDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("AccountsBudgets")]
    public virtual Company Company { get; set; } = null!;
}
