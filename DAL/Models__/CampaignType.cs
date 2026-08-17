using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CampaignType")]
public partial class CampaignType
{
    [Key]
    public long CampaignTypeId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Keywords { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [InverseProperty("CampaignType")]
    public virtual ICollection<CampaignTypeDetail> CampaignTypeDetails { get; } = new List<CampaignTypeDetail>();

    [InverseProperty("CampaignType")]
    public virtual ICollection<Campaign> Campaigns { get; } = new List<Campaign>();

    [ForeignKey("CompanyId")]
    [InverseProperty("CampaignTypes")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CampaignTypes")]
    public virtual Location Location { get; set; } = null!;
}
