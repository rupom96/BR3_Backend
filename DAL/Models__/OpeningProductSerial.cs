using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("OpeningProductSerial")]
public partial class OpeningProductSerial
{
    [Key]
    public Guid OpeningProductSerialId { get; set; }

    public long ProductId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    public long StockType { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "date")]
    public DateTime OpentingDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    /// <summary>
    /// Purchase=P,Import=I,SalesReturn=R,Adjustment=A,Transfer=T
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string StockInType { get; set; } = null!;

    [StringLength(32)]
    [Unicode(false)]
    public string PurchaseId { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("OpeningProductSerials")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("OpeningProductSerials")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("OpeningProductSerials")]
    public virtual Product Product { get; set; } = null!;
}
