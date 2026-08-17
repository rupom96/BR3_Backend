using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ImportInDetail")]
[Index("ImportInId", Name = "NonClusteredIndex-20150222-161032")]
[Index("ImportInId", "ProductId", Name = "NonClusteredIndex-20150222-161039")]
[Index("ImportInDetailId", "ImportInId", "LocationId", Name = "NonClusteredIndex-20150505-172047")]
[Index("ImportInId", "LocationId", "UnitTypeId", Name = "NonClusteredIndex-20150505-172104")]
[Index("ProductId", Name = "NonClusteredIndex-20150616-213025")]
public partial class ImportInDetail
{
    [Key]
    public Guid ImportInDetailId { get; set; }

    public Guid ImportInId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public long LocationId { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? NonCostableQuantity { get; set; }

    [ForeignKey("ImportInId")]
    [InverseProperty("ImportInDetails")]
    public virtual ImportIn ImportIn { get; set; } = null!;

    [InverseProperty("ImportInDetail")]
    public virtual ICollection<ImportInDetailSerial> ImportInDetailSerials { get; } = new List<ImportInDetailSerial>();

    [ForeignKey("LocationId")]
    [InverseProperty("ImportInDetails")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ImportInDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ImportInDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
