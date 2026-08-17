using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("GRNDetailSerial")]
public partial class GrndetailSerial
{
    [Key]
    [Column("GRNDetailSerialId")]
    public long GrndetailSerialId { get; set; }

    [Column("GRNDetailId")]
    public long GrndetailId { get; set; }

    [Column("GRId")]
    public long Grid { get; set; }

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

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LotNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BatchNo { get; set; }

    [ForeignKey("Grid")]
    [InverseProperty("GrndetailSerials")]
    public virtual Grn Gr { get; set; } = null!;

    [ForeignKey("GrndetailId")]
    [InverseProperty("GrndetailSerials")]
    public virtual Grndetail Grndetail { get; set; } = null!;
}
