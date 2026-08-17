using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesReturnDetail")]
[Index("SalesReturnId", "SalesOrderId", "ProductId", "UnitTypeId", Name = "NonClusteredIndex-20150531-140352")]
[Index("SalesOrderId", Name = "NonClusteredIndex-20150824-130054")]
[Index("SalesReturnId", Name = "NonClusteredIndex-20150824-130606")]
public partial class SalesReturnDetail
{
    [Key]
    public long SalesReturnDetailId { get; set; }

    public long SalesReturnId { get; set; }

    public Guid SalesOrderId { get; set; }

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

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("SalesReturnDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("SalesReturnDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesReturnDetails")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;

    [ForeignKey("SalesReturnId")]
    [InverseProperty("SalesReturnDetails")]
    public virtual SalesReturn SalesReturn { get; set; } = null!;

    [InverseProperty("SalesReturnDetail")]
    public virtual ICollection<SalesReturnDetailSerial> SalesReturnDetailSerials { get; } = new List<SalesReturnDetailSerial>();

    [InverseProperty("SalesReturnDetail")]
    public virtual ICollection<SalesReturnDetailTax> SalesReturnDetailTaxes { get; } = new List<SalesReturnDetailTax>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("SalesReturnDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
