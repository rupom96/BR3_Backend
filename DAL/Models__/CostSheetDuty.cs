using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_Duty")]
public partial class CostSheetDuty
{
    [Key]
    public long CostSheetDutyId { get; set; }

    public long CostSheetId { get; set; }

    public double ImportDuty { get; set; }

    public double SupDuty { get; set; }

    [Column("VAT")]
    public double Vat { get; set; }

    [Column("AIT")]
    public double Ait { get; set; }

    [Column("ATV")]
    public double Atv { get; set; }

    [Column("PSIServCharge")]
    public double PsiservCharge { get; set; }

    public double DevSercharge { get; set; }

    public double LicenseFee { get; set; }

    public double GlobalTax { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    public Guid? DutyPaymentVoucherId { get; set; }

    public double? RegulatoryDuty { get; set; }

    [Column("CD")]
    public double? Cd { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetDuties")]
    public virtual CostSheet CostSheet { get; set; } = null!;

    [ForeignKey("DutyPaymentVoucherId")]
    [InverseProperty("CostSheetDuties")]
    public virtual Voucher? DutyPaymentVoucher { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("CostSheetDuties")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
