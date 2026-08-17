using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseReturnDetail")]
[Index("PurchaseReturnDetailId", "LpurchaseId", "ProductId", "Quantiy", Name = "NonClusteredIndex-20150531-135529")]
[Index("PurchaseReturnId", "ProductId", Name = "NonClusteredIndex-20150531-135541")]
public partial class PurchaseReturnDetail
{
    [Key]
    public long PurchaseReturnDetailId { get; set; }

    public long PurchaseReturnId { get; set; }

    [Column("LPurchaseId")]
    public Guid? LpurchaseId { get; set; }

    public long ProductId { get; set; }

    public double Quantiy { get; set; }

    public double Price { get; set; }

    public long UnitTypeId { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("PurchaseReturnDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("LpurchaseId")]
    [InverseProperty("PurchaseReturnDetails")]
    public virtual LpurchaseIn? Lpurchase { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("PurchaseReturnDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("PurchaseReturnId")]
    [InverseProperty("PurchaseReturnDetails")]
    public virtual PurchaseReturn PurchaseReturn { get; set; } = null!;

    [InverseProperty("PurchaseReturnDetail")]
    public virtual ICollection<PurchaseReturnDetailSerial> PurchaseReturnDetailSerials { get; } = new List<PurchaseReturnDetailSerial>();

    [InverseProperty("PurchaseReturnDetail")]
    public virtual ICollection<PurchaseReturnDetailTax> PurchaseReturnDetailTaxes { get; } = new List<PurchaseReturnDetailTax>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PurchaseReturnDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
