using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CampaignProduct")]
public partial class CampaignProduct
{
    [Key]
    public long CampaignProductId { get; set; }

    public long CampaignId { get; set; }

    public long ProductId { get; set; }

    [ForeignKey("CampaignId")]
    [InverseProperty("CampaignProducts")]
    public virtual Campaign Campaign { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CampaignProducts")]
    public virtual Product Product { get; set; } = null!;
}
