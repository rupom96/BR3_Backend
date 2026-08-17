using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityActivity_UserBGPM")]
public partial class SecurityActivityUserBgpm
{
    [Key]
    [Column("SecuirtyActivityUserBGPMId")]
    public long SecuirtyActivityUserBgpmid { get; set; }

    public long? UserId { get; set; }

    public long? BuyerId { get; set; }

    public long? PaymentModeId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("SecurityActivityUserBgpms")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityActivityUserBgpms")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("SecurityActivityUserBgpms")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PaymentModeId")]
    [InverseProperty("SecurityActivityUserBgpms")]
    public virtual PaymentMode? PaymentMode { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SecurityActivityUserBgpms")]
    public virtual SecurityUser? User { get; set; }
}
