using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TransferOrderDetail")]
public partial class TransferOrderDetail
{
    [Key]
    public long TransferOrderDetailId { get; set; }

    public long TransferOrderId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public long UnitTypeId { get; set; }

    public double Price { get; set; }

    public double Cost { get; set; }

    public long? RequsitionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("TransferOrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("RequsitionId")]
    [InverseProperty("TransferOrderDetails")]
    public virtual ProcurementRequisition? Requsition { get; set; }

    [ForeignKey("TransferOrderId")]
    [InverseProperty("TransferOrderDetails")]
    public virtual TransferOrder TransferOrder { get; set; } = null!;

    [InverseProperty("TransferOrderDetail")]
    public virtual ICollection<TransferOrderDetailSerial> TransferOrderDetailSerials { get; } = new List<TransferOrderDetailSerial>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("TransferOrderDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
