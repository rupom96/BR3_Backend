using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CurrentStockDetail")]
[Index("SerialNo", "CurrentStockDetailtId", "CurrentStockId", Name = "Ind2", IsUnique = true)]
[Index("CurrentStockId", Name = "Index4")]
public partial class CurrentStockDetail
{
    [Key]
    public Guid CurrentStockDetailtId { get; set; }

    public Guid CurrentStockId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? RefNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AditionalSerialNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LotNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BatchNo { get; set; }

    [ForeignKey("CurrentStockId")]
    [InverseProperty("CurrentStockDetails")]
    public virtual CurrentStock CurrentStock { get; set; } = null!;
}
