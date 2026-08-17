using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesReturn")]
[Index("Approved", "Date", "BuyerId", "SalesReturnId", "SalesReturnNo", "SalesReturnType", "LocationId", "CompanyId", "StockLocationId", Name = "NonClusteredIndex-20150505-111128")]
public partial class SalesReturn
{
    [Key]
    [Column("SalesReturnID")]
    public long SalesReturnId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string SalesReturnNo { get; set; } = null!;

    public long SalesReturnType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Column("BuyerID")]
    public long BuyerId { get; set; }

    public double Total { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public Guid? VoucherId { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column("ProjectID")]
    public long ProjectId { get; set; }

    public double CurrencyRate { get; set; }

    public double TotalAmount { get; set; }

    public long? StockLocationId { get; set; }

    public long? ReasonId { get; set; }

    public double? Settled { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullySettled { get; set; }

    public Guid? NewSalesOrderId { get; set; }

    public double? Deduction { get; set; }

    [Column("DeductionVM")]
    public double? DeductionVm { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("SalesReturnApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("SalesReturns")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("SalesReturnCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SalesReturns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("SalesReturnLocations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("NewSalesOrderId")]
    [InverseProperty("SalesReturns")]
    public virtual SalesOrder? NewSalesOrder { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("SalesReturns")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("ReasonId")]
    [InverseProperty("SalesReturns")]
    public virtual Reason? Reason { get; set; }

    [InverseProperty("SalesReturn")]
    public virtual ICollection<SalesOrderExchange> SalesOrderExchanges { get; } = new List<SalesOrderExchange>();

    [InverseProperty("SalesReturn")]
    public virtual ICollection<SalesReturnDetailSerial> SalesReturnDetailSerials { get; } = new List<SalesReturnDetailSerial>();

    [InverseProperty("SalesReturn")]
    public virtual ICollection<SalesReturnDetail> SalesReturnDetails { get; } = new List<SalesReturnDetail>();

    [ForeignKey("StockLocationId")]
    [InverseProperty("SalesReturnStockLocations")]
    public virtual Location? StockLocation { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SalesReturnUsers")]
    public virtual SecurityUser User { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("SalesReturns")]
    public virtual Voucher? Voucher { get; set; }
}
