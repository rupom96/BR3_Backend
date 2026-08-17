using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerDeliveryDetail")]
[Index("CustomerDeliveryId", "ComplainId", "ProductId", "NewProductId", "Buyerid", Name = "CDD")]
[Index("SerialNo", Name = "Ind")]
[Index("NewSerialNo", Name = "Ind1")]
[Index("Buyerid", "ComplainId", Name = "ghyth")]
[Index("ComplainId", "ProductId", "SerialNo", Name = "ghytu")]
[Index("ProductId", Name = "new21")]
public partial class CustomerDeliveryDetail
{
    [Key]
    public long CustomerDeliveryDetailId { get; set; }

    public long CustomerDeliveryId { get; set; }

    public long ComplainId { get; set; }

    public long ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    public long? NewProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? NewSerialNo { get; set; }

    public double Adjustment { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ReplacementType { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfentry { get; set; }

    public long? Buyerid { get; set; }

    [Column("RMAAdjustmentID")]
    public Guid? RmaadjustmentId { get; set; }

    public double Cost { get; set; }

    public double CurrencyRate { get; set; }

    [ForeignKey("Buyerid")]
    [InverseProperty("CustomerDeliveryDetails")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("ComplainId")]
    [InverseProperty("CustomerDeliveryDetails")]
    public virtual ComplainReceived Complain { get; set; } = null!;

    [ForeignKey("CustomerDeliveryId")]
    [InverseProperty("CustomerDeliveryDetails")]
    public virtual CustomerDelivery CustomerDelivery { get; set; } = null!;

    [ForeignKey("NewProductId")]
    [InverseProperty("CustomerDeliveryDetailNewProducts")]
    public virtual Product? NewProduct { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("CustomerDeliveryDetailProducts")]
    public virtual Product Product { get; set; } = null!;
}
