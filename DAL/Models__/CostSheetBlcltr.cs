using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_BLCLTR")]
public partial class CostSheetBlcltr
{
    [Key]
    [Column("CostSheetBLCLTRId")]
    public long CostSheetBlcltrid { get; set; }

    public long CostSheetId { get; set; }

    [Column("BLCNo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Blcno { get; set; }

    [Column("BLCInterestRate")]
    public double? BlcinterestRate { get; set; }

    [Column("BLCIntDays")]
    public int? BlcintDays { get; set; }

    [Column("BLCOtherCharge")]
    public double? BlcotherCharge { get; set; }

    [Column("BLCAmount")]
    public double? Blcamount { get; set; }

    [Column("BLCInterestAmount")]
    public double? BlcinterestAmount { get; set; }

    [Column("AcceptanceBLC")]
    public double? AcceptanceBlc { get; set; }

    [Column("AcceptanceBLCDate", TypeName = "datetime")]
    public DateTime? AcceptanceBlcdate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DocRecDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DocPurchaseDate { get; set; }

    [Column("BLCDateFrom", TypeName = "date")]
    public DateTime? BlcdateFrom { get; set; }

    [Column("BLCDateTo", TypeName = "date")]
    public DateTime? BlcdateTo { get; set; }

    [Column("BLCVoucherId")]
    public Guid? BlcvoucherId { get; set; }

    [Column("LTR")]
    public double? Ltr { get; set; }

    [Column("LTRIntRate")]
    public double? LtrintRate { get; set; }

    public double? IntAmount { get; set; }

    [Column("LTRStartDate", TypeName = "date")]
    public DateTime? LtrstartDate { get; set; }

    [Column("LTRExpDate", TypeName = "date")]
    public DateTime? LtrexpDate { get; set; }

    public long EnteredBy { get; set; }

    [Column("TROpeningVoucherId")]
    public Guid? TropeningVoucherId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BlcvoucherId")]
    [InverseProperty("CostSheetBlcltrBlcvouchers")]
    public virtual Voucher? Blcvoucher { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetBlcltrs")]
    public virtual CostSheet CostSheet { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("CostSheetBlcltrs")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("TropeningVoucherId")]
    [InverseProperty("CostSheetBlcltrTropeningVouchers")]
    public virtual Voucher? TropeningVoucher { get; set; }
}
