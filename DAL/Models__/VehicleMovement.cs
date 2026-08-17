using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleMovement")]
public partial class VehicleMovement
{
    [Key]
    public long VehicleMovementId { get; set; }

    public long? VehicleId { get; set; }

    public long? AreaFrom { get; set; }

    public long? AreaTo { get; set; }

    public long? StockPickupArea { get; set; }

    public long? DriverId { get; set; }

    public long? Buyerid { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TripDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndTime { get; set; }

    public long? ChallanId { get; set; }

    public double? TotalOverHead { get; set; }

    public double? TotalCost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? MovementNo { get; set; }

    public double? TotalFare { get; set; }

    public long? TransformationId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("VehicleMovementApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("AreaFrom")]
    [InverseProperty("VehicleMovementAreaFromNavigations")]
    public virtual Area? AreaFromNavigation { get; set; }

    [ForeignKey("AreaTo")]
    [InverseProperty("VehicleMovementAreaToNavigations")]
    public virtual Area? AreaToNavigation { get; set; }

    [ForeignKey("Buyerid")]
    [InverseProperty("VehicleMovements")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("ChallanId")]
    [InverseProperty("VehicleMovements")]
    public virtual ChallanOrder? Challan { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VehicleMovements")]
    public virtual Company? Company { get; set; }

    [ForeignKey("DriverId")]
    [InverseProperty("VehicleMovementDrivers")]
    public virtual Area? Driver { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleMovementEnteredByNavigations")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("StockPickupArea")]
    [InverseProperty("VehicleMovementStockPickupAreaNavigations")]
    public virtual Area? StockPickupAreaNavigation { get; set; }

    [ForeignKey("TransformationId")]
    [InverseProperty("VehicleMovements")]
    public virtual AllCompany? Transformation { get; set; }

    [ForeignKey("VehicleId")]
    [InverseProperty("VehicleMovements")]
    public virtual VehicleInformation? Vehicle { get; set; }
}
