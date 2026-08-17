using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleFareChart")]
public partial class VehicleFareChart
{
    [Key]
    public long VehicleFareChartId { get; set; }

    public long? LocationFrom { get; set; }

    public long? LocationTo { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? FareBasedOn { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Distrance { get; set; }

    public long? DistanceUnitId { get; set; }

    public long? WeightUnitId { get; set; }

    public double? Fare { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? RunningCondition { get; set; }

    public double? FuelConsumption { get; set; }

    public long? FuelConsumptionUnitId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("DistanceUnitId")]
    [InverseProperty("VehicleFareChartDistanceUnits")]
    public virtual UnitType? DistanceUnit { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleFareCharts")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("FuelConsumptionUnitId")]
    [InverseProperty("VehicleFareChartFuelConsumptionUnits")]
    public virtual UnitType? FuelConsumptionUnit { get; set; }

    [ForeignKey("LocationFrom")]
    [InverseProperty("VehicleFareChartLocationFromNavigations")]
    public virtual Area? LocationFromNavigation { get; set; }

    [ForeignKey("LocationTo")]
    [InverseProperty("VehicleFareChartLocationToNavigations")]
    public virtual Area? LocationToNavigation { get; set; }

    [ForeignKey("WeightUnitId")]
    [InverseProperty("VehicleFareChartWeightUnits")]
    public virtual UnitType? WeightUnit { get; set; }
}
