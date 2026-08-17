using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferDetail")]
[Index("StockTransferId", Name = "NonClusteredIndex-20150312-132625")]
[Index("StockTransferId", "ProductId", "UnitTypeId", Name = "NonClusteredIndex-20150531-140731")]
[Index("ProductId", Name = "spid")]
public partial class StockTransferDetail
{
    [Key]
    public Guid StockTransferDetailId { get; set; }

    public Guid StockTransferId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double? DeliveredQuantity { get; set; }

    public double Cost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PurchaseNo { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? StockInType { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("StockTransferDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("StockTransferDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("StockTransferDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("StockTransferId")]
    [InverseProperty("StockTransferDetails")]
    public virtual StockTransfer StockTransfer { get; set; } = null!;

    [InverseProperty("StockTransferDetail")]
    public virtual ICollection<StockTransferDetailTax> StockTransferDetailTaxes { get; } = new List<StockTransferDetailTax>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("StockTransferDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
