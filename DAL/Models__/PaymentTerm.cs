using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PaymentTerm")]
public partial class PaymentTerm
{
    [Key]
    public long PaymentTermId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PaymentTerms")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("PaymentTerms")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("PaymentTerm")]
    public virtual ICollection<IndentDistributor> IndentDistributors { get; } = new List<IndentDistributor>();
}
