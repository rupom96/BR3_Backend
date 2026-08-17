using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TAXIncreaseDecreaseTransaction")]
public partial class TaxincreaseDecreaseTransaction
{
    [Key]
    [Column("TAXIncreaseDecreaseTransactionId")]
    public long TaxincreaseDecreaseTransactionId { get; set; }

    [Column(TypeName = "date")]
    public DateTime MonthYr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string IncreaseDecrease { get; set; } = null!;

    public double Amount { get; set; }

    [Column("TAXIncreaseDecreaseTypeId")]
    public long TaxincreaseDecreaseTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("TaxincreaseDecreaseTransactions")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("TaxincreaseDecreaseTypeId")]
    [InverseProperty("TaxincreaseDecreaseTransactions")]
    public virtual TaxincreaseDecreaseType TaxincreaseDecreaseType { get; set; } = null!;
}
