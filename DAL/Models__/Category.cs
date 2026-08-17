using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Category")]
[Index("CategoryId", "GroupId", "Code", "Name", "CompanyId", Name = "NonClusteredIndex-20150531-132521")]
[Index("Code", "Name", Name = "NonClusteredIndex-20150531-132532")]
public partial class Category
{
    [Key]
    public long CategoryId { get; set; }

    public long GroupId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long CompanyId { get; set; }

    public long? CategoryManagerId { get; set; }

    [ForeignKey("CategoryManagerId")]
    [InverseProperty("Categories")]
    public virtual Employee? CategoryManager { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Categories")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("GroupId")]
    [InverseProperty("Categories")]
    public virtual ProductGroup Group { get; set; } = null!;

    [InverseProperty("ProductCategory")]
    public virtual ICollection<PpmPdtComb3> PpmPdtComb3s { get; } = new List<PpmPdtComb3>();

    [InverseProperty("ProductCategory")]
    public virtual ICollection<PpmPdtComb4> PpmPdtComb4s { get; } = new List<PpmPdtComb4>();

    [InverseProperty("ProductCategory")]
    public virtual ICollection<ProductCategoryAttachment> ProductCategoryAttachments { get; } = new List<ProductCategoryAttachment>();

    [InverseProperty("Category")]
    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
