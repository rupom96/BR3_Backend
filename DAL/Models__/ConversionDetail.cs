using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConversionDetail")]
[Index("ConversionId", "ProductId", "Quantity", Name = "NonClusteredIndex-20150524-163917")]
[Index("ProductId", Name = "NonClusteredIndex-20150728-122542")]
[Index("ConversionId", Name = "NonClusteredIndex-20150819-152255")]
[Index("ConversionId", "ProductId", Name = "NonClusteredIndex-20150827-113705")]
public partial class ConversionDetail
{
    [Key]
    public long ConversionDetailId { get; set; }

    public long ConversionId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double Quantity { get; set; }

    public double Cost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ConversionProductType { get; set; } = null!;

    [ForeignKey("ConversionId")]
    [InverseProperty("ConversionDetails")]
    public virtual Conversion Conversion { get; set; } = null!;

    [InverseProperty("ConversionDetail")]
    public virtual ICollection<ConversionDetailSerial> ConversionDetailSerials { get; } = new List<ConversionDetailSerial>();

    [ForeignKey("ProductId")]
    [InverseProperty("ConversionDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ConversionDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
