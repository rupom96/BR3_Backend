using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ImportInDetailSerial")]
[Index("ImportInDetailId", "ImportInId", "SerialNo", Name = "IIS")]
[Index("SerialNo", Name = "Ind")]
[Index("ImportInId", "SerialNo", Name = "Ind1")]
public partial class ImportInDetailSerial
{
    [Key]
    public Guid ImportInDetailSerialId { get; set; }

    public Guid ImportInDetailId { get; set; }

    public Guid ImportInId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LotNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BatchNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpiryDate { get; set; }

    [ForeignKey("ImportInId")]
    [InverseProperty("ImportInDetailSerials")]
    public virtual ImportIn ImportIn { get; set; } = null!;

    [ForeignKey("ImportInDetailId")]
    [InverseProperty("ImportInDetailSerials")]
    public virtual ImportInDetail ImportInDetail { get; set; } = null!;
}
