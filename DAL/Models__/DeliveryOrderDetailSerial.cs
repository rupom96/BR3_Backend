using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DeliveryOrderDetailSerial")]
public partial class DeliveryOrderDetailSerial
{
    [Key]
    public long DeliveryOrderDetailSerialId { get; set; }

    public long DeliveryOrderDetailId { get; set; }

    public long DeliveryOrderId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [ForeignKey("DeliveryOrderId")]
    [InverseProperty("DeliveryOrderDetailSerials")]
    public virtual DeliveryOrder DeliveryOrder { get; set; } = null!;

    [ForeignKey("DeliveryOrderDetailId")]
    [InverseProperty("DeliveryOrderDetailSerials")]
    public virtual DeliveryOrderDetail DeliveryOrderDetail { get; set; } = null!;
}
