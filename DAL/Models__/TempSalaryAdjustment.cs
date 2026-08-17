using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_SalaryAdjustment")]
public partial class TempSalaryAdjustment
{
    [Key]
    public long RowId { get; set; }

    [StringLength(10)]
    public string? CompanyId { get; set; }

    [StringLength(500)]
    public string? CompanyName { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(100)]
    public string? Division { get; set; }

    [StringLength(100)]
    public string? Region { get; set; }

    [StringLength(100)]
    public string? BuyerName { get; set; }

    [StringLength(100)]
    public string? Code { get; set; }

    [StringLength(100)]
    public string? CollectedAmount { get; set; }

    [StringLength(100)]
    public string? AdjustmentAmount { get; set; }

    public double? Total { get; set; }

    [StringLength(100)]
    public string? Param { get; set; }

    [StringLength(100)]
    public string? BuyerId { get; set; }

    public long? UserId { get; set; }
}
