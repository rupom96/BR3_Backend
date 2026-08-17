using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerInsuranceHistory")]
public partial class CustomerInsuranceHistory
{
    [Key]
    public long CustomerInsuranceHistoryId { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? InsuranceId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    public double? Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CustomerInsuranceHistories")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CustomerInsuranceHistories")]
    public virtual Company Company { get; set; } = null!;
}
