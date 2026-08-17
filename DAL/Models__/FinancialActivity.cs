using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FinancialActivity")]
public partial class FinancialActivity
{
    [Key]
    public long FinancialActivityId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column(TypeName = "date")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("FinancialActivities")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("FinancialActivity")]
    public virtual ICollection<FinancialSubActivity> FinancialSubActivities { get; } = new List<FinancialSubActivity>();
}
