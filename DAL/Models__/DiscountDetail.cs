using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DiscountDetail")]
public partial class DiscountDetail
{
    [Key]
    public long DiscountDetailId { get; set; }

    public long DiscountId { get; set; }

    public int UpperRange { get; set; }

    public int LowerRange { get; set; }

    public double Discount { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("DiscountId")]
    [InverseProperty("DiscountDetails")]
    public virtual Discount DiscountNavigation { get; set; } = null!;
}
