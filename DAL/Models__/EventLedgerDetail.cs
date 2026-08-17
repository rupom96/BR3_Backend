using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("EventLedgerDetail")]
public partial class EventLedgerDetail
{
    [Key]
    public long EventLedgerDetailId { get; set; }

    public long EventLedgerId { get; set; }

    public long BuyerId { get; set; }

    public long AccountsId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OpeningDate { get; set; }

    public double OpeningBalance { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("EventLedgerDetails")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("BuyerId")]
    [InverseProperty("EventLedgerDetails")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("EventLedgerDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("EventLedgerId")]
    [InverseProperty("EventLedgerDetails")]
    public virtual EventLedger EventLedger { get; set; } = null!;
}
