using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tmpTrialBalance")]
public partial class TmpTrialBalance
{
    [Key]
    [Column("tmpTrialBalanceId")]
    public long TmpTrialBalanceId { get; set; }

    [Column("tmpAccountId")]
    public long? TmpAccountId { get; set; }

    [Column("tmpDescription")]
    [StringLength(250)]
    [Unicode(false)]
    public string? TmpDescription { get; set; }

    [Column("tmpDebit")]
    public double? TmpDebit { get; set; }

    [Column("tmpCredit")]
    public double? TmpCredit { get; set; }

    [Column("tmpOB")]
    public double? TmpOb { get; set; }

    [Column("tmpUser")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TmpUser { get; set; }

    [Column("tmpDate", TypeName = "datetime")]
    public DateTime? TmpDate { get; set; }

    [Column("tmpBalance")]
    public double? TmpBalance { get; set; }

    [Column("CompanyID")]
    public long? CompanyId { get; set; }
}
