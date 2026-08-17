using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Price_AllAuthority")]
[Index("PriceTypeId", Name = "5er")]
[Index("PriceTypeId", "AllUser", "AllCustomer", "CompanyId", "DateOfEntry", Name = "p1")]
public partial class PriceAllAuthority
{
    [Key]
    public long PriceAllAuthorityId { get; set; }

    public long PriceTypeId { get; set; }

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
    [InverseProperty("PriceAllAuthorities")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("PriceTypeId")]
    [InverseProperty("PriceAllAuthorities")]
    public virtual PriceType PriceType { get; set; } = null!;
}
