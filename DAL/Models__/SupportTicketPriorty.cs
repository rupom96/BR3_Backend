using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketPriorty")]
public partial class SupportTicketPriorty
{
    [Key]
    public long SupportTicketPriortyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Priority { get; set; } = null!;

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SupportTicketPriorties")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("SupportTicketPriorty")]
    public virtual ICollection<SupportTicketingChangeLog> SupportTicketingChangeLogs { get; } = new List<SupportTicketingChangeLog>();

    [InverseProperty("SupportTicketPriorty")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();
}
