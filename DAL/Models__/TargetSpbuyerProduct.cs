using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Target_SPBuyerProduct")]
public partial class TargetSpbuyerProduct
{
    [Key]
    [Column("TargetSPBuyerProductId")]
    public long TargetSpbuyerProductId { get; set; }

    public long EmployeeId { get; set; }

    public long BuyerId { get; set; }

    public long ProductId { get; set; }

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

    [ForeignKey("BuyerId")]
    [InverseProperty("TargetSpbuyerProducts")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("TargetSpbuyerProducts")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("TargetSpbuyerProducts")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("TargetSpbuyerProducts")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("TargetSpbuyerProducts")]
    public virtual Product Product { get; set; } = null!;
}
