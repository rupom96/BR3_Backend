using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Area")]
[Index("AreaId", "Name", "DistrictId", "CompanyId", Name = "Ind")]
public partial class Area
{
    [Key]
    public long AreaId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long DistrictId { get; set; }

    public long? Incharge { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    public long CompanyId { get; set; }

    [InverseProperty("Area")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Areas")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DistrictId")]
    [InverseProperty("Areas")]
    public virtual District District { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("Areas")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("Incharge")]
    [InverseProperty("Areas")]
    public virtual Employee? InchargeNavigation { get; set; }

    [InverseProperty("Area")]
    public virtual ICollection<PermanentJourneyPlanner> PermanentJourneyPlanners { get; } = new List<PermanentJourneyPlanner>();

    [InverseProperty("Area")]
    public virtual ICollection<Pop> Pops { get; } = new List<Pop>();

    [InverseProperty("BuyerArea")]
    public virtual ICollection<PpmPackageDetailBuyerArea> PpmPackageDetailBuyerAreas { get; } = new List<PpmPackageDetailBuyerArea>();

    [InverseProperty("Area")]
    public virtual ICollection<Tower> Towers { get; } = new List<Tower>();

    [InverseProperty("LocationFromNavigation")]
    public virtual ICollection<VehicleFareChart> VehicleFareChartLocationFromNavigations { get; } = new List<VehicleFareChart>();

    [InverseProperty("LocationToNavigation")]
    public virtual ICollection<VehicleFareChart> VehicleFareChartLocationToNavigations { get; } = new List<VehicleFareChart>();

    [InverseProperty("AreaFromNavigation")]
    public virtual ICollection<VehicleMovement> VehicleMovementAreaFromNavigations { get; } = new List<VehicleMovement>();

    [InverseProperty("AreaToNavigation")]
    public virtual ICollection<VehicleMovement> VehicleMovementAreaToNavigations { get; } = new List<VehicleMovement>();

    [InverseProperty("AreaFromNavigation")]
    public virtual ICollection<VehicleMovementDetail> VehicleMovementDetailAreaFromNavigations { get; } = new List<VehicleMovementDetail>();

    [InverseProperty("AreaToNavigation")]
    public virtual ICollection<VehicleMovementDetail> VehicleMovementDetailAreaToNavigations { get; } = new List<VehicleMovementDetail>();

    [InverseProperty("Driver")]
    public virtual ICollection<VehicleMovement> VehicleMovementDrivers { get; } = new List<VehicleMovement>();

    [InverseProperty("StockPickupAreaNavigation")]
    public virtual ICollection<VehicleMovement> VehicleMovementStockPickupAreaNavigations { get; } = new List<VehicleMovement>();
}
