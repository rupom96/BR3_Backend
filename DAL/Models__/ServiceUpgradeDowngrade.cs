using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ServiceUpgradeDowngrade")]
public partial class ServiceUpgradeDowngrade
{
    [Key]
    public long ServiceUpgradeDowngradeId { get; set; }

    [Column("CRM_BuyerSurveyDetailId")]
    public long? CrmBuyerSurveyDetailId { get; set; }

    public long? ProductId { get; set; }

    public double? RequiredAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ServiceStatus { get; set; }

    [Column("MRCType")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mrctype { get; set; }

    [Column("MRCAmount")]
    public double? Mrcamount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StatusChangeDate { get; set; }

    public long? CompanyId { get; set; }

    public long? LocationId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ServiceUpgradeDowngrades")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ServiceUpgradeDowngrades")]
    public virtual Company? Company { get; set; }

    [ForeignKey("CrmBuyerSurveyDetailId")]
    [InverseProperty("ServiceUpgradeDowngrades")]
    public virtual CrmBuyerSurveyDetail? CrmBuyerSurveyDetail { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("ServiceUpgradeDowngrades")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ServiceUpgradeDowngrades")]
    public virtual Product? Product { get; set; }
}
