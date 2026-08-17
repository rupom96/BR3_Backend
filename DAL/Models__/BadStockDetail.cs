using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BadStockDetail")]
public partial class BadStockDetail
{
    [Key]
    public Guid BadStockDetailId { get; set; }

    public Guid BadStockId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RefNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerailNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    [ForeignKey("BadStockId")]
    [InverseProperty("BadStockDetails")]
    public virtual BadStock BadStock { get; set; } = null!;
}
