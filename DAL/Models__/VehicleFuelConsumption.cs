using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleFuelConsumption")]
public partial class VehicleFuelConsumption
{
    [Key]
    public long VehicleFuelConsumptionId { get; set; }

    public long? VehicleId { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? RunningCodition { get; set; }

    public double? Mileage { get; set; }

    public long? Unit1Id { get; set; }

    public long? Unit2Id { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfLastUpdate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleFuelConsumptions")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("Unit1Id")]
    [InverseProperty("VehicleFuelConsumptionUnit1s")]
    public virtual UnitType? Unit1 { get; set; }

    [ForeignKey("Unit2Id")]
    [InverseProperty("VehicleFuelConsumptionUnit2s")]
    public virtual UnitType? Unit2 { get; set; }

    [ForeignKey("VehicleId")]
    [InverseProperty("VehicleFuelConsumptions")]
    public virtual VehicleInformation? Vehicle { get; set; }
}
