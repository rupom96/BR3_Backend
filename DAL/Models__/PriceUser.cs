using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Price_User")]
[Index("PriceTypeId", "UserId", "CompanyId", Name = "NonClusteredIndex-20150505-171515")]
[Index("UserId", Name = "NonClusteredIndex-20150505-171529")]
public partial class PriceUser
{
    [Key]
    public long PriceUserId { get; set; }

    public long PriceTypeId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PriceUsers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("PriceTypeId")]
    [InverseProperty("PriceUsers")]
    public virtual PriceType PriceType { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("PriceUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
