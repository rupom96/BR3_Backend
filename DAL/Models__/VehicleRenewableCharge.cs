using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleRenewableCharge")]
public partial class VehicleRenewableCharge
{
    [Key]
    public long RenewableChargeId { get; set; }

    public long? VehicleId { get; set; }

    public long? ChargeTypeId { get; set; }

    public long? SupplierId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? PaymentDate { get; set; }

    public double? Amount { get; set; }

    [Column(TypeName = "date")]
    public DateTime? NextRenewalDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("ChargeTypeId")]
    [InverseProperty("VehicleRenewableCharges")]
    public virtual VehicleChargeType? ChargeType { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleRenewableCharges")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("VehicleRenewableCharges")]
    public virtual Supplier? Supplier { get; set; }

    [ForeignKey("VehicleId")]
    [InverseProperty("VehicleRenewableCharges")]
    public virtual VehicleInformation? Vehicle { get; set; }
}
