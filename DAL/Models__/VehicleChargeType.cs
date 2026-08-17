using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleChargeType")]
public partial class VehicleChargeType
{
    [Key]
    public long VehicleChargeTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    public long? CompanyId { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VehicleChargeTypes")]
    public virtual Company? Company { get; set; }

    [InverseProperty("ChargeType")]
    public virtual ICollection<VehicleRenewableCharge> VehicleRenewableCharges { get; } = new List<VehicleRenewableCharge>();
}
