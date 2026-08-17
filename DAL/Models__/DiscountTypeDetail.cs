using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DiscountTypeDetail")]
public partial class DiscountTypeDetail
{
    [Key]
    public long DiscountTypeDetailId { get; set; }

    public long DiscountTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string ModuleName { get; set; } = null!;

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("DiscountTypeDetails")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("DiscountTypeDetails")]
    public virtual DiscountType DiscountType { get; set; } = null!;
}
