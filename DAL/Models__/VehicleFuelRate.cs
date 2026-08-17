using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleFuelRate")]
public partial class VehicleFuelRate
{
    [Key]
    public long VehicleFuelRateId { get; set; }

    public double? Amount { get; set; }

    public long? UnitId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfLastUpdate { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? FuelType { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VehicleFuelRates")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleFuelRates")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("UnitId")]
    [InverseProperty("VehicleFuelRates")]
    public virtual UnitType? Unit { get; set; }
}
