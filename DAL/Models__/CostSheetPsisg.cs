using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_PSISG")]
public partial class CostSheetPsisg
{
    [Key]
    [Column("CostSheetPSISGId")]
    public long CostSheetPsisgid { get; set; }

    public long CostSheetId { get; set; }

    [Column("PSINo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Psino { get; set; }

    [Column("PSICompanyId")]
    public long PsicompanyId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? InspectionDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ShipmentDate { get; set; }

    [Column("SGDate", TypeName = "date")]
    public DateTime? Sgdate { get; set; }

    [Column("SGAmount")]
    public double? Sgamount { get; set; }

    [Column("CommittedLCReceiveDate", TypeName = "date")]
    public DateTime? CommittedLcreceiveDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [Column("SGAccountId")]
    public long? SgaccountId { get; set; }

    [Column("SGPaymentVoucherId")]
    public Guid? SgpaymentVoucherId { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetPsisgs")]
    public virtual CostSheet CostSheet { get; set; } = null!;

    [ForeignKey("PsicompanyId")]
    [InverseProperty("CostSheetPsisgs")]
    public virtual AllCompany Psicompany { get; set; } = null!;

    [ForeignKey("SgaccountId")]
    [InverseProperty("CostSheetPsisgs")]
    public virtual Account? Sgaccount { get; set; }

    [ForeignKey("SgpaymentVoucherId")]
    [InverseProperty("CostSheetPsisgs")]
    public virtual Voucher? SgpaymentVoucher { get; set; }
}
