using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("UnitType")]
public partial class UnitType
{
    [Key]
    public long UnitTypeId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [InverseProperty("UnitType")]
    public virtual ICollection<BadStock> BadStocks { get; } = new List<BadStock>();

    [InverseProperty("UnitType")]
    public virtual ICollection<BadstockAdjustmentDetail> BadstockAdjustmentDetails { get; } = new List<BadstockAdjustmentDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<BookingSold> BookingSolds { get; } = new List<BookingSold>();

    [InverseProperty("UnitType")]
    public virtual ICollection<BuyerBookingDetail> BuyerBookingDetails { get; } = new List<BuyerBookingDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<ChallanOrderDetail> ChallanOrderDetails { get; } = new List<ChallanOrderDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<ChallanReturnDetail> ChallanReturnDetails { get; } = new List<ChallanReturnDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<ChallanStock> ChallanStocks { get; } = new List<ChallanStock>();

    [ForeignKey("CompanyId")]
    [InverseProperty("UnitTypes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("UnitType")]
    public virtual ICollection<ConversionBatchDetail> ConversionBatchDetails { get; } = new List<ConversionBatchDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<ConversionDetail> ConversionDetails { get; } = new List<ConversionDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<CorpQuotationDetailRevision> CorpQuotationDetailRevisions { get; } = new List<CorpQuotationDetailRevision>();

    [InverseProperty("UnitType")]
    public virtual ICollection<CorpQuotationDetail> CorpQuotationDetails { get; } = new List<CorpQuotationDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<CreditNoteDetail> CreditNoteDetails { get; } = new List<CreditNoteDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<CurrentStock> CurrentStocks { get; } = new List<CurrentStock>();

    [InverseProperty("UnitType")]
    public virtual ICollection<CustomerDemandOrderDetail> CustomerDemandOrderDetails { get; } = new List<CustomerDemandOrderDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<DebitNoteDetail> DebitNoteDetails { get; } = new List<DebitNoteDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; } = new List<DeliveryOrderDetail>();

    [ForeignKey("EntryBy")]
    [InverseProperty("UnitTypes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("UnitType")]
    public virtual ICollection<ExportLcdetail> ExportLcdetails { get; } = new List<ExportLcdetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<Grndetail> Grndetails { get; } = new List<Grndetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<ImportInDetail> ImportInDetails { get; } = new List<ImportInDetail>();

    [InverseProperty("ParentUnitType")]
    public virtual ICollection<IndentDetailDistributor> IndentDetailDistributors { get; } = new List<IndentDetailDistributor>();

    [InverseProperty("UnitType")]
    public virtual ICollection<LedgerCombinedStock> LedgerCombinedStocks { get; } = new List<LedgerCombinedStock>();

    [InverseProperty("UnitType")]
    public virtual ICollection<Limstock> Limstocks { get; } = new List<Limstock>();

    [InverseProperty("UnitType")]
    public virtual ICollection<LpurchaseInDetail> LpurchaseInDetails { get; } = new List<LpurchaseInDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PdtJobOrderDetail> PdtJobOrderDetails { get; } = new List<PdtJobOrderDetail>();

    [InverseProperty("PackgingUnitType")]
    public virtual ICollection<PinvoiceDetail> PinvoiceDetailPackgingUnitTypes { get; } = new List<PinvoiceDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PinvoiceDetail> PinvoiceDetailUnitTypes { get; } = new List<PinvoiceDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PinvoiceExportDetail> PinvoiceExportDetails { get; } = new List<PinvoiceExportDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PpmBenefit> PpmBenefits { get; } = new List<PpmBenefit>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PreImportInDetail> PreImportInDetails { get; } = new List<PreImportInDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PriceProductBuyer> PriceProductBuyers { get; } = new List<PriceProductBuyer>();

    [InverseProperty("UnitType")]
    public virtual ICollection<Price> Prices { get; } = new List<Price>();

    [InverseProperty("UnitType")]
    public virtual ICollection<ProcurementRequisitionDetail> ProcurementRequisitionDetails { get; } = new List<ProcurementRequisitionDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<ProductCharge> ProductCharges { get; } = new List<ProductCharge>();

    [InverseProperty("HeightUnitType")]
    public virtual ICollection<ProductDimension> ProductDimensionHeightUnitTypes { get; } = new List<ProductDimension>();

    [InverseProperty("ThicknessUnitType")]
    public virtual ICollection<ProductDimension> ProductDimensionThicknessUnitTypes { get; } = new List<ProductDimension>();

    [InverseProperty("WidthUnitType")]
    public virtual ICollection<ProductDimension> ProductDimensionWidthUnitTypes { get; } = new List<ProductDimension>();

    [InverseProperty("PackagingUnitType")]
    public virtual ICollection<Product> ProductPackagingUnitTypes { get; } = new List<Product>();

    [InverseProperty("SecondaryUnitType")]
    public virtual ICollection<Product> ProductSecondaryUnitTypes { get; } = new List<Product>();

    [InverseProperty("UnitType")]
    public virtual ICollection<Product> ProductUnitTypes { get; } = new List<Product>();

    [InverseProperty("Unit")]
    public virtual ICollection<ProjectTaskResource> ProjectTaskResources { get; } = new List<ProjectTaskResource>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; } = new List<PurchaseOrderDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<PurchaseReturnDetail> PurchaseReturnDetails { get; } = new List<PurchaseReturnDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<RmastockAdjustmentDetailSerial> RmastockAdjustmentDetailSerials { get; } = new List<RmastockAdjustmentDetailSerial>();

    [InverseProperty("UnitType")]
    public virtual ICollection<RmastockAdjustmentDetail> RmastockAdjustmentDetails { get; } = new List<RmastockAdjustmentDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<RmatransferDetailSerial> RmatransferDetailSerials { get; } = new List<RmatransferDetailSerial>();

    [InverseProperty("UnitType")]
    public virtual ICollection<RmatransferDetail> RmatransferDetails { get; } = new List<RmatransferDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<SalesOrderDetailBonu> SalesOrderDetailBonus { get; } = new List<SalesOrderDetailBonu>();

    [InverseProperty("UnitType")]
    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; } = new List<SalesOrderDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<SalesReturnDetail> SalesReturnDetails { get; } = new List<SalesReturnDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<StockAdjustmentDetail> StockAdjustmentDetails { get; } = new List<StockAdjustmentDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<StockInTransitDetail> StockInTransitDetails { get; } = new List<StockInTransitDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<StockTransferDetail> StockTransferDetails { get; } = new List<StockTransferDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<StockTransferInvoiceDetail> StockTransferInvoiceDetails { get; } = new List<StockTransferInvoiceDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<StockTransferReceiveDetail> StockTransferReceiveDetails { get; } = new List<StockTransferReceiveDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<TransferOrderDetail> TransferOrderDetails { get; } = new List<TransferOrderDetail>();

    [InverseProperty("UnitType")]
    public virtual ICollection<TransferStock> TransferStocks { get; } = new List<TransferStock>();

    [InverseProperty("DistanceUnit")]
    public virtual ICollection<VehicleFareChart> VehicleFareChartDistanceUnits { get; } = new List<VehicleFareChart>();

    [InverseProperty("FuelConsumptionUnit")]
    public virtual ICollection<VehicleFareChart> VehicleFareChartFuelConsumptionUnits { get; } = new List<VehicleFareChart>();

    [InverseProperty("WeightUnit")]
    public virtual ICollection<VehicleFareChart> VehicleFareChartWeightUnits { get; } = new List<VehicleFareChart>();

    [InverseProperty("Unit1")]
    public virtual ICollection<VehicleFuelConsumption> VehicleFuelConsumptionUnit1s { get; } = new List<VehicleFuelConsumption>();

    [InverseProperty("Unit2")]
    public virtual ICollection<VehicleFuelConsumption> VehicleFuelConsumptionUnit2s { get; } = new List<VehicleFuelConsumption>();

    [InverseProperty("Unit")]
    public virtual ICollection<VehicleFuelRate> VehicleFuelRates { get; } = new List<VehicleFuelRate>();
}
