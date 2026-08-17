using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerLedgerGroupAssign")]
public partial class BuyerLedgerGroupAssign
{
    [Key]
    public long BuyerLedgerGroupAssignId { get; set; }

    public long BuyerLedgerGroupId { get; set; }

    public long BuyerId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerLedgerGroupAssigns")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("BuyerLedgerGroupId")]
    [InverseProperty("BuyerLedgerGroupAssigns")]
    public virtual BuyerLedgerGroup BuyerLedgerGroup { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerLedgerGroupAssigns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerLedgerGroupAssigns")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
