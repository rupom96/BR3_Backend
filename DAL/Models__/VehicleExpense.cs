using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class VehicleExpense
{
    [Key]
    public long VehicleExpensesId { get; set; }

    public long? AccountsId { get; set; }

    public double? Amount { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    public long? VehicleId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? Date { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("VehicleExpenses")]
    public virtual Account? Accounts { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("VehicleExpenseApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleExpenseEnteredByNavigations")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }
}
