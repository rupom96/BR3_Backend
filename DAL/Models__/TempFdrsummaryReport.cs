using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempFDRSummaryReport")]
public partial class TempFdrsummaryReport
{
    [StringLength(100)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    public double? CompanyId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? CompanyAddress { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? UserName { get; set; }

    public double? UserId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? BankName { get; set; }

    [Column("FDRNo")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Fdrno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OpeningDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? MaturityDate { get; set; }

    public double? Amount { get; set; }

    public double? InterestRate { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Matured { get; set; }

    [Key]
    public long RowId { get; set; }
}
