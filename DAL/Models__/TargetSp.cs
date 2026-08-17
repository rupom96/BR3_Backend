using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Target_SP")]
public partial class TargetSp
{
    [Key]
    [Column("TargetSPId")]
    public long TargetSpid { get; set; }

    public long EmployeeId { get; set; }

    public int Year { get; set; }

    public int Month { get; set; }

    public double Amount { get; set; }

    public double Quantity { get; set; }

    public double? SecondarySalesAmount { get; set; }

    public double? SecondarySalesQuantity { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TargetSps")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("TargetSps")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("TargetSps")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
