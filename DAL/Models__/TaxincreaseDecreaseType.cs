using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TAXIncreaseDecreaseType")]
public partial class TaxincreaseDecreaseType
{
    [Key]
    [Column("TAXIncreaseDecreaseTypeId")]
    public long TaxincreaseDecreaseTypeId { get; set; }

    [StringLength(70)]
    public string Name { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? IncreaseDecrease { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("TaxincreaseDecreaseTypes")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("TaxincreaseDecreaseType")]
    public virtual ICollection<TaxincreaseDecreaseTransaction> TaxincreaseDecreaseTransactions { get; } = new List<TaxincreaseDecreaseTransaction>();
}
