using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConditionalLimit")]
[Index("ConditionalLimitId", "Date", "LimitRequestedBy", "Complete", "BuyerId", "CompanyId", Name = "NonClusteredIndex-20150505-195540")]
[Index("ConditionalLimitId", "BuyerId", "Date", Name = "NonClusteredIndex-20150531-133805")]
public partial class ConditionalLimit
{
    [Key]
    public long ConditionalLimitId { get; set; }

    public long BuyerId { get; set; }

    public double ExistingLimit { get; set; }

    public double Change { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExpDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Reason { get; set; }

    public long LimitChangedBy { get; set; }

    public long? LimitRequestedBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Complete { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ConditionalLimits")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("ConditionalLimits")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LimitChangedBy")]
    [InverseProperty("ConditionalLimits")]
    public virtual SecurityUser LimitChangedByNavigation { get; set; } = null!;

    [ForeignKey("LimitRequestedBy")]
    [InverseProperty("ConditionalLimits")]
    public virtual Employee? LimitRequestedByNavigation { get; set; }
}
