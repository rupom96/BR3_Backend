using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BiznessEvent_ActionUser")]
public partial class BiznessEventActionUser
{
    [Key]
    public long BiznessEventActionUserId { get; set; }

    public long? BiznessEventId { get; set; }

    public long? ActionId { get; set; }

    public long? UserId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? AllowedDayPositive { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? AllowedDayNegative { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("BiznessEventActionUsers")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("BiznessEventActionUsers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("BiznessEventActionUsers")]
    public virtual SecurityUser? User { get; set; }
}
