using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitIncurred")]
public partial class PpmBenefitIncurred
{
    [Key]
    [Column("PPMBenefitIncurredId")]
    public long PpmbenefitIncurredId { get; set; }

    public long PackageId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfBenefit { get; set; }

    public long BuyerId { get; set; }

    public Guid? SalesOrderId { get; set; }

    public double? BenefitAmountOwn { get; set; }

    public double? PointsEarned { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? IndentId { get; set; }

    public Guid? InvoiceId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? IncurredStatus { get; set; }

    public Guid? IncurredOnInvoiceNo { get; set; }

    public Guid? SettledSalesOrderId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? CalculateOnThisInvoiceValue { get; set; }

    public double? InterimCalculatedPercent { get; set; }

    public double? InterimCalculatedAmount { get; set; }

    public double? BenefitForOthersInvoice { get; set; }

    public Guid? IncurredOnSalesOrderNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfSettlement { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("PpmBenefitIncurreds")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("IncurredOnInvoiceNo")]
    [InverseProperty("PpmBenefitIncurredIncurredOnInvoiceNoNavigations")]
    public virtual SalesInvoice? IncurredOnInvoiceNoNavigation { get; set; }

    [ForeignKey("IncurredOnSalesOrderNo")]
    [InverseProperty("PpmBenefitIncurredIncurredOnSalesOrderNoNavigations")]
    public virtual SalesOrder? IncurredOnSalesOrderNoNavigation { get; set; }

    [ForeignKey("IndentId")]
    [InverseProperty("PpmBenefitIncurreds")]
    public virtual IndentDistributor? Indent { get; set; }

    [ForeignKey("InvoiceId")]
    [InverseProperty("PpmBenefitIncurredInvoices")]
    public virtual SalesInvoice? Invoice { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmBenefitIncurreds")]
    public virtual PpmPackage Package { get; set; } = null!;

    [InverseProperty("BenefitIncurred")]
    public virtual ICollection<PpmBenefitIncurredDetail> PpmBenefitIncurredDetails { get; } = new List<PpmBenefitIncurredDetail>();

    [ForeignKey("SalesOrderId")]
    [InverseProperty("PpmBenefitIncurredSalesOrders")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [ForeignKey("SettledSalesOrderId")]
    [InverseProperty("PpmBenefitIncurredSettledSalesOrders")]
    public virtual SalesOrder? SettledSalesOrder { get; set; }
}
