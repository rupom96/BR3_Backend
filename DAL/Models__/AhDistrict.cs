using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Ah_District")]
public partial class AhDistrict
{
    [Key]
    public long AhDistrictId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public long AhDivisionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("AhDivisionId")]
    [InverseProperty("AhDistricts")]
    public virtual AhDivision AhDivision { get; set; } = null!;

    [InverseProperty("AhDistrict")]
    public virtual ICollection<AhSubDistrict> AhSubDistricts { get; } = new List<AhSubDistrict>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("AhDistricts")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
