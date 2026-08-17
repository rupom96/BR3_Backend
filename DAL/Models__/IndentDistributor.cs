using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Indent_Distributor")]
public partial class IndentDistributor
{
    [Key]
    public long IndentDistributorId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string IndentNo { get; set; } = null!;

    public long IndentTo { get; set; }

    public long IndentFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long IndentBy { get; set; }

    public long IndentRequestedBy { get; set; }

    public double IndentTotal { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    public long BuyerId { get; set; }

    public long? PaymentModeId { get; set; }

    public long? PaymentTermId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PaymentPromiseDate { get; set; }

    public long? BiznessEventTypeId { get; set; }

    public double? Discount { get; set; }

    public double? PreviousDues { get; set; }

    [Column("DateOFEntry", TypeName = "datetime")]
    public DateTime? DateOfentry { get; set; }

    public long? ProjectId { get; set; }

    public double? CurrencyRate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long? DeliveryFrom { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? InvoiceDiscountType { get; set; }

    [StringLength(200)]
    public string? PointOfDelivery { get; set; }

    [StringLength(30)]
    public string? PaymentSecurity { get; set; }

    [StringLength(30)]
    public string? PaymentType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RequiredDeliveryDate { get; set; }

    [StringLength(1)]
    public string? CarryingResponsibility { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("IndentDistributors")]
    public virtual BiznessEventType? BiznessEventType { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("IndentDistributors")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("IndentDistributorCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [InverseProperty("Indent")]
    public virtual ICollection<CollectionIndent> CollectionIndents { get; } = new List<CollectionIndent>();

    [ForeignKey("CompanyId")]
    [InverseProperty("IndentDistributorCompanies")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DeliveryFrom")]
    [InverseProperty("IndentDistributorDeliveryFromNavigations")]
    public virtual Location? DeliveryFromNavigation { get; set; }

    [ForeignKey("IndentBy")]
    [InverseProperty("IndentDistributorIndentByNavigations")]
    public virtual SecurityUser IndentByNavigation { get; set; } = null!;

    [InverseProperty("IndentDistributor")]
    public virtual ICollection<IndentDetailDistributor> IndentDetailDistributors { get; } = new List<IndentDetailDistributor>();

    [InverseProperty("Indent")]
    public virtual ICollection<IndentDetailLpurchaseInDistributor> IndentDetailLpurchaseInDistributors { get; } = new List<IndentDetailLpurchaseInDistributor>();

    [InverseProperty("Indent")]
    public virtual ICollection<IndentDetailSalesOrderDistributor> IndentDetailSalesOrderDistributors { get; } = new List<IndentDetailSalesOrderDistributor>();

    [ForeignKey("IndentFrom")]
    [InverseProperty("IndentDistributorIndentFromNavigations")]
    public virtual Company IndentFromNavigation { get; set; } = null!;

    [ForeignKey("IndentRequestedBy")]
    [InverseProperty("IndentDistributors")]
    public virtual Employee IndentRequestedByNavigation { get; set; } = null!;

    [ForeignKey("IndentTo")]
    [InverseProperty("IndentDistributorIndentToNavigations")]
    public virtual Company IndentToNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("IndentDistributorLocations")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Indent")]
    public virtual ICollection<PaymentIndent> PaymentIndents { get; } = new List<PaymentIndent>();

    [ForeignKey("PaymentModeId")]
    [InverseProperty("IndentDistributors")]
    public virtual PaymentMode? PaymentMode { get; set; }

    [ForeignKey("PaymentTermId")]
    [InverseProperty("IndentDistributors")]
    public virtual PaymentTerm? PaymentTerm { get; set; }

    [InverseProperty("Indent")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurreds { get; } = new List<PpmBenefitIncurred>();

    [ForeignKey("ProjectId")]
    [InverseProperty("IndentDistributors")]
    public virtual Project? Project { get; set; }
}
