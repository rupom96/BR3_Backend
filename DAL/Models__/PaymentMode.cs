using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PaymentMode")]
[Index("Name", "LocationId", "CompanyId", Name = "NLC")]
[Index("PaymentModeId", "Name", "LocationId", "CompanyId", Name = "NonClusteredIndex-20150531-135035")]
public partial class PaymentMode
{
    [Key]
    public long PaymentModeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? TreatmentStaus { get; set; }

    [InverseProperty("PaymentMode")]
    public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

    [InverseProperty("PaymentMode")]
    public virtual ICollection<ChallanOrder> ChallanOrders { get; } = new List<ChallanOrder>();

    [InverseProperty("CollectionMode")]
    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

    [ForeignKey("CompanyId")]
    [InverseProperty("PaymentModes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("PaymentMode")]
    public virtual ICollection<CorpQuotationRevision> CorpQuotationRevisions { get; } = new List<CorpQuotationRevision>();

    [InverseProperty("PaymentMode")]
    public virtual ICollection<CorpQuotation> CorpQuotations { get; } = new List<CorpQuotation>();

    [InverseProperty("PaymentMode")]
    public virtual ICollection<CreditCollectionMonitoring> CreditCollectionMonitorings { get; } = new List<CreditCollectionMonitoring>();

    [ForeignKey("EntryBy")]
    [InverseProperty("PaymentModes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("PaymentMode")]
    public virtual ICollection<IndentDistributor> IndentDistributors { get; } = new List<IndentDistributor>();

    [ForeignKey("LocationId")]
    [InverseProperty("PaymentModes")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Mfsmode")]
    public virtual ICollection<MobileWalletTransaction> MobileWalletTransactions { get; } = new List<MobileWalletTransaction>();

    [InverseProperty("PaymentMode")]
    public virtual ICollection<PinvoiceExport> PinvoiceExports { get; } = new List<PinvoiceExport>();

    [InverseProperty("PaymentMode")]
    public virtual ICollection<SecurityActivityUserBgpm> SecurityActivityUserBgpms { get; } = new List<SecurityActivityUserBgpm>();
}
