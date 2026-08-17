using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("EventLedger")]
public partial class EventLedger
{
    [Key]
    public long EventLedgerId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string EventName { get; set; } = null!;

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("EventLedgers")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("EventLedger")]
    public virtual ICollection<EventLedgerDetail> EventLedgerDetails { get; } = new List<EventLedgerDetail>();
}
