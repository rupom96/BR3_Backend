using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CampaignMedium")]
public partial class CampaignMedium
{
    [Key]
    public long CampaignMediumId { get; set; }

    public long CampaignId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [ForeignKey("CampaignId")]
    [InverseProperty("CampaignMedia")]
    public virtual Campaign Campaign { get; set; } = null!;
}
