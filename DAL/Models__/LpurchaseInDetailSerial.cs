using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LpurchaseInDetailSerial")]
[Index("SerialNo", Name = "Ind")]
[Index("LpurchaseInId", "SerialNo", Name = "Ind2")]
[Index("LpurchaseInDetailId", "LpurchaseInId", "SerialNo", Name = "LLC")]
public partial class LpurchaseInDetailSerial
{
    [Key]
    [Column("LPurchaseInDetailSerialId")]
    public Guid LpurchaseInDetailSerialId { get; set; }

    [Column("LPurchaseInDetailId")]
    public Guid LpurchaseInDetailId { get; set; }

    [Column("LPurchaseInId")]
    public Guid LpurchaseInId { get; set; }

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

    [ForeignKey("LpurchaseInId")]
    [InverseProperty("LpurchaseInDetailSerials")]
    public virtual LpurchaseIn LpurchaseIn { get; set; } = null!;

    [ForeignKey("LpurchaseInDetailId")]
    [InverseProperty("LpurchaseInDetailSerials")]
    public virtual LpurchaseInDetail LpurchaseInDetail { get; set; } = null!;
}
