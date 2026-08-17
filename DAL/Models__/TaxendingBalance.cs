using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TAXEndingBalance")]
public partial class TaxendingBalance
{
    [Key]
    [Column("TAXEndingBalanceId")]
    public long TaxendingBalanceId { get; set; }

    [Column(TypeName = "date")]
    public DateTime MonthYear { get; set; }

    public long CompanyId { get; set; }

    public double? Amount { get; set; }

    public long? TaxId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TaxendingBalances")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("TaxendingBalances")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("TaxId")]
    [InverseProperty("TaxendingBalances")]
    public virtual Tax? Tax { get; set; }
}
