using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Ah_LandMark")]
public partial class AhLandMark
{
    [Key]
    public long AhLandMarkId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public long AhAreaId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("AhAreaId")]
    [InverseProperty("AhLandMarks")]
    public virtual AhArea AhArea { get; set; } = null!;

    [InverseProperty("AhLandMark")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("AhLandMarks")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("BuyerLandMark")]
    public virtual ICollection<PpmPackageDetailBuyerArea> PpmPackageDetailBuyerAreas { get; } = new List<PpmPackageDetailBuyerArea>();
}
