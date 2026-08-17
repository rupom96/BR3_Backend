using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityActivity_UserBuyerBE")]
public partial class SecurityActivityUserBuyerBe
{
    [Key]
    [Column("SeccurityActivity_UserBuyerBEId")]
    public long SeccurityActivityUserBuyerBeid { get; set; }

    public long? UserId { get; set; }

    public long? BuyerId { get; set; }

    public long? BiznessEventId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("SecurityActivityUserBuyerBes")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("SecurityActivityUserBuyerBes")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityActivityUserBuyerBes")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("SecurityActivityUserBuyerBes")]
    public virtual SecurityUser? User { get; set; }
}
