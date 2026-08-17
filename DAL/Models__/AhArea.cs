using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Ah_Area")]
public partial class AhArea
{
    [Key]
    public long AhAreaId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public long SubDistrictId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [InverseProperty("AhArea")]
    public virtual ICollection<AhLandMark> AhLandMarks { get; } = new List<AhLandMark>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("AhAreas")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("SubDistrictId")]
    [InverseProperty("AhAreas")]
    public virtual AhSubDistrict SubDistrict { get; set; } = null!;
}
