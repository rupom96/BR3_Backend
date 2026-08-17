using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_BuyerSurveyDetail_Product")]
public partial class CrmBuyerSurveyDetailProduct
{
    [Key]
    [Column("CRM_BuyerSurveyDetailProductId")]
    public long CrmBuyerSurveyDetailProductId { get; set; }

    [Column("CRM_BuyerSurveyDetailId")]
    public long CrmBuyerSurveyDetailId { get; set; }

    public long ProductId { get; set; }

    public double? Quantity { get; set; }

    public double? UnitPrice { get; set; }

    public double? TotalCost { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PropertyOwner { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? UnitCostRequired { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Existance { get; set; }

    public double? NegotiatedCost { get; set; }

    public double? AmountPaid { get; set; }

    [ForeignKey("CrmBuyerSurveyDetailId")]
    [InverseProperty("CrmBuyerSurveyDetailProducts")]
    public virtual CrmBuyerSurveyDetail CrmBuyerSurveyDetail { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CrmBuyerSurveyDetailProductsNavigation")]
    public virtual Product Product { get; set; } = null!;
}
