using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tmpSalesActivity")]
public partial class TmpSalesActivity
{
    [Key]
    public long RowId { get; set; }

    public int? CompanyId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Contact { get; set; }

    public int? Lead { get; set; }

    public int? EntryBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SalesPerson { get; set; }

    [Column("FollowerID")]
    public int? FollowerId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TeamLeader { get; set; }

    public int? CallToCustomer { get; set; }

    public int? Meeting { get; set; }

    public int? SiteVisiting { get; set; }

    public int? Email { get; set; }

    public int? CallReceived { get; set; }

    public int? InitialMeeting { get; set; }

    public int? SolutionMeeting { get; set; }

    public int? FinalNegotiation { get; set; }

    public int? Prospecting { get; set; }

    public int? ConfirmToBooking { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? SoldTotalAmount { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? CollectionAmount { get; set; }

    public int? TotalLead { get; set; }

    public int? LoginUser { get; set; }
}
