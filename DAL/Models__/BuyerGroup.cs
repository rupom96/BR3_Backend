using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerGroup")]
[Index("Code", Name = "bcode")]
public partial class BuyerGroup
{
    [Key]
    public long BuyerGroupId { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public bool DistributionSales { get; set; }

    public bool RetailSales { get; set; }

    [Column("POS")]
    public bool Pos { get; set; }

    public bool Corporate { get; set; }

    public bool QuickSales { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [InverseProperty("BuyerGroup")]
    public virtual ICollection<BuyerSubGroup> BuyerSubGroups { get; } = new List<BuyerSubGroup>();

    [InverseProperty("Group")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [InverseProperty("BuyerGroup")]
    public virtual ICollection<CampaignTypeDetail> CampaignTypeDetails { get; } = new List<CampaignTypeDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerGroups")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("BuyerGroup")]
    public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

    [InverseProperty("BuyerGroup")]
    public virtual ICollection<MobileCustomerGroupPointsLevel> MobileCustomerGroupPointsLevels { get; } = new List<MobileCustomerGroupPointsLevel>();

    [InverseProperty("BuyerGroup")]
    public virtual ICollection<PpmPackageDetailBuyerGroupGrade> PpmPackageDetailBuyerGroupGrades { get; } = new List<PpmPackageDetailBuyerGroupGrade>();
}
