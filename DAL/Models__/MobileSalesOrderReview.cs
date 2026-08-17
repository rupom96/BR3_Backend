using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Mobile_SalesOrderReview")]
public partial class MobileSalesOrderReview
{
    [Key]
    [Column("Mobile_SalesOrderReviewId")]
    public long MobileSalesOrderReviewId { get; set; }

    public Guid SalesOrderId { get; set; }

    public int NoOfStars { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Note { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileSalesOrderReviews")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("MobileSalesOrderReviews")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("MobileSalesOrderReviews")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
