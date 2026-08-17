using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TransferOrderDetailSerial")]
public partial class TransferOrderDetailSerial
{
    [Key]
    public long TransferOrderDetailSerialId { get; set; }

    public long TransferOrderDetailId { get; set; }

    public long TrasferOrderId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("TransferOrderDetailId")]
    [InverseProperty("TransferOrderDetailSerials")]
    public virtual TransferOrderDetail TransferOrderDetail { get; set; } = null!;

    [ForeignKey("TrasferOrderId")]
    [InverseProperty("TransferOrderDetailSerials")]
    public virtual TransferOrder TrasferOrder { get; set; } = null!;
}
