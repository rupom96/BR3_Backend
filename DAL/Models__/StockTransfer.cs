using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransfer")]
[Index("TransferNo", Name = "NonClusteredIndex-20150312-132513")]
[Index("TransferNo", "TransferDate", Name = "NonClusteredIndex-20150312-132534")]
[Index("StockTransferId", "StockTo", "CompanyId", "Approved", Name = "NonClusteredIndex-20150531-140705")]
[Index("StockFrom", "StockTo", "TransferFrom", "TransferTo", "TransferDate", "Approved", Name = "stryt")]
public partial class StockTransfer
{
    [Key]
    public Guid StockTransferId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long ProjectId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string TransferNo { get; set; } = null!;

    public long TransferFrom { get; set; }

    /// <summary>
    /// Current = C
    /// Bed = B
    /// RMA = R
    /// LIM = L
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string StockFrom { get; set; } = null!;

    public long TransferTo { get; set; }

    /// <summary>
    /// Current = C
    /// Bed = B
    /// RMA = R
    /// LIM = L
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string StockTo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime TransferDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Reason { get; set; }

    public long CompanyId { get; set; }

    public bool? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDateTime { get; set; }

    public bool? TransferReceived { get; set; }

    public long? TransferReceivedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransferReceivedDate { get; set; }

    public Guid? VoucherId { get; set; }

    public long? CanceledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Cancelled { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("StockTransferApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("StockTransfers")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CanceledBy")]
    [InverseProperty("StockTransferCanceledByNavigations")]
    public virtual SecurityUser? CanceledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("StockTransfers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("StockTransferEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("StockTransfers")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("StockTransfer")]
    public virtual ICollection<StockTransferDetail> StockTransferDetails { get; } = new List<StockTransferDetail>();

    [InverseProperty("StockTransfer")]
    public virtual ICollection<StockTransferInvoice> StockTransferInvoices { get; } = new List<StockTransferInvoice>();

    [ForeignKey("TransferFrom")]
    [InverseProperty("StockTransferTransferFromNavigations")]
    public virtual Location TransferFromNavigation { get; set; } = null!;

    [ForeignKey("TransferReceivedBy")]
    [InverseProperty("StockTransferTransferReceivedByNavigations")]
    public virtual SecurityUser? TransferReceivedByNavigation { get; set; }

    [ForeignKey("TransferTo")]
    [InverseProperty("StockTransferTransferToNavigations")]
    public virtual Location TransferToNavigation { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("StockTransfers")]
    public virtual Voucher? Voucher { get; set; }
}
