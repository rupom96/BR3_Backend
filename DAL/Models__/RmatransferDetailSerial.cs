using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMATransferDetailSerial")]
[Index("RmatransferDetailSerialId", "RmatransferDetailId", "SerialNo", Name = "NonClusteredIndex-20150531-140044")]
[Index("RmatransferDetailSerialId", "RmatransferDetailId", "SerialNo", Name = "NonClusteredIndex-20150531-140110")]
public partial class RmatransferDetailSerial
{
    [Key]
    [Column("RMATransferDetailSerialId")]
    public Guid RmatransferDetailSerialId { get; set; }

    [Column("RMATransferDetailId")]
    public Guid RmatransferDetailId { get; set; }

    public long ProductId { get; set; }

    public double? Cost { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [MaxLength(50)]
    public byte[]? AdditionalSerialNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    public long? UnitTypeId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("RmatransferDetailSerials")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("RmatransferDetailId")]
    [InverseProperty("RmatransferDetailSerials")]
    public virtual RmatransferDetail RmatransferDetail { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("RmatransferDetailSerials")]
    public virtual UnitType? UnitType { get; set; }
}
