using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductTaxVM")]
public partial class ProductTaxVm
{
    [Key]
    [Column("ProductTaxVMId")]
    public long ProductTaxVmid { get; set; }

    [Column("HSCode")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Hscode { get; set; }

    public long? BiznessEventId { get; set; }

    public long? TaxId { get; set; }

    [Column("ProductTaxVM_HSCodeId")]
    public long? ProductTaxVmHscodeId { get; set; }

    [Column("TaxAP")]
    [StringLength(1)]
    [Unicode(false)]
    public string? TaxAp { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Rate { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Quantity { get; set; }

    public bool? Rebatable { get; set; }

    [StringLength(250)]
    public string? Formula { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Impact { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Exempted { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("ProductTaxVms")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProductTaxVms")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("ProductTaxVms")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("ProductTaxVmHscodeId")]
    [InverseProperty("ProductTaxVms")]
    public virtual ProductTaxVmHscode? ProductTaxVmHscode { get; set; }

    [ForeignKey("TaxId")]
    [InverseProperty("ProductTaxVms")]
    public virtual Tax? Tax { get; set; }
}
