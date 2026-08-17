using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockInTransit")]
[Index("StockInTransitNo", Name = "STIV")]
[Index("StockInTransitId", "StockTransferInvoiceId", "TransferReceived", Name = "Thso")]
[Index("ProjectId", "LocationFromId", "ChildLocationFromId", "LocationToId", "ChildLocationToId", "TransitDate", "CompanyId", Name = "plcdsd")]
public partial class StockInTransit
{
    [Key]
    public Guid StockInTransitId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string StockInTransitNo { get; set; } = null!;

    public Guid StockTransferInvoiceId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long ProjectId { get; set; }

    public long LocationFromId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string StockFrom { get; set; } = null!;

    public long ChildLocationFromId { get; set; }

    public long LocationToId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string StockTo { get; set; } = null!;

    public long ChildLocationToId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime TransitDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    public bool TransferReceived { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("StockInTransits")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("ChildLocationFromId")]
    [InverseProperty("StockInTransitChildLocationFroms")]
    public virtual Location ChildLocationFrom { get; set; } = null!;

    [ForeignKey("ChildLocationToId")]
    [InverseProperty("StockInTransitChildLocationTos")]
    public virtual Location ChildLocationTo { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("StockInTransits")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("StockInTransits")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationFromId")]
    [InverseProperty("StockInTransitLocationFroms")]
    public virtual Location LocationFrom { get; set; } = null!;

    [ForeignKey("LocationToId")]
    [InverseProperty("StockInTransitLocationTos")]
    public virtual Location LocationTo { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("StockInTransits")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("StockInTransit")]
    public virtual ICollection<StockInTransitDetail> StockInTransitDetails { get; } = new List<StockInTransitDetail>();

    [ForeignKey("StockTransferInvoiceId")]
    [InverseProperty("StockInTransits")]
    public virtual StockTransferInvoice StockTransferInvoice { get; set; } = null!;

    [InverseProperty("StockInTransit")]
    public virtual ICollection<StockTransferReceive> StockTransferReceives { get; } = new List<StockTransferReceive>();
}
