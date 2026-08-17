using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempTrialBalance")]
public partial class TempTrialBalance
{
    public long? AccountId { get; set; }

    [Unicode(false)]
    public string? AccountName { get; set; }

    public long? AccGroupId { get; set; }

    [Unicode(false)]
    public string? AccGroupName { get; set; }

    public long? AccSubGroupId { get; set; }

    [Unicode(false)]
    public string? AccSubGroupName { get; set; }

    public long? ControlAccountId { get; set; }

    [Unicode(false)]
    public string? ControlAccountName { get; set; }

    public double? Debit { get; set; }

    public double? Credit { get; set; }

    [Unicode(false)]
    public string? CompanyName { get; set; }

    [Unicode(false)]
    public string? Distributor { get; set; }

    [Unicode(false)]
    public string? Address { get; set; }

    [Unicode(false)]
    public string? DistributorName { get; set; }

    public long? UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Date { get; set; }

    [Key]
    public long RowId { get; set; }
}
