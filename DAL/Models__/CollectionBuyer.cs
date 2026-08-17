using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Collection_Buyer")]
public partial class CollectionBuyer
{
    [Key]
    [Column("Collection_BuyerId")]
    public long CollectionBuyerId { get; set; }

    public Guid CollectionId { get; set; }

    public long BuyerId { get; set; }

    public double? Amount { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CollectionBuyers")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CollectionId")]
    [InverseProperty("CollectionBuyers")]
    public virtual Collection Collection { get; set; } = null!;
}
