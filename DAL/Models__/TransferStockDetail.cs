using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TransferStockDetail")]
public partial class TransferStockDetail
{
    [Key]
    public Guid TransferStockDetailId { get; set; }

    public Guid TransferStockId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AditionalSerialNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    [ForeignKey("TransferStockId")]
    [InverseProperty("TransferStockDetails")]
    public virtual TransferStock TransferStock { get; set; } = null!;
}
