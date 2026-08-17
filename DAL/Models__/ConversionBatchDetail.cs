using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConversionBatchDetail")]
[Index("ConversionBatchDetailId", "ConversionBatchId", "Quantity", Name = "NonClusteredIndex-20150531-133902")]
[Index("ConversionBatchId", Name = "NonClusteredIndex-20150818-145917")]
public partial class ConversionBatchDetail
{
    [Key]
    public long ConversionBatchDetailId { get; set; }

    public long ConversionBatchId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double Quantity { get; set; }

    /// <summary>
    /// From=F, To=T and Wastage=W
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ConversionProductType { get; set; } = null!;

    [ForeignKey("ConversionBatchId")]
    [InverseProperty("ConversionBatchDetails")]
    public virtual ConversionBatch ConversionBatch { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ConversionBatchDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ConversionBatchDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
