using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PInvoiceExport_Additional")]
public partial class PinvoiceExportAdditional
{
    [Key]
    [Column("PInvoiceExportAdditionalId")]
    public long PinvoiceExportAdditionalId { get; set; }

    [Column("PInvoiceExportId")]
    public long PinvoiceExportId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? B2bLcNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? B2bLcDate { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SalesConfirmationNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? VesselName { get; set; }

    [Column("LCNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string Lcno { get; set; } = null!;

    [Column("LCDate", TypeName = "datetime")]
    public DateTime Lcdate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ShipmentDate { get; set; }

    [Column("LCExpiryDate", TypeName = "datetime")]
    public DateTime? LcexpiryDate { get; set; }

    [Column("LCAmmendment", TypeName = "numeric(18, 0)")]
    public decimal? Lcammendment { get; set; }

    [Column("BOEDate", TypeName = "datetime")]
    public DateTime? Boedate { get; set; }

    [Column("CustomerSuggestedETD", TypeName = "datetime")]
    public DateTime? CustomerSuggestedEtd { get; set; }

    [Column("IRCNo")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Ircno { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("PinvoiceExportAdditionals")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("PinvoiceExportId")]
    [InverseProperty("PinvoiceExportAdditionals")]
    public virtual PinvoiceExport PinvoiceExport { get; set; } = null!;
}
