using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_StockLedgerReport_DeliveryWise")]
public partial class TempStockLedgerReportDeliveryWise
{
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? OpeningStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? PourchesStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? PurchaseReturnStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesReturnStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? StockAdjustAdd { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? StockAdjustDelete { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TransferAdd { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TransferDelete { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? InternalTransferAdd { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? InternalTransferDelete { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? DeliveryRma { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ClosingStock { get; set; }

    [StringLength(50)]
    public string? DateFrom { get; set; }

    [StringLength(50)]
    public string? DateTo { get; set; }

    [StringLength(250)]
    public string? ProductName { get; set; }

    public long? LocationId { get; set; }

    public long? ProductGroupId { get; set; }

    public long? BrandId { get; set; }

    public long? CategoryId { get; set; }

    public long? ProductId { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }

    [StringLength(500)]
    public string? CompanyName { get; set; }

    [StringLength(500)]
    public string? Addres { get; set; }

    [StringLength(500)]
    public string? CompanyAdress { get; set; }

    [Column("SL")]
    public long? Sl { get; set; }

    [StringLength(150)]
    public string? UserName { get; set; }

    [StringLength(150)]
    public string? Distributer { get; set; }

    [StringLength(250)]
    public string? CompanyWithDistributor { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ChallanStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ImportInStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ConversionAddStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ConversionDeductStock { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? FloorStock { get; set; }

    [StringLength(250)]
    public string? ProductGroupName { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ReportGroup { get; set; }

    [Column("Delivery_Slot1", TypeName = "decimal(18, 2)")]
    public decimal? DeliverySlot1 { get; set; }

    [Column("Delivery_Slot2", TypeName = "decimal(18, 2)")]
    public decimal? DeliverySlot2 { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Value { get; set; }

    [Column("VAT", TypeName = "decimal(18, 2)")]
    public decimal? Vat { get; set; }

    [Column("DateFrom_slot_To")]
    [StringLength(150)]
    public string? DateFromSlotTo { get; set; }

    [Column("DateFrom_slot_From")]
    [StringLength(150)]
    public string? DateFromSlotFrom { get; set; }

    [StringLength(50)]
    public string? UnitTypeName { get; set; }

    [Key]
    public long RowId { get; set; }
}
