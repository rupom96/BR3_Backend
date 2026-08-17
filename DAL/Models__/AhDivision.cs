using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Ah_Division")]
public partial class AhDivision
{
    [Key]
    public long AhDivisionId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [InverseProperty("AhDivision")]
    public virtual ICollection<AhDistrict> AhDistricts { get; } = new List<AhDistrict>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("AhDivisions")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
