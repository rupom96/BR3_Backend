using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanReturnDetailSerial")]
public partial class ChallanReturnDetailSerial
{
    [Key]
    public long ChallanReturnDetailSerialId { get; set; }

    public long ChallanReturnDetailId { get; set; }

    public long ChallanReturnId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? AditionalSerialNo { get; set; }

    [ForeignKey("ChallanReturnId")]
    [InverseProperty("ChallanReturnDetailSerials")]
    public virtual ChallanReturn ChallanReturn { get; set; } = null!;

    [ForeignKey("ChallanReturnDetailId")]
    [InverseProperty("ChallanReturnDetailSerials")]
    public virtual ChallanReturnDetail ChallanReturnDetail { get; set; } = null!;
}
