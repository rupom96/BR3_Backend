using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesReturnDetailSerial")]
[Index("SalesReturnDetailSerialId", "SalesReturnDetailId", "SerialNo", "ExpiryDate", Name = "NonClusteredIndex-20150531-140411")]
[Index("SerialNo", Name = "NonClusteredIndex-20150531-140423")]
[Index("SalesReturnId", Name = "NonClusteredIndex-20150824-130621")]
public partial class SalesReturnDetailSerial
{
    [Key]
    public long SalesReturnDetailSerialId { get; set; }

    public long SalesReturnDetailId { get; set; }

    public long SalesReturnId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    [ForeignKey("SalesReturnId")]
    [InverseProperty("SalesReturnDetailSerials")]
    public virtual SalesReturn SalesReturn { get; set; } = null!;

    [ForeignKey("SalesReturnDetailId")]
    [InverseProperty("SalesReturnDetailSerials")]
    public virtual SalesReturnDetail SalesReturnDetail { get; set; } = null!;
}
