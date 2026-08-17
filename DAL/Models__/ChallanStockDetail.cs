using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanStockDetail")]
public partial class ChallanStockDetail
{
    [Key]
    public long ChallanStockDetailId { get; set; }

    public long ChallanStockId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [ForeignKey("ChallanStockId")]
    [InverseProperty("ChallanStockDetails")]
    public virtual ChallanStock ChallanStock { get; set; } = null!;
}
