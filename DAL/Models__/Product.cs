using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product")]
[Index("CompanyId", "ProductId", Name = "CP")]
[Index("SerialAvailable", Name = "NonClusteredIndex-20150412-161943")]
[Index("GroupId", "BrandId", "CategoryId", "ProductId", "UnitTypeId", "Code", Name = "NonClusteredIndex-20150526-134925")]
[Index("Name", "Code", "Active", Name = "PAC")]
[Index("Active", Name = "actg")]
public partial class Product
{
    public long GroupId { get; set; }

    public long BrandId { get; set; }

    public long CategoryId { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? ModelNo { get; set; }

    [Key]
    public long ProductId { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Name { get; set; }

    public long UnitTypeId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Notes { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Active { get; set; } = null!;

    public long? SecondaryUnitTypeId { get; set; }

    public double? UnitConversionRatio { get; set; }

    public long? PackagingUnitTypeId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string ProductType { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string InventoryType { get; set; } = null!;

    public bool Warranty { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string SerialAvailable { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long CompanyId { get; set; }

    public long? ProductManagerId { get; set; }

    public long EntryBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ManufacturingExpiry { get; set; } = null!;

    public double? PackagingUnitConversionRatio { get; set; }

    public long? Sequence { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<BadStock> BadStocks { get; } = new List<BadStock>();

    [InverseProperty("Product")]
    public virtual ICollection<BadstockAdjustmentDetail> BadstockAdjustmentDetails { get; } = new List<BadstockAdjustmentDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<BookingSold> BookingSolds { get; } = new List<BookingSold>();

    [ForeignKey("BrandId")]
    [InverseProperty("Products")]
    public virtual Brand Brand { get; set; } = null!;

    [InverseProperty("Product")]
    public virtual ICollection<BuyerBookingDetail> BuyerBookingDetails { get; } = new List<BuyerBookingDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CampaignProduct> CampaignProducts { get; } = new List<CampaignProduct>();

    [ForeignKey("CategoryId")]
    [InverseProperty("Products")]
    public virtual Category Category { get; set; } = null!;

    [InverseProperty("Product")]
    public virtual ICollection<ChallanOrderDetail> ChallanOrderDetails { get; } = new List<ChallanOrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ChallanReturnDetail> ChallanReturnDetails { get; } = new List<ChallanReturnDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ChallanStock> ChallanStocks { get; } = new List<ChallanStock>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Products")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Product")]
    public virtual ICollection<ComplainReceivedDetail> ComplainReceivedDetails { get; } = new List<ComplainReceivedDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ConversionBatchDetail> ConversionBatchDetails { get; } = new List<ConversionBatchDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ConversionDetail> ConversionDetails { get; } = new List<ConversionDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CorpQuotationDetailRevision> CorpQuotationDetailRevisions { get; } = new List<CorpQuotationDetailRevision>();

    [InverseProperty("Product")]
    public virtual ICollection<CorpQuotationDetail> CorpQuotationDetails { get; } = new List<CorpQuotationDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CreditNoteDetail> CreditNoteDetails { get; } = new List<CreditNoteDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CreditNoteRequistionDetail> CreditNoteRequistionDetails { get; } = new List<CreditNoteRequistionDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CrmBuyerSurveyDetailProductTemplate> CrmBuyerSurveyDetailProductTemplates { get; } = new List<CrmBuyerSurveyDetailProductTemplate>();

    [InverseProperty("Product")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetailProducts { get; } = new List<CrmBuyerSurveyDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CrmBuyerSurveyDetailProduct> CrmBuyerSurveyDetailProductsNavigation { get; } = new List<CrmBuyerSurveyDetailProduct>();

    [InverseProperty("RadioTypeNavigation")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetailRadioTypeNavigations { get; } = new List<CrmBuyerSurveyDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CssheetDetail> CssheetDetails { get; } = new List<CssheetDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CurrentStock> CurrentStocks { get; } = new List<CurrentStock>();

    [InverseProperty("NewProduct")]
    public virtual ICollection<CustomerDeliveryDetail> CustomerDeliveryDetailNewProducts { get; } = new List<CustomerDeliveryDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CustomerDeliveryDetail> CustomerDeliveryDetailProducts { get; } = new List<CustomerDeliveryDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<CustomerDemandOrderDetail> CustomerDemandOrderDetails { get; } = new List<CustomerDemandOrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<DebitNoteDetail> DebitNoteDetails { get; } = new List<DebitNoteDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; } = new List<DeliveryOrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<Discount> Discounts { get; } = new List<Discount>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Products")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("Product")]
    public virtual ICollection<ExportLcdetail> ExportLcdetails { get; } = new List<ExportLcdetail>();

    [InverseProperty("Product")]
    public virtual ICollection<FixedAsset> FixedAssets { get; } = new List<FixedAsset>();

    [InverseProperty("Product")]
    public virtual ICollection<Grndetail> Grndetails { get; } = new List<Grndetail>();

    [ForeignKey("GroupId")]
    [InverseProperty("Products")]
    public virtual ProductGroup Group { get; set; } = null!;

    [InverseProperty("Product")]
    public virtual ICollection<ImportInDetail> ImportInDetails { get; } = new List<ImportInDetail>();

    [InverseProperty("ParentProduct")]
    public virtual ICollection<IndentDetailDistributor> IndentDetailDistributorParentProducts { get; } = new List<IndentDetailDistributor>();

    [InverseProperty("Product")]
    public virtual ICollection<IndentDetailDistributor> IndentDetailDistributorProducts { get; } = new List<IndentDetailDistributor>();

    [InverseProperty("Product")]
    public virtual ICollection<IndentDetailLpurchaseInDistributor> IndentDetailLpurchaseInDistributors { get; } = new List<IndentDetailLpurchaseInDistributor>();

    [InverseProperty("Product")]
    public virtual ICollection<IndentDetailSalesOrderDistributor> IndentDetailSalesOrderDistributors { get; } = new List<IndentDetailSalesOrderDistributor>();

    [InverseProperty("Product")]
    public virtual ICollection<LedgerCombinedStock> LedgerCombinedStocks { get; } = new List<LedgerCombinedStock>();

    [InverseProperty("Product")]
    public virtual ICollection<Limstock> Limstocks { get; } = new List<Limstock>();

    [InverseProperty("Product")]
    public virtual ICollection<LpurchaseInDetail> LpurchaseInDetails { get; } = new List<LpurchaseInDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<MobileMyList> MobileMyLists { get; } = new List<MobileMyList>();

    [InverseProperty("Product")]
    public virtual ICollection<OpeningProductSerial> OpeningProductSerials { get; } = new List<OpeningProductSerial>();

    [ForeignKey("PackagingUnitTypeId")]
    [InverseProperty("ProductPackagingUnitTypes")]
    public virtual UnitType? PackagingUnitType { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<PdtJobOrderDetail> PdtJobOrderDetails { get; } = new List<PdtJobOrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<PinvoiceDetail> PinvoiceDetails { get; } = new List<PinvoiceDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<PinvoiceExportDetail> PinvoiceExportDetails { get; } = new List<PinvoiceExportDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<PpmBenefitFreeProduct> PpmBenefitFreeProducts { get; } = new List<PpmBenefitFreeProduct>();

    [InverseProperty("Product")]
    public virtual ICollection<PpmBenefitIncurredDetail> PpmBenefitIncurredDetails { get; } = new List<PpmBenefitIncurredDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<PpmBenefitProductDiscount> PpmBenefitProductDiscounts { get; } = new List<PpmBenefitProductDiscount>();

    [InverseProperty("Product")]
    public virtual ICollection<PpmPdtComb6> PpmPdtComb6s { get; } = new List<PpmPdtComb6>();

    [InverseProperty("Product")]
    public virtual ICollection<PreImportInDetail> PreImportInDetails { get; } = new List<PreImportInDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<PriceProductBuyer> PriceProductBuyers { get; } = new List<PriceProductBuyer>();

    [InverseProperty("Product")]
    public virtual ICollection<Price> Prices { get; } = new List<Price>();

    [InverseProperty("Product")]
    public virtual ICollection<ProcurementRequisitionDetail> ProcurementRequisitionDetails { get; } = new List<ProcurementRequisitionDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductAccount> ProductAccounts { get; } = new List<ProductAccount>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductAdditional> ProductAdditionals { get; } = new List<ProductAdditional>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductAttachment> ProductAttachments { get; } = new List<ProductAttachment>();

    [InverseProperty("BonusProduct")]
    public virtual ICollection<ProductBonu> ProductBonuBonusProducts { get; } = new List<ProductBonu>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductBonu> ProductBonuProducts { get; } = new List<ProductBonu>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductCharge> ProductCharges { get; } = new List<ProductCharge>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductDimension> ProductDimensions { get; } = new List<ProductDimension>();

    [ForeignKey("ProductManagerId")]
    [InverseProperty("Products")]
    public virtual Employee? ProductManager { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<ProductName> ProductNames { get; } = new List<ProductName>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductRelatedProduct> ProductRelatedProductProducts { get; } = new List<ProductRelatedProduct>();

    [InverseProperty("RelatedProduct")]
    public virtual ICollection<ProductRelatedProduct> ProductRelatedProductRelatedProducts { get; } = new List<ProductRelatedProduct>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductReview> ProductReviews { get; } = new List<ProductReview>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductSparePart> ProductSparePartProducts { get; } = new List<ProductSparePart>();

    [InverseProperty("SpareProduct")]
    public virtual ICollection<ProductSparePart> ProductSparePartSpareProducts { get; } = new List<ProductSparePart>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductStockControl> ProductStockControls { get; } = new List<ProductStockControl>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductTheftProtection> ProductTheftProtections { get; } = new List<ProductTheftProtection>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductWarranty> ProductWarranties { get; } = new List<ProductWarranty>();

    [InverseProperty("Product")]
    public virtual ICollection<ProjectInventory> ProjectInventories { get; } = new List<ProjectInventory>();

    [InverseProperty("Product")]
    public virtual ICollection<ProjectInventoryExe> ProjectInventoryExes { get; } = new List<ProjectInventoryExe>();

    [InverseProperty("Product")]
    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; } = new List<PurchaseOrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<PurchaseReturnDetail> PurchaseReturnDetails { get; } = new List<PurchaseReturnDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<QuotationDetail> QuotationDetails { get; } = new List<QuotationDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<RechargeManagement> RechargeManagements { get; } = new List<RechargeManagement>();

    [InverseProperty("NewProduct")]
    public virtual ICollection<ReplacedProductInDetail> ReplacedProductInDetailNewProducts { get; } = new List<ReplacedProductInDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ReplacedProductInDetail> ReplacedProductInDetailProducts { get; } = new List<ReplacedProductInDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<ReplacementOutDetail> ReplacementOutDetails { get; } = new List<ReplacementOutDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<RmastockAdjustmentDetailSerial> RmastockAdjustmentDetailSerials { get; } = new List<RmastockAdjustmentDetailSerial>();

    [InverseProperty("Product")]
    public virtual ICollection<RmastockAdjustmentDetail> RmastockAdjustmentDetails { get; } = new List<RmastockAdjustmentDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<Rmastock> Rmastocks { get; } = new List<Rmastock>();

    [InverseProperty("Product")]
    public virtual ICollection<RmatransferDetailSerial> RmatransferDetailSerials { get; } = new List<RmatransferDetailSerial>();

    [InverseProperty("Product")]
    public virtual ICollection<RmatransferDetail> RmatransferDetails { get; } = new List<RmatransferDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<RmatransferReceive> RmatransferReceives { get; } = new List<RmatransferReceive>();

    [InverseProperty("Product")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [InverseProperty("BonusProduct")]
    public virtual ICollection<SalesOrderDetailBonu> SalesOrderDetailBonus { get; } = new List<SalesOrderDetailBonu>();

    [InverseProperty("Product")]
    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; } = new List<SalesOrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<SalesOrderHirePaymentSchedule> SalesOrderHirePaymentSchedules { get; } = new List<SalesOrderHirePaymentSchedule>();

    [InverseProperty("Product")]
    public virtual ICollection<SalesOrderHire> SalesOrderHires { get; } = new List<SalesOrderHire>();

    [InverseProperty("Product")]
    public virtual ICollection<SalesReturnDetail> SalesReturnDetails { get; } = new List<SalesReturnDetail>();

    [ForeignKey("SecondaryUnitTypeId")]
    [InverseProperty("ProductSecondaryUnitTypes")]
    public virtual UnitType? SecondaryUnitType { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<ServiceUpgradeDowngrade> ServiceUpgradeDowngrades { get; } = new List<ServiceUpgradeDowngrade>();

    [InverseProperty("Product")]
    public virtual ICollection<SpareAddOn> SpareAddOns { get; } = new List<SpareAddOn>();

    [InverseProperty("Product")]
    public virtual ICollection<StockAdjustmentDetail> StockAdjustmentDetails { get; } = new List<StockAdjustmentDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<StockInTransitDetail> StockInTransitDetails { get; } = new List<StockInTransitDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<StockTransferDetail> StockTransferDetails { get; } = new List<StockTransferDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<StockTransferInvoiceDetail> StockTransferInvoiceDetails { get; } = new List<StockTransferInvoiceDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<StockTransferReceiveDetail> StockTransferReceiveDetails { get; } = new List<StockTransferReceiveDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<TargetBuyerProduct> TargetBuyerProducts { get; } = new List<TargetBuyerProduct>();

    [InverseProperty("Product")]
    public virtual ICollection<TargetSpbuyerProduct> TargetSpbuyerProducts { get; } = new List<TargetSpbuyerProduct>();

    [InverseProperty("Product")]
    public virtual ICollection<TargetSpproduct> TargetSpproducts { get; } = new List<TargetSpproduct>();

    [InverseProperty("Product")]
    public virtual ICollection<TransferOrderDetail> TransferOrderDetails { get; } = new List<TransferOrderDetail>();

    [InverseProperty("Product")]
    public virtual ICollection<TransferStock> TransferStocks { get; } = new List<TransferStock>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ProductUnitTypes")]
    public virtual UnitType UnitType { get; set; } = null!;
}
