using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseReturnDetailSerial")]
[Index("PurchaseReturnDetailSerialId", "PurchaseReturnDetailId", "PurchaseReturnId", "SerialNo", Name = "NonClusteredIndex-20150531-135553")]
[Index("PurchaseReturnDetailSerialId", "PurchaseReturnDetailId", Name = "NonClusteredIndex-20150531-135604")]
public partial class PurchaseReturnDetailSerial
{
    [Key]
    public long PurchaseReturnDetailSerialId { get; set; }

    public long PurchaseReturnDetailId { get; set; }

    public long PurchaseReturnId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SerialNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    [ForeignKey("PurchaseReturnId")]
    [InverseProperty("PurchaseReturnDetailSerials")]
    public virtual PurchaseReturn PurchaseReturn { get; set; } = null!;

    [ForeignKey("PurchaseReturnDetailId")]
    [InverseProperty("PurchaseReturnDetailSerials")]
    public virtual PurchaseReturnDetail PurchaseReturnDetail { get; set; } = null!;
}
