using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DailyLedger")]
[Index("DailyLedgerId", "Date", "AccountsId", "BalanceAmount", "BalanceType", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150531-134523")]
[Index("BalanceAmount", "BalanceType", "LocationId", Name = "NonClusteredIndex-20150531-134548")]
[Index("AccountsId", "Date", Name = "NonClusteredIndex-20150707-145909")]
public partial class DailyLedger
{
    [Key]
    public long DailyLedgerId { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime Date { get; set; }

    public long AccountsId { get; set; }

    public double BalanceAmount { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string BalanceType { get; set; } = null!;

    public long CompanyId { get; set; }

    public double CurrencyRate { get; set; }

    public long LocationId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("DailyLedgers")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("DailyLedgers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("DailyLedgers")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("DailyLedgers")]
    public virtual Location Location { get; set; } = null!;
}
