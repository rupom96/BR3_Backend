using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductGroup")]
public partial class ProductGroup
{
    [Key]
    public long ProductGroupId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public double? CreditNoteAllowedDays { get; set; }

    public double? SalesReturnAllowedDays { get; set; }

    public long CompanyId { get; set; }

    public long? GroupManagerId { get; set; }

    public long EntryBy { get; set; }

    public double? MaxRequisitionCost { get; set; }

    [Unicode(false)]
    public string? SpecificationParam { get; set; }

    [InverseProperty("ProductGroup")]
    public virtual ICollection<BuyerCreditManagementPg> BuyerCreditManagementPgs { get; } = new List<BuyerCreditManagementPg>();

    [InverseProperty("Group")]
    public virtual ICollection<Category> Categories { get; } = new List<Category>();

    [ForeignKey("CompanyId")]
    [InverseProperty("ProductGroups")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("ProductGroup")]
    public virtual ICollection<CustomDuty> CustomDuties { get; } = new List<CustomDuty>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<DiscountProductGroupBuyer> DiscountProductGroupBuyers { get; } = new List<DiscountProductGroupBuyer>();

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductGroups")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("GroupManagerId")]
    [InverseProperty("ProductGroups")]
    public virtual Employee? GroupManager { get; set; }

    [InverseProperty("ProductGroup")]
    public virtual ICollection<PpmPdtComb1> PpmPdtComb1s { get; } = new List<PpmPdtComb1>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<PpmPdtComb2> PpmPdtComb2s { get; } = new List<PpmPdtComb2>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<PpmPdtComb3> PpmPdtComb3s { get; } = new List<PpmPdtComb3>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<PpmPdtComb4> PpmPdtComb4s { get; } = new List<PpmPdtComb4>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<PriceProductGroupBuyer> PriceProductGroupBuyers { get; } = new List<PriceProductGroupBuyer>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<Problem> Problems { get; } = new List<Problem>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<ProductGroupAttachment> ProductGroupAttachments { get; } = new List<ProductGroupAttachment>();

    [InverseProperty("Group")]
    public virtual ICollection<ProductGroupTax> ProductGroupTaxes { get; } = new List<ProductGroupTax>();

    [InverseProperty("Group")]
    public virtual ICollection<Product> Products { get; } = new List<Product>();

    [InverseProperty("ProductGroup")]
    public virtual ICollection<SecurityActivityUserProductGroup> SecurityActivityUserProductGroups { get; } = new List<SecurityActivityUserProductGroup>();
}
