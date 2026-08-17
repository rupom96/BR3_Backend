using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FinancialSubActivity")]
public partial class FinancialSubActivity
{
    [Key]
    public long FinancialSubActivityId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Name { get; set; }

    public long? FinancialActivityId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [InverseProperty("FinancialSubActivity")]
    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    [ForeignKey("EntryBy")]
    [InverseProperty("FinancialSubActivities")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("FinancialActivityId")]
    [InverseProperty("FinancialSubActivities")]
    public virtual FinancialActivity? FinancialActivity { get; set; }
}
