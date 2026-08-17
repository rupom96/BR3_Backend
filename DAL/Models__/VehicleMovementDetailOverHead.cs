using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleMovementDetailOverHead")]
public partial class VehicleMovementDetailOverHead
{
    [Key]
    public long VehicleMovementDetailOverheadId { get; set; }

    public long? VehicleId { get; set; }

    public long? AccountsId { get; set; }

    public double? Amount { get; set; }

    public double? CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("VehicleMovementDetailOverHeads")]
    public virtual Account? Accounts { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleMovementDetailOverHeads")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("VehicleId")]
    [InverseProperty("VehicleMovementDetailOverHeads")]
    public virtual VehicleInformation? Vehicle { get; set; }
}
