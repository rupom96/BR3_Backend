using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleType")]
public partial class VehicleType
{
    [Key]
    public long VehicleTypeId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Name { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VehicleTypes")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleTypes")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("VehicleType")]
    public virtual ICollection<VehicleInformation> VehicleInformations { get; } = new List<VehicleInformation>();
}
