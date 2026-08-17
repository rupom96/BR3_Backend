using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("GRNDetail")]
public partial class Grndetail
{
    [Key]
    [Column("GRNDetailId")]
    public long GrndetailId { get; set; }

    [Column("GRId")]
    public long Grid { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public double Cost { get; set; }

    public double NetCost { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? DiscountAmount { get; set; }

    public double? DiscountPercentage { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("Grid")]
    [InverseProperty("Grndetails")]
    public virtual Grn Gr { get; set; } = null!;

    [InverseProperty("Grndetail")]
    public virtual ICollection<GrndetailSerial> GrndetailSerials { get; } = new List<GrndetailSerial>();

    [ForeignKey("LocationId")]
    [InverseProperty("Grndetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("Grndetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("Grndetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
