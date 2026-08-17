using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PortInformation")]
public partial class PortInformation
{
    [Key]
    public long PortInformationId { get; set; }

    public long? PortCountryId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string PortName { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? PortAuthorityName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? WebName { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PortInformations")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("PortInformations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("PortOfDischarge")]
    public virtual ICollection<ExportLc> ExportLcPortOfDischarges { get; } = new List<ExportLc>();

    [InverseProperty("PortOfLoading")]
    public virtual ICollection<ExportLc> ExportLcPortOfLoadings { get; } = new List<ExportLc>();

    [ForeignKey("LocationId")]
    [InverseProperty("PortInformations")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("PortOfDischarge")]
    public virtual ICollection<PinvoiceExport> PinvoiceExportPortOfDischarges { get; } = new List<PinvoiceExport>();

    [InverseProperty("PortOfLoading")]
    public virtual ICollection<PinvoiceExport> PinvoiceExportPortOfLoadings { get; } = new List<PinvoiceExport>();

    [ForeignKey("PortCountryId")]
    [InverseProperty("PortInformations")]
    public virtual Country? PortCountry { get; set; }

    [InverseProperty("PortOfDischarge")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderPortOfDischarges { get; } = new List<PurchaseOrder>();

    [InverseProperty("PortOfLoading")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderPortOfLoadings { get; } = new List<PurchaseOrder>();
}
