using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanOrderDetailSerial")]
public partial class ChallanOrderDetailSerial
{
    [Key]
    public long ChallanOrderDetailSerialId { get; set; }

    public long ChallanOrderDetailId { get; set; }

    public long ChallanOrderId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("ChallanOrderId")]
    [InverseProperty("ChallanOrderDetailSerials")]
    public virtual ChallanOrder ChallanOrder { get; set; } = null!;

    [ForeignKey("ChallanOrderDetailId")]
    [InverseProperty("ChallanOrderDetailSerials")]
    public virtual ChallanOrderDetail ChallanOrderDetail { get; set; } = null!;
}
