using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PInvoiceDetailDuty")]
public partial class PinvoiceDetailDuty
{
    [Key]
    [Column("PInvoiceDetailDutyId")]
    public long PinvoiceDetailDutyId { get; set; }

    [Column("PInvoiceDetailId")]
    public long PinvoiceDetailId { get; set; }

    [Column("PInbvoiceId")]
    public long PinbvoiceId { get; set; }

    public double ExRate { get; set; }

    public double CustInvVal { get; set; }

    public double CustAssVal { get; set; }

    [Column("CD")]
    public double Cd { get; set; }

    [Column("SD")]
    public double Sd { get; set; }

    [Column("VAT")]
    public double Vat { get; set; }

    [Column("AIT")]
    public double Ait { get; set; }

    [Column("ATV")]
    public double Atv { get; set; }

    [Column("LF")]
    public double Lf { get; set; }

    [Column("DSC")]
    public double Dsc { get; set; }

    [Column("PSI")]
    public double Psi { get; set; }

    [Column("GTax")]
    public double Gtax { get; set; }

    public double TaxRatio { get; set; }

    public double Specialcost { get; set; }

    public double CalCost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? ImportDuty { get; set; }

    public double? RegulatoryDuty { get; set; }

    public double? SupDuty { get; set; }

    [Column("PSIServCharge")]
    public double? PsiservCharge { get; set; }

    public double? DevSercharge { get; set; }

    public double? LicenseFee { get; set; }

    public double? GlobalTax { get; set; }

    public double? PdtTotaDuty { get; set; }

    public double? ValueRatio { get; set; }
}
