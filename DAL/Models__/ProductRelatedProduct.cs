using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_RelatedProduct")]
public partial class ProductRelatedProduct
{
    [Key]
    public long ProductRelatedProductId { get; set; }

    public long ProductId { get; set; }

    public long RelatedProductId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductRelatedProducts")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductRelatedProductProducts")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("RelatedProductId")]
    [InverseProperty("ProductRelatedProductRelatedProducts")]
    public virtual Product RelatedProduct { get; set; } = null!;
}
