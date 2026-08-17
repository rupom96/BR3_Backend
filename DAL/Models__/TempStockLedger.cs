using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempStockLedger")]
[Index("StockAdjustAdd", "TransferAdd", "DateFrom", "DateTo", "ProductId", "UserId", Name = "NonClusteredIndex-20150531-141121")]
public partial class TempStockLedger
{
    public double? OpeningStock { get; set; }

    public double? PourchesStock { get; set; }

    public double? PurchaseReturnStock { get; set; }

    public double? SalesStock { get; set; }

    public double? SalesReturnStock { get; set; }

    public double? StockAdjustAdd { get; set; }

    public double? StockAdjustDelete { get; set; }

    public double? TransferAdd { get; set; }

    public double? TransferDelete { get; set; }

    public double? InternalTransferAdd { get; set; }

    public double? InternalTransferDelete { get; set; }

    public double? DeliveryRma { get; set; }

    public double? ClosingStock { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DateFrom { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DateTo { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ProductName { get; set; }

    public long? LocationId { get; set; }

    public long? ProductGroupId { get; set; }

    public long? BrandId { get; set; }

    public long? CategoryId { get; set; }

    public long? ProductId { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Addres { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? CompanyAdress { get; set; }

    [Column("SL")]
    public long? Sl { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Distributer { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CompanyWithDistributor { get; set; }

    public double? ChallanStock { get; set; }

    public double? ImportInStock { get; set; }

    public double? ConversionAddStock { get; set; }

    public double? ConversionDeductStock { get; set; }

    public double? FloorStock { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ProductGroupName { get; set; }

    public double? ReportGroup { get; set; }

    [Column("Delivery_Slot1")]
    public double? DeliverySlot1 { get; set; }

    [Column("Delivery_Slot2")]
    public double? DeliverySlot2 { get; set; }

    public double? Value { get; set; }

    [Column("VAT")]
    public double? Vat { get; set; }

    [Column("DateFrom_slot_To")]
    [StringLength(50)]
    [Unicode(false)]
    public string? DateFromSlotTo { get; set; }

    [Column("DateFrom_slot_From")]
    [StringLength(50)]
    [Unicode(false)]
    public string? DateFromSlotFrom { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UnitTypeName { get; set; }

    [Key]
    public long RowId { get; set; }
}
