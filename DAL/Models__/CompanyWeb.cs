using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Company_Web")]
public partial class CompanyWeb
{
    [Key]
    public long CompanyWebId { get; set; }

    public long CompanyId { get; set; }

    public long? PriceTypeId { get; set; }

    public long? DiscountTypeId { get; set; }

    public long? LocationId { get; set; }

    public long? BuyerGroupId { get; set; }

    public long? EmployeeId { get; set; }

    public long? SecurityUserId { get; set; }

    public long? BiznessEventTypeId { get; set; }

    public long? ProjectId { get; set; }

    [Column("SMTPHost")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Smtphost { get; set; }

    [Column("SMTPPort")]
    public int? Smtpport { get; set; }

    [Column("SMTPUserName")]
    [StringLength(50)]
    [Unicode(false)]
    public string? SmtpuserName { get; set; }

    [Column("SMTPPassword")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Smtppassword { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("CompanyWebs")]
    public virtual BiznessEventType? BiznessEventType { get; set; }

    [ForeignKey("BuyerGroupId")]
    [InverseProperty("CompanyWebs")]
    public virtual BuyerGroup? BuyerGroup { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CompanyWebs")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("CompanyWebs")]
    public virtual DiscountType? DiscountType { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("CompanyWebs")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("CompanyWebs")]
    public virtual Location? Location { get; set; }

    [ForeignKey("PriceTypeId")]
    [InverseProperty("CompanyWebs")]
    public virtual PriceType? PriceType { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("CompanyWebs")]
    public virtual Project? Project { get; set; }

    [ForeignKey("SecurityUserId")]
    [InverseProperty("CompanyWebs")]
    public virtual SecurityUser? SecurityUser { get; set; }
}
