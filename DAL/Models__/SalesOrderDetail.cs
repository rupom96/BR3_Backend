using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrderDetail")]
[Index("ProductId", "UnitTypeId", "SalesOrderDetailId", "SalesOrderId", Name = "sdsad")]
[Index("ProductId", "PriceTypeId", "LocationId", "SalesOrderDetailId", "SalesOrderId", "UnitTypeId", Name = "tertret")]
public partial class SalesOrderDetail
{
    [Key]
    public Guid SalesOrderDetailId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public double InvoiceQuantity { get; set; }

    public long UnitTypeId { get; set; }

    public double Price { get; set; }

    public long? PriceTypeId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string PriceTakenBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double Cost { get; set; }

    public double? ReturnQty { get; set; }

    [Column("ReturnPricePU")]
    public double? ReturnPricePu { get; set; }

    public double? CreditNoteQty { get; set; }

    [Column("CreditNotePricePU")]
    public double? CreditNotePricePu { get; set; }

    public long? DiscountTypeId { get; set; }

    public double? Discount { get; set; }

    public long? DiscountTakenBy { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string StockInType { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? PurchaseNo { get; set; }

    public int? Bonus { get; set; }

    public double? BonusCostTotal { get; set; }

    [Column("PPMCostTotal")]
    public double? PpmcostTotal { get; set; }

    public double? SalesReturnBonus { get; set; }

    public double? Warranty { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalWarranty { get; set; }

    public double CurrencyRate { get; set; }

    public long? PackageId { get; set; }

    public long? CustomerDemandOrderDetailId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? DiscountTypeName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ProductNote { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(100)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    public double? SecondaryPrice { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? BuyerRef { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? StyleRef { get; set; }

    public long? LocationId { get; set; }

    [Column("CRM_BuyerSurveyDetailId")]
    public long? CrmBuyerSurveyDetailId { get; set; }

    public double? DeclaredPrice { get; set; }

    public double? VatAmount { get; set; }

    public int? ColOrder { get; set; }

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<ChallanOrderDetail> ChallanOrderDetails { get; } = new List<ChallanOrderDetail>();

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<ChallanReturnDetail> ChallanReturnDetails { get; } = new List<ChallanReturnDetail>();

    [ForeignKey("CrmBuyerSurveyDetailId")]
    [InverseProperty("SalesOrderDetails")]
    public virtual CrmBuyerSurveyDetail? CrmBuyerSurveyDetail { get; set; }

    [ForeignKey("DiscountTakenBy")]
    [InverseProperty("SalesOrderDetails")]
    public virtual SecurityUser? DiscountTakenByNavigation { get; set; }

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("SalesOrderDetails")]
    public virtual DiscountType? DiscountType { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("SalesOrderDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("PriceTypeId")]
    [InverseProperty("SalesOrderDetails")]
    public virtual PriceType? PriceType { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("SalesOrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<SalesDetailAdditionalInformation> SalesDetailAdditionalInformations { get; } = new List<SalesDetailAdditionalInformation>();

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<SalesDetail> SalesDetails { get; } = new List<SalesDetail>();

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderDetails")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<SalesOrderCharge> SalesOrderCharges { get; } = new List<SalesOrderCharge>();

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<SalesOrderDetailBonu> SalesOrderDetailBonus { get; } = new List<SalesOrderDetailBonu>();

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<SalesOrderDetailTax> SalesOrderDetailTaxes { get; } = new List<SalesOrderDetailTax>();

    [InverseProperty("SalesOrderDetail")]
    public virtual ICollection<SalesOrderIsp> SalesOrderIsps { get; } = new List<SalesOrderIsp>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("SalesOrderDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
