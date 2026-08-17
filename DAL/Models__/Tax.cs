using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Tax")]
public partial class Tax
{
    [Key]
    public long TaxId { get; set; }

    [StringLength(30)]
    public string TaxName { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [InverseProperty("Tax")]
    public virtual ICollection<CollectionTax> CollectionTaxes { get; } = new List<CollectionTax>();

    [InverseProperty("Tax")]
    public virtual ICollection<CorpQuotationTaxRevision> CorpQuotationTaxRevisions { get; } = new List<CorpQuotationTaxRevision>();

    [InverseProperty("Tax")]
    public virtual ICollection<CorpQuotationTax> CorpQuotationTaxes { get; } = new List<CorpQuotationTax>();

    [InverseProperty("Tax")]
    public virtual ICollection<LpurchaseInDetailTax> LpurchaseInDetailTaxes { get; } = new List<LpurchaseInDetailTax>();

    [InverseProperty("Tax")]
    public virtual ICollection<PaymentTax> PaymentTaxes { get; } = new List<PaymentTax>();

    [InverseProperty("Tax")]
    public virtual ICollection<ProductTaxVm> ProductTaxVms { get; } = new List<ProductTaxVm>();

    [InverseProperty("Tax")]
    public virtual ICollection<PurchaseOrderDetailTax> PurchaseOrderDetailTaxes { get; } = new List<PurchaseOrderDetailTax>();

    [InverseProperty("Tax")]
    public virtual ICollection<PurchaseReturnDetailTax> PurchaseReturnDetailTaxes { get; } = new List<PurchaseReturnDetailTax>();

    [InverseProperty("Tax")]
    public virtual ICollection<SalesReturnDetailTax> SalesReturnDetailTaxes { get; } = new List<SalesReturnDetailTax>();

    [InverseProperty("Tax")]
    public virtual ICollection<TaxendingBalance> TaxendingBalances { get; } = new List<TaxendingBalance>();

    [InverseProperty("Tax")]
    public virtual ICollection<TaxtreasurySubmission> TaxtreasurySubmissions { get; } = new List<TaxtreasurySubmission>();

    [InverseProperty("Tax")]
    public virtual ICollection<VataitopeningBalance> VataitopeningBalances { get; } = new List<VataitopeningBalance>();

    [InverseProperty("Tax")]
    public virtual ICollection<VattaxAdjustment> VattaxAdjustments { get; } = new List<VattaxAdjustment>();
}
