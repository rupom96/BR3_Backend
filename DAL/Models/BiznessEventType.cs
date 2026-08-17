using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Table("BiznessEventType")]
    [Index("BiznessEventTypeId", "Name", Name = "NonClusteredIndex-20190212-111657")]
    public partial class BiznessEventType
    {
        [Key]
        public long BiznessEventTypeId { get; set; }

        [StringLength(30)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<AdjustmentRequisitionDetail> AdjustmentRequisitionDetails { get; } = new List<AdjustmentRequisitionDetail>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitions { get; } = new List<AdjustmentRequisition>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<BadStock> BadStocks { get; } = new List<BadStock>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<BadstockAdjustment> BadstockAdjustments { get; } = new List<BadstockAdjustment>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<ChallanOrder> ChallanOrders { get; } = new List<ChallanOrder>();

        //[InverseProperty("CollectionType")]
        //public virtual ICollection<Collection> Collections { get; } = new List<Collection>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<Grn> Grns { get; } = new List<Grn>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<IndentDistributor> IndentDistributors { get; } = new List<IndentDistributor>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<Limstock> Limstocks { get; } = new List<Limstock>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<LpurchaseIn> LpurchaseIns { get; } = new List<LpurchaseIn>();

        //[InverseProperty("BiznessEventTypeNavigation")]
        //public virtual ICollection<PinvoiceExport> PinvoiceExports { get; } = new List<PinvoiceExport>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

        //[InverseProperty("SalesType")]
        //public virtual ICollection<PpmPackageDetailSalesType> PpmPackageDetailSalesTypes { get; } = new List<PpmPackageDetailSalesType>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<PurchaseReturn> PurchaseReturns { get; } = new List<PurchaseReturn>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<Rmaadjustment> Rmaadjustments { get; } = new List<Rmaadjustment>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<RmastockAdjustment> RmastockAdjustments { get; } = new List<RmastockAdjustment>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<SalesInvoice> SalesInvoices { get; } = new List<SalesInvoice>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<StockAdjustment> StockAdjustments { get; } = new List<StockAdjustment>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<StockInTransit> StockInTransits { get; } = new List<StockInTransit>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<StockTransferInvoice> StockTransferInvoices { get; } = new List<StockTransferInvoice>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<StockTransferReceive> StockTransferReceives { get; } = new List<StockTransferReceive>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<StockTransfer> StockTransfers { get; } = new List<StockTransfer>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<TemplateInformation> TemplateInformations { get; } = new List<TemplateInformation>();

        //[InverseProperty("BiznessEventType")]
        //public virtual ICollection<VoucherDetail> VoucherDetails { get; } = new List<VoucherDetail>();
    }
}