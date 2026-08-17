using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_BalanceSheetReport")]
public partial class TempBalanceSheetReport
{
    [StringLength(200)]
    public string? CustomGroupName { get; set; }

    [StringLength(100)]
    public string? BalanceType { get; set; }

    [StringLength(300)]
    public string? GroupName { get; set; }

    [StringLength(300)]
    public string? GroupCode { get; set; }

    public long? AccountsId { get; set; }

    [StringLength(300)]
    public string? AccountsName { get; set; }

    [StringLength(300)]
    public string? AccSubGroupName { get; set; }

    [StringLength(300)]
    public string? ControlAccountCode { get; set; }

    [StringLength(300)]
    public string? ControlAccountName { get; set; }

    [StringLength(300)]
    public string? SubsidiaryAccountCode { get; set; }

    [StringLength(300)]
    public string? SubsidiaryAccountName { get; set; }

    public double? Amount { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }

    [Key]
    public long RowId { get; set; }

    public double? InnerAmount { get; set; }
}
