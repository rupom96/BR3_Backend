using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferInvoice")]
[Index("StockFrom", "CompanyId", "Approved", "TransferDate", Name = "KHH")]
[Index("StockTo", "CompanyId", "Approved", "TransferDate", Name = "New113344")]
[Index("StockTransferId", Name = "NonClusteredIndex-20150312-132608")]
[Index("CompanyId", "TransferInvoiceNo", Name = "NonClusteredIndex-20150524-125609")]
[Index("StockTransferId", "TransferDate", "Approved", "ApprovedBy", Name = "NonClusteredIndex-20150524-125619")]
[Index("StockTransferId", "ChildLocationFromId", "TransferTo", "ChildLocationToId", "CompanyId", Name = "sctcc")]
public partial class StockTransferInvoice
{
    [Key]
    public Guid StockTransferInvoiceId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long ProjectId { get; set; }

    public Guid StockTransferId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string TransferInvoiceNo { get; set; } = null!;

    public long TransferFrom { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string StockFrom { get; set; } = null!;

    public long ChildLocationFromId { get; set; }

    public long TransferTo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string StockTo { get; set; } = null!;

    public long ChildLocationToId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime TransferDate { get; set; }

    public long CompanyId { get; set; }

    public bool? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDateTime { get; set; }

    public bool? TransferReceived { get; set; }

    public long? TransferReceivedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransferReceivedDate { get; set; }

    public long? VoucherId { get; set; }

    public long? CanceledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("StockTransferInvoiceApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("StockTransferInvoices")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CanceledBy")]
    [InverseProperty("StockTransferInvoiceCanceledByNavigations")]
    public virtual SecurityUser? CanceledByNavigation { get; set; }

    [ForeignKey("ChildLocationFromId")]
    [InverseProperty("StockTransferInvoiceChildLocationFroms")]
    public virtual Location ChildLocationFrom { get; set; } = null!;

    [ForeignKey("ChildLocationToId")]
    [InverseProperty("StockTransferInvoiceChildLocationTos")]
    public virtual Location ChildLocationTo { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("StockTransferInvoices")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("StockTransferInvoiceEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("StockTransferInvoices")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("StockTransferInvoice")]
    public virtual ICollection<StockInTransit> StockInTransits { get; } = new List<StockInTransit>();

    [ForeignKey("StockTransferId")]
    [InverseProperty("StockTransferInvoices")]
    public virtual StockTransfer StockTransfer { get; set; } = null!;

    [InverseProperty("StockTransferInvoice")]
    public virtual ICollection<StockTransferInvoiceDetailSerial> StockTransferInvoiceDetailSerials { get; } = new List<StockTransferInvoiceDetailSerial>();

    [InverseProperty("StockTransferInvoice")]
    public virtual ICollection<StockTransferInvoiceDetail> StockTransferInvoiceDetails { get; } = new List<StockTransferInvoiceDetail>();

    [ForeignKey("TransferFrom")]
    [InverseProperty("StockTransferInvoiceTransferFromNavigations")]
    public virtual Location TransferFromNavigation { get; set; } = null!;

    [ForeignKey("TransferReceivedBy")]
    [InverseProperty("StockTransferInvoiceTransferReceivedByNavigations")]
    public virtual SecurityUser? TransferReceivedByNavigation { get; set; }

    [ForeignKey("TransferTo")]
    [InverseProperty("StockTransferInvoiceTransferToNavigations")]
    public virtual Location TransferToNavigation { get; set; } = null!;
}
