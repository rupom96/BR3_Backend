using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_Ins")]
public partial class CostSheetIn
{
    [Key]
    public long CostSheetInsId { get; set; }

    public long CostSheetId { get; set; }

    public long InsuranceComapnyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CoverNoteNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Mode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Transit { get; set; }

    [Column("VFrom")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Vfrom { get; set; }

    [Column("VTo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Vto { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Conditions { get; set; } = null!;

    [Column("PIAmount")]
    public double Piamount { get; set; }

    public double ExRate { get; set; }

    public double InsuredAmount { get; set; }

    public double? MarineRate { get; set; }

    [Column("ICRate")]
    public double? Icrate { get; set; }

    public double? MarineAmount { get; set; }

    public double? WarRate { get; set; }

    public double? WarAmount { get; set; }

    public double TotalPremium { get; set; }

    public double? Vat { get; set; }

    public double? VatAmount { get; set; }

    [Column("SDAmount")]
    public double? Sdamount { get; set; }

    public double GrandTotal { get; set; }

    public double? Commission { get; set; }

    public double? CommAmount { get; set; }

    public double PayableAmount { get; set; }

    public double? RefundableAmount { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryTime { get; set; }

    public long? PayableAccount { get; set; }

    public Guid? InsuranceAdvanceVoucherId { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetIns")]
    public virtual CostSheet CostSheet { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("CostSheetIns")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("InsuranceAdvanceVoucherId")]
    [InverseProperty("CostSheetIns")]
    public virtual Voucher? InsuranceAdvanceVoucher { get; set; }

    [ForeignKey("InsuranceComapnyId")]
    [InverseProperty("CostSheetIns")]
    public virtual AllCompany InsuranceComapny { get; set; } = null!;

    [ForeignKey("PayableAccount")]
    [InverseProperty("CostSheetIns")]
    public virtual Account? PayableAccountNavigation { get; set; }
}
