using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Campaign")]
public partial class Campaign
{
    [Key]
    public long CampaignId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    public long CampaignTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CampaignStatus { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? VenuName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? VenuAddress { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDate { get; set; }

    public long? CancelledBy { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [InverseProperty("Campaign")]
    public virtual ICollection<CampaignDetail> CampaignDetails { get; } = new List<CampaignDetail>();

    [InverseProperty("Campaign")]
    public virtual ICollection<CampaignMedium> CampaignMedia { get; } = new List<CampaignMedium>();

    [InverseProperty("Campaign")]
    public virtual ICollection<CampaignProduct> CampaignProducts { get; } = new List<CampaignProduct>();

    [ForeignKey("CampaignTypeId")]
    [InverseProperty("Campaigns")]
    public virtual CampaignType CampaignType { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("Campaigns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Campaigns")]
    public virtual Location Location { get; set; } = null!;
}
