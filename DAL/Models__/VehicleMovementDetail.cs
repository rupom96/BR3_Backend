using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleMovementDetail")]
public partial class VehicleMovementDetail
{
    [Key]
    public long VehicleMovementDetailId { get; set; }

    public long? AreaFrom { get; set; }

    public long? AreaTo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndTime { get; set; }

    public double? Fare { get; set; }

    public double? Cost { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? RunningCondition { get; set; }

    public long? VehicleId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("AreaFrom")]
    [InverseProperty("VehicleMovementDetailAreaFromNavigations")]
    public virtual Area? AreaFromNavigation { get; set; }

    [ForeignKey("AreaTo")]
    [InverseProperty("VehicleMovementDetailAreaToNavigations")]
    public virtual Area? AreaToNavigation { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleMovementDetails")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("VehicleId")]
    [InverseProperty("VehicleMovementDetails")]
    public virtual VehicleInformation? Vehicle { get; set; }
}
