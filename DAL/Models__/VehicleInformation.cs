using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleInformation")]
public partial class VehicleInformation
{
    [Key]
    public long VehicleInformationId { get; set; }

    public long? VehicleGroupId { get; set; }

    public long? VehicleTypeId { get; set; }

    [Column("VIN")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Vin { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RegistrationNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? EngineNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChasisNo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Model { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? YearOfManufacturing { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? VehicleCapacity { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Status { get; set; }

    public long? DriverId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? OpeningMeter { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? CurrentMeter { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? FuelType { get; set; }

    [Column(TypeName = "date")]
    public DateTime? FitnessValidUpto { get; set; }

    [Column(TypeName = "date")]
    public DateTime? TaxPaidUpto { get; set; }

    [Column(TypeName = "date")]
    public DateTime? InsurancePaidUpto { get; set; }

    [Column(TypeName = "date")]
    public DateTime? RoutePermitValidUpto { get; set; }

    public double? PurchaseValue { get; set; }

    public long? PurchaseFrom { get; set; }

    public long? FixedAssetId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? PurchaseDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VehicleInformations")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DriverId")]
    [InverseProperty("VehicleInformations")]
    public virtual Employee? Driver { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleInformations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("FixedAssetId")]
    [InverseProperty("VehicleInformations")]
    public virtual FixedAsset? FixedAsset { get; set; }

    [ForeignKey("PurchaseFrom")]
    [InverseProperty("VehicleInformations")]
    public virtual Supplier? PurchaseFromNavigation { get; set; }

    [InverseProperty("Vehicle")]
    public virtual ICollection<VehicleFuelConsumption> VehicleFuelConsumptions { get; } = new List<VehicleFuelConsumption>();

    [ForeignKey("VehicleGroupId")]
    [InverseProperty("VehicleInformations")]
    public virtual VehicleGroup? VehicleGroup { get; set; }

    [InverseProperty("VehicleInformation")]
    public virtual ICollection<VehicleInformationAttachment> VehicleInformationAttachments { get; } = new List<VehicleInformationAttachment>();

    [InverseProperty("Vehicle")]
    public virtual ICollection<VehicleMovementDetailOverHead> VehicleMovementDetailOverHeads { get; } = new List<VehicleMovementDetailOverHead>();

    [InverseProperty("Vehicle")]
    public virtual ICollection<VehicleMovementDetail> VehicleMovementDetails { get; } = new List<VehicleMovementDetail>();

    [InverseProperty("Vehicle")]
    public virtual ICollection<VehicleMovement> VehicleMovements { get; } = new List<VehicleMovement>();

    [InverseProperty("Vehicle")]
    public virtual ICollection<VehicleRenewableCharge> VehicleRenewableCharges { get; } = new List<VehicleRenewableCharge>();

    [ForeignKey("VehicleTypeId")]
    [InverseProperty("VehicleInformations")]
    public virtual VehicleType? VehicleType { get; set; }
}
