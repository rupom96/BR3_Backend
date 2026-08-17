using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Target_Buyer")]
public partial class TargetBuyer
{
    [Key]
    public long TargetBuyerId { get; set; }

    public long BuyerId { get; set; }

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
    [InverseProperty("TargetBuyers")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("TargetBuyers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("TargetBuyers")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
