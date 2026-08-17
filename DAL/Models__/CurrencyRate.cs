using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CurrencyRate")]
public partial class CurrencyRate
{
    [Key]
    public long CurrencyRateId { get; set; }

    public double SecondarytoPrimary { get; set; }

    public double PrimarytoSecondary { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CurrencyRates")]
    public virtual Company Company { get; set; } = null!;
}
