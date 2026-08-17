using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReplacedProductInDetail")]
[Index("SerialNo", Name = "Ind")]
[Index("NewSerialNo", Name = "Ind1")]
public partial class ReplacedProductInDetail
{
    [Key]
    public long ReplacedProductInDetailId { get; set; }

    public long ReplacedProductInId { get; set; }

    public long ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    public long ReplacementOutId { get; set; }

    public long? NewProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? NewSerialNo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DelivedToCustomer { get; set; }

    public long SupplierId { get; set; }

    public double? Adjustment { get; set; }

    public double CurrentCost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfentry { get; set; }

    [Column("RMAAdjustmentID")]
    public Guid? RmaadjustmentId { get; set; }

    [ForeignKey("NewProductId")]
    [InverseProperty("ReplacedProductInDetailNewProducts")]
    public virtual Product? NewProduct { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ReplacedProductInDetailProducts")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ReplacedProductInId")]
    [InverseProperty("ReplacedProductInDetails")]
    public virtual ReplacedProductIn ReplacedProductIn { get; set; } = null!;

    [ForeignKey("ReplacementOutId")]
    [InverseProperty("ReplacedProductInDetails")]
    public virtual ReplacementOut ReplacementOut { get; set; } = null!;

    [ForeignKey("SupplierId")]
    [InverseProperty("ReplacedProductInDetails")]
    public virtual Supplier Supplier { get; set; } = null!;
}
