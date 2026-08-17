using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductReview")]
public partial class ProductReview
{
    [Key]
    public long ProductReviewId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long ProductId { get; set; }

    public long BuyerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string InvoiceNo { get; set; } = null!;

    public int NoOfStars { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Note { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ProductReviews")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductReviews")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("ProductReviews")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
