using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_Freight")]
public partial class CostSheetFreight
{
    [Key]
    public long CostSheetFreightId { get; set; }

    public long CostSheetId { get; set; }

    public long FreightCompanyId { get; set; }

    public double? FreightAmount { get; set; }

    public double ExRate { get; set; }

    public double? FreightAmountS { get; set; }

    public long? FreightAccountId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? WayBillNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? WayBillDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? StockInDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? PaymentReceiveDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public Guid? FreightPaymentVoucherId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetFreights")]
    public virtual CostSheet CostSheet { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("CostSheetFreights")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("FreightAccountId")]
    [InverseProperty("CostSheetFreights")]
    public virtual Account? FreightAccount { get; set; }

    [ForeignKey("FreightCompanyId")]
    [InverseProperty("CostSheetFreights")]
    public virtual AllCompany FreightCompany { get; set; } = null!;

    [ForeignKey("FreightPaymentVoucherId")]
    [InverseProperty("CostSheetFreights")]
    public virtual Voucher? FreightPaymentVoucher { get; set; }
}
