using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanReturnDetail")]
public partial class ChallanReturnDetail
{
    [Key]
    public long ChallanReturnDetailId { get; set; }

    public long ChallanReturnId { get; set; }

    public Guid? SalesOrderDetailId { get; set; }

    public long? ChallanOrderDetailId { get; set; }

    public long ProductId { get; set; }

    public double Quantiy { get; set; }

    public double Price { get; set; }

    public long UnitTypeId { get; set; }

    public double CurrencyRate { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("ChallanReturnId")]
    [InverseProperty("ChallanReturnDetails")]
    public virtual ChallanReturn ChallanReturn { get; set; } = null!;

    [InverseProperty("ChallanReturnDetail")]
    public virtual ICollection<ChallanReturnDetailSerial> ChallanReturnDetailSerials { get; } = new List<ChallanReturnDetailSerial>();

    [ForeignKey("LocationId")]
    [InverseProperty("ChallanReturnDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ChallanReturnDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("ChallanReturnDetails")]
    public virtual SalesOrderDetail? SalesOrderDetail { get; set; }

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ChallanReturnDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
