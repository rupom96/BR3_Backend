using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerMonthlyBalance")]
public partial class BuyerMonthlyBalance
{
    [Key]
    public long BuyerMonthlyBalanceId { get; set; }

    public long BuyerId { get; set; }

    [Column(TypeName = "date")]
    public DateTime BalanceDate { get; set; }

    public double Amount { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerMonthlyBalances")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerMonthlyBalances")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerMonthlyBalances")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
