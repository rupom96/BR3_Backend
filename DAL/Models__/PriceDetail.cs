using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PriceDetail")]
[Index("PriceId", Name = "NonClusteredIndex-20150502-034013")]
[Index("PriceId", "CurrencyRate", Name = "NonClusteredIndex-20150505-171459")]
[Index("PriceDetailId", "PriceId", Name = "NonClusteredIndex-20150531-135406")]
[Index("PriceId", "UpperRange", "LowerRange", Name = "NonClusteredIndex-20150617-201519")]
public partial class PriceDetail
{
    [Key]
    public long PriceDetailId { get; set; }

    public long PriceId { get; set; }

    public int UpperRange { get; set; }

    public int LowerRange { get; set; }

    public double Price { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PriceId")]
    [InverseProperty("PriceDetails")]
    public virtual Price PriceNavigation { get; set; } = null!;
}
