using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductTaxVM_HSCode")]
[Index("Hscode", Name = "UK_ProductTaxVM_HSCode_HSCode", IsUnique = true)]
public partial class ProductTaxVmHscode
{
    [Key]
    [Column("ProductTaxVM_HSCodeId")]
    public long ProductTaxVmHscodeId { get; set; }

    [Column("HSCode")]
    [StringLength(50)]
    [Unicode(false)]
    public string Hscode { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? ItemDescription { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ItemDescriptionDetail { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("ProductTaxVmHscodes")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [InverseProperty("ProductTaxVmHscode")]
    public virtual ICollection<ProductTaxVm> ProductTaxVms { get; } = new List<ProductTaxVm>();
}
