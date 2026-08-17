using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerDelivery")]
[Index("Date", "Approved", "Buyerid", Name = "CDL")]
[Index("CustomerDeliveryNo", Name = "CDL1")]
[Index("Date", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150531-134406")]
public partial class CustomerDelivery
{
    [Key]
    public long CustomerDeliveryId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string CustomerDeliveryNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long DeliveryBy { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? DeliveryChallanNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long Buyerid { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public double CurrencyRate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CustomerDeliveryApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("Buyerid")]
    [InverseProperty("CustomerDeliveries")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("CustomerDeliveryCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CustomerDeliveries")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("PreviousDelivery")]
    public virtual ICollection<ComplainReceivedDetail> ComplainReceivedDetails { get; } = new List<ComplainReceivedDetail>();

    [InverseProperty("CustomerDelivery")]
    public virtual ICollection<CustomerDeliveryDetail> CustomerDeliveryDetails { get; } = new List<CustomerDeliveryDetail>();

    [ForeignKey("DeliveryBy")]
    [InverseProperty("CustomerDeliveryDeliveryByNavigations")]
    public virtual SecurityUser DeliveryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CustomerDeliveries")]
    public virtual Location Location { get; set; } = null!;
}
