using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Ah_SubDistrict")]
public partial class AhSubDistrict
{
    [Key]
    public long AhSubDistrictId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public long AhDistrictId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [InverseProperty("SubDistrict")]
    public virtual ICollection<AhArea> AhAreas { get; } = new List<AhArea>();

    [ForeignKey("AhDistrictId")]
    [InverseProperty("AhSubDistricts")]
    public virtual AhDistrict AhDistrict { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("AhSubDistricts")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
