using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BiznessEventTypeDetail")]
[Index("BiznessEventTypeId", "BiznessEventId", "EventInitial", "PaymentModeId", "GodownId", "LocationId", "CompanyId", "PriceTypeId", Name = "NonClusteredIndex-20190212-111716")]
[Index("BiznessEventTypeDetailId", "BiznessEventTypeId", "BiznessEventId", "PaymentModeId", "LocationId", "CompanyId", Name = "NonClusteredIndex-20190212-111803")]
public partial class BiznessEventTypeDetail
{
    [Key]
    public long BiznessEventTypeDetailId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long BiznessEventId { get; set; }

    [StringLength(3)]
    public string? EventInitial { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EventNoFormat { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? VoucherInitial { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? VoucherNoFormat { get; set; }

    public long PaymentModeId { get; set; }

    public long? GodownId { get; set; }

    public long? VoucherMatchingId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long LocationId { get; set; }

    public long EnteredBy { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? SequenceStartsFrom { get; set; }

    public long? PriceTypeId { get; set; }

    public long? DiscountTypeId { get; set; }

    [Column("Positive_Negative")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PositiveNegative { get; set; }

    public short DefaultUnitType { get; set; }

    public bool MultipleVoucher { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual DiscountType? DiscountType { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("GodownId")]
    [InverseProperty("BiznessEventTypeDetailGodowns")]
    public virtual Location? Godown { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("BiznessEventTypeDetailLocations")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("BiznessEventTypeDetail")]
    public virtual ICollection<MultipleVoucherMatching> MultipleVoucherMatchings { get; } = new List<MultipleVoucherMatching>();

    [ForeignKey("PaymentModeId")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual PaymentMode PaymentMode { get; set; } = null!;

    [InverseProperty("BiznessEventType")]
    public virtual ICollection<PinvoiceExport> PinvoiceExports { get; } = new List<PinvoiceExport>();

    [ForeignKey("PriceTypeId")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual PriceType? PriceType { get; set; }

    [ForeignKey("VoucherMatchingId")]
    [InverseProperty("BiznessEventTypeDetails")]
    public virtual VoucherMatching? VoucherMatching { get; set; }
}
