using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerInsurance")]
public partial class CustomerInsurance
{
    [Key]
    public long CustomerInsuranceId { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? InsuranceId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    public double? Amount { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CustomerInsurances")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CustomerInsurances")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("CustomerInsurances")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
