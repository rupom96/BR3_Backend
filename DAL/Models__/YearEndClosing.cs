using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("YearEndClosing")]
public partial class YearEndClosing
{
    [Key]
    public long YearEndClosingId { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? Year { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? Month { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? Day { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? ProcessDate { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? ProcessTime { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? User { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    public double? ClosingStock { get; set; }

    [Column("LPurchase")]
    public double? Lpurchase { get; set; }

    [Column("LIRStock")]
    public double? Lirstock { get; set; }

    public double? CurrentStock { get; set; }

    [Column("RMAStock")]
    public double? Rmastock { get; set; }

    public double? BadStock { get; set; }

    public double? CurrentIncome { get; set; }

    public Guid? VoucherId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("YearEndClosings")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("YearEndClosings")]
    public virtual Company? Company { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("YearEndClosings")]
    public virtual Voucher? Voucher { get; set; }
}
