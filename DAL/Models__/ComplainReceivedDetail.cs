using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ComplainReceivedDetail")]
[Index("ComplainReceivedId", "Delivered", Name = "CD")]
[Index("SerialNo", Name = "NonClusteredIndex-20150531-133730")]
[Index("Delivered", "ProductId", "SalesOrderId", "ComplainReceivedId", Name = "_dta_index_ComplainReceivedDetail_20_1442104178__K8_K4_K3_K2_5")]
[Index("SalesOrderId", "ProductId", "BuyerId", Name = "cmpd1")]
public partial class ComplainReceivedDetail
{
    [Key]
    public long ComplainReceivedDetailId { get; set; }

    public long ComplainReceivedId { get; set; }

    public Guid? SalesOrderId { get; set; }

    public long ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    public double Price { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Fixed { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Delivered { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? GoneForTesting { get; set; }

    public long? TestingBy { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? TestingRemarks { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TestingResult { get; set; }

    public long? BuyerId { get; set; }

    public double? SoldPrice { get; set; }

    public double? MarketPrice { get; set; }

    public long? PreviousDeliveryId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ComplainReceivedDetails")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("ComplainReceivedId")]
    [InverseProperty("ComplainReceivedDetails")]
    public virtual ComplainReceived ComplainReceived { get; set; } = null!;

    [InverseProperty("ComplainReceivedDetail")]
    public virtual ICollection<ComplainReceivedDetailProblem> ComplainReceivedDetailProblems { get; } = new List<ComplainReceivedDetailProblem>();

    [ForeignKey("PreviousDeliveryId")]
    [InverseProperty("ComplainReceivedDetails")]
    public virtual CustomerDelivery? PreviousDelivery { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ComplainReceivedDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("TestingBy")]
    [InverseProperty("ComplainReceivedDetails")]
    public virtual SecurityUser? TestingByNavigation { get; set; }
}
