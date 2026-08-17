using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PriceTypeDetail")]
public partial class PriceTypeDetail
{
    [Key]
    public long PriceTypeDetailId { get; set; }

    public long PriceTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string ModuleName { get; set; } = null!;

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PriceTypeDetails")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("PriceTypeId")]
    [InverseProperty("PriceTypeDetails")]
    public virtual PriceType PriceType { get; set; } = null!;
}
