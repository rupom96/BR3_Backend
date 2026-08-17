using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Mobile_CustomerGroupPointsLevel")]
public partial class MobileCustomerGroupPointsLevel
{
    [Key]
    public long CustomerGroupPointsLevelId { get; set; }

    public long BuyerGroupId { get; set; }

    public double PointUpTo { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerGroupId")]
    [InverseProperty("MobileCustomerGroupPointsLevels")]
    public virtual BuyerGroup BuyerGroup { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileCustomerGroupPointsLevels")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("MobileCustomerGroupPointsLevels")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
