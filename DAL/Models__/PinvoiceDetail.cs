using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PInvoiceDetail")]
[Index("PinvoiceId", Name = "NonClusteredIndex-20150502-075214")]
[Index("PinvoiceDetailId", "PinvoiceId", "ProductId", Name = "NonClusteredIndex-20150531-135055")]
public partial class PinvoiceDetail
{
    [Key]
    [Column("PInvoiceDetailId")]
    public long PinvoiceDetailId { get; set; }

    [Column("PInvoiceId")]
    public long PinvoiceId { get; set; }

    public long ProductId { get; set; }

    public double UnitPrice { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal Quantity { get; set; }

    public long UnitTypeId { get; set; }

    [Column("UnitCBM")]
    public double UnitCbm { get; set; }

    [Column("UnitGWeight")]
    public double UnitGweight { get; set; }

    public double TaxPercentage { get; set; }

    [Column("WtCBRatio")]
    public double WtCbratio { get; set; }

    public double ValueRatio { get; set; }

    [Column("UnitPriceTI")]
    public double UnitPriceTi { get; set; }

    [Column("QuantityTI")]
    public double QuantityTi { get; set; }

    [Column("QuantityTIRma")]
    public double QuantityTirma { get; set; }

    public double? CalculatedCost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? PackgingUnitTypeId { get; set; }

    public double? PackQuantity { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? ForeignCurrencyCode { get; set; }

    [ForeignKey("PackgingUnitTypeId")]
    [InverseProperty("PinvoiceDetailPackgingUnitTypes")]
    public virtual UnitType? PackgingUnitType { get; set; }

    [ForeignKey("PinvoiceId")]
    [InverseProperty("PinvoiceDetails")]
    public virtual Pinvoice Pinvoice { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("PinvoiceDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PinvoiceDetailUnitTypes")]
    public virtual UnitType UnitType { get; set; } = null!;
}
