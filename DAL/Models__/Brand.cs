using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Brand")]
public partial class Brand
{
    [Key]
    public long BrandId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long CompanyId { get; set; }

    public long? BrandManagerId { get; set; }

    public long EnteredBy { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ManufacturerCode { get; set; }

    [ForeignKey("BrandManagerId")]
    [InverseProperty("Brands")]
    public virtual Employee? BrandManager { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Brands")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("Brands")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("ProductBrand")]
    public virtual ICollection<PpmPdtComb2> PpmPdtComb2s { get; } = new List<PpmPdtComb2>();

    [InverseProperty("ProductBrand")]
    public virtual ICollection<PpmPdtComb3> PpmPdtComb3s { get; } = new List<PpmPdtComb3>();

    [InverseProperty("Brand")]
    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
