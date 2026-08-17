using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempCreditListForDashBoard")]
public partial class TempCreditListForDashBoard
{
    public long? BuyerId { get; set; }

    public long? SalesPersonId { get; set; }

    [Unicode(false)]
    public string? SalesPersonName { get; set; }

    [Unicode(false)]
    public string? DealerName { get; set; }

    public double? CheckBounceAmount { get; set; }

    public double? ActualAmount { get; set; }

    public double? NetAmount { get; set; }

    public double? CheckInHand { get; set; }

    public double? NetOutstandingAmount { get; set; }

    public double? CreditLimit { get; set; }

    public double? AllowedDays { get; set; }

    public double? CreditEnjoyed { get; set; }

    public double? LastPayment { get; set; }

    public long? UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FromDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ToDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Key]
    public long RowId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BuyerCode { get; set; }
}
