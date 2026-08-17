using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleGroup")]
public partial class VehicleGroup
{
    [Key]
    public long VehicleGroupId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VehicleGroups")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleGroups")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("VehicleGroup")]
    public virtual ICollection<VehicleInformation> VehicleInformations { get; } = new List<VehicleInformation>();
}
