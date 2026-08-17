using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanOrderDetail")]
public partial class ChallanOrderDetail
{
    [Key]
    public long ChallanOrderDetailId { get; set; }

    public long ChallanOrderId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public double Price { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double CurrencyRate { get; set; }

    public Guid? SalesOrderDetailId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DemoReturnDate { get; set; }

    public long? DemoReferredPersonId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? DemoPurpose { get; set; }

    public double? Discount { get; set; }

    public long? UnitTypeId { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    public long? SalesDeliveryPlanId { get; set; }

    public long? LocationId { get; set; }

    public double? ReceivedQyt { get; set; }

    public long? DeliveryLocationId { get; set; }

    [ForeignKey("ChallanOrderId")]
    [InverseProperty("ChallanOrderDetails")]
    public virtual ChallanOrder ChallanOrder { get; set; } = null!;

    [InverseProperty("ChallanOrderDetail")]
    public virtual ICollection<ChallanOrderDetailSerial> ChallanOrderDetailSerials { get; } = new List<ChallanOrderDetailSerial>();

    [InverseProperty("ChallanOrderDetail")]
    public virtual ICollection<ChallanStock> ChallanStocks { get; } = new List<ChallanStock>();

    [ForeignKey("LocationId")]
    [InverseProperty("ChallanOrderDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ChallanOrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SalesDeliveryPlanId")]
    [InverseProperty("ChallanOrderDetails")]
    public virtual SalesDeliveryPlan? SalesDeliveryPlan { get; set; }

    [InverseProperty("ChallanOrderDetail")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [InverseProperty("ChallanOrderDetail")]
    public virtual ICollection<SalesOrderCharge> SalesOrderCharges { get; } = new List<SalesOrderCharge>();

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("ChallanOrderDetails")]
    public virtual SalesOrderDetail? SalesOrderDetail { get; set; }

    [InverseProperty("ChallanOrderDetail")]
    public virtual ICollection<SalesOrderDetailTax> SalesOrderDetailTaxes { get; } = new List<SalesOrderDetailTax>();

    [InverseProperty("ChallanOrderDetail")]
    public virtual ICollection<SalesReturnDetailTax> SalesReturnDetailTaxes { get; } = new List<SalesReturnDetailTax>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ChallanOrderDetails")]
    public virtual UnitType? UnitType { get; set; }
}
