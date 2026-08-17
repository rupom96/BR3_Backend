using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BiznessEventDetail")]
public partial class BiznessEventDetail
{
    [Key]
    public long BiznessEventDetailId { get; set; }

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

    public long? VoucherMatchingId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? SequenceStartsFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long LocationId { get; set; }

    public long EnteredBy { get; set; }

    public long CompanyId { get; set; }

    public long? PriceTypeId { get; set; }

    public long? DiscountTypeId { get; set; }

    [Column("Positive_Negative")]
    [StringLength(1)]
    [Unicode(false)]
    public string? PositiveNegative { get; set; }

    public short DefaultUnitType { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("BiznessEventDetails")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BiznessEventDetails")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("BiznessEventDetails")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("BiznessEventDetails")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("VoucherMatchingId")]
    [InverseProperty("BiznessEventDetails")]
    public virtual VoucherMatching? VoucherMatching { get; set; }
}
