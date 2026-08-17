using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_BC")]
public partial class CostSheetBc
{
    [Key]
    [Column("CostSheetBCId")]
    public long CostSheetBcid { get; set; }

    public long CostSheetId { get; set; }

    [Column("LCOpeningCost")]
    public double LcopeningCost { get; set; }

    [Column("UrgentLCCost")]
    public double UrgentLccost { get; set; }

    [Column("LCComission")]
    public double Lccomission { get; set; }

    public double TelexCharge { get; set; }

    [Column("DHLCharge")]
    public double Dhlcharge { get; set; }

    public double SwiftCharge { get; set; }

    [Column("VAT")]
    public double Vat { get; set; }

    public double ReinbursementCharge { get; set; }

    public double AddConfirmationCharge { get; set; }

    public double ChargeOutsideCountry { get; set; }

    public double CourrierPost { get; set; }

    [Column("FCC")]
    public double Fcc { get; set; }

    public double Stamp { get; set; }

    public double Others { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? PayableAccount { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetBcs")]
    public virtual CostSheet CostSheet { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("CostSheetBcs")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("PayableAccount")]
    [InverseProperty("CostSheetBcs")]
    public virtual Account? PayableAccountNavigation { get; set; }
}
