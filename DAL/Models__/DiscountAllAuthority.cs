using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Discount_AllAuthority")]
public partial class DiscountAllAuthority
{
    [Key]
    public long DiscountAllAuthorityId { get; set; }

    public long DiscountTypeId { get; set; }

    public bool IsDateSpecified { get; set; }

    [Column(TypeName = "date")]
    public DateTime? DateFrom { get; set; }

    [Column(TypeName = "date")]
    public DateTime? DateTo { get; set; }

    public bool AllUser { get; set; }

    public bool AllCustomer { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("DiscountAllAuthorities")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("DiscountAllAuthorities")]
    public virtual DiscountType DiscountType { get; set; } = null!;
}
