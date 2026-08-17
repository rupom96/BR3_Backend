using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerOverDueInterestLog")]
public partial class BuyerOverDueInterestLog
{
    [Key]
    public long BuyerOverDueInterestLogId { get; set; }

    public long BuyerId { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal InterestAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ProcessDate { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerOverDueInterestLogs")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerOverDueInterestLogs")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerOverDueInterestLogs")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
