using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupplierMonthlyBalance")]
public partial class SupplierMonthlyBalance
{
    [Key]
    public long SupplierMonthlyBalanceId { get; set; }

    public long SupplierId { get; set; }

    [Column(TypeName = "date")]
    public DateTime BalanceDate { get; set; }

    public double Amount { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SupplierMonthlyBalances")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SupplierMonthlyBalances")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SupplierId")]
    [InverseProperty("SupplierMonthlyBalances")]
    public virtual Supplier Supplier { get; set; } = null!;
}
