using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_LIMDetail")]
public partial class CostSheetLimdetail
{
    [Key]
    [Column("CostSheetLIMDetailId")]
    public long CostSheetLimdetailId { get; set; }

    public long CostSheetId { get; set; }

    [Column(TypeName = "date")]
    public DateTime Date { get; set; }

    public double? AmountPaid { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfentry { get; set; }

    public Guid? PaymentVoucherId { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetLimdetails")]
    public virtual CostSheet CostSheet { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("CostSheetLimdetails")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("PaymentVoucherId")]
    [InverseProperty("CostSheetLimdetails")]
    public virtual Voucher? PaymentVoucher { get; set; }
}
