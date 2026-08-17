using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CampaignTypeDetail")]
public partial class CampaignTypeDetail
{
    [Key]
    public long CampaignTypeDetailId { get; set; }

    public long CampaignTypeId { get; set; }

    public long BuyerGroupId { get; set; }

    [ForeignKey("BuyerGroupId")]
    [InverseProperty("CampaignTypeDetails")]
    public virtual BuyerGroup BuyerGroup { get; set; } = null!;

    [ForeignKey("CampaignTypeId")]
    [InverseProperty("CampaignTypeDetails")]
    public virtual CampaignType CampaignType { get; set; } = null!;
}
