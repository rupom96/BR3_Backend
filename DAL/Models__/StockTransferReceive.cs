using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferReceive")]
[Index("ReceivedDate", "StockTransferReceiveId", Name = "Ind1")]
[Index("StockTransferReceiveNo", Name = "srft")]
[Index("StockInTransitId", "ProjectId", "LocationFromId", "ChildLocationFromId", "LocationToId", "ChildLocationToId", "CompanyId", Name = "stcidc")]
public partial class StockTransferReceive
{
    [Key]
    public Guid StockTransferReceiveId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string StockTransferReceiveNo { get; set; } = null!;

    public Guid StockInTransitId { get; set; }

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
    public DateTime ReceivedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    [Unicode(false)]
    public string? Remarks { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("StockTransferReceives")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("ChildLocationFromId")]
    [InverseProperty("StockTransferReceiveChildLocationFroms")]
    public virtual Location ChildLocationFrom { get; set; } = null!;

    [ForeignKey("ChildLocationToId")]
    [InverseProperty("StockTransferReceiveChildLocationTos")]
    public virtual Location ChildLocationTo { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("StockTransferReceives")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("StockTransferReceives")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationFromId")]
    [InverseProperty("StockTransferReceiveLocationFroms")]
    public virtual Location LocationFrom { get; set; } = null!;

    [ForeignKey("LocationToId")]
    [InverseProperty("StockTransferReceiveLocationTos")]
    public virtual Location LocationTo { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("StockTransferReceives")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("StockInTransitId")]
    [InverseProperty("StockTransferReceives")]
    public virtual StockInTransit StockInTransit { get; set; } = null!;

    [InverseProperty("StockTransferReceive")]
    public virtual ICollection<StockTransferReceiveDetail> StockTransferReceiveDetails { get; } = new List<StockTransferReceiveDetail>();
}
