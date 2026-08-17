using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Discount_User")]
public partial class DiscountUser
{
    [Key]
    public long DiscountUserId { get; set; }

    public long DiscountTypeId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("DiscountUsers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("DiscountUsers")]
    public virtual DiscountType DiscountType { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("DiscountUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
