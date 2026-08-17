using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketStatus")]
public partial class SupportTicketStatus
{
    [Key]
    public long SupportTicketStatusId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string StatusName { get; set; } = null!;

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SupportTicketStatuses")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("SupportTicketStatus")]
    public virtual ICollection<SupportTicketComment> SupportTicketComments { get; } = new List<SupportTicketComment>();

    [InverseProperty("SupportTicketStatus")]
    public virtual ICollection<SupportTicketingChangeLog> SupportTicketingChangeLogs { get; } = new List<SupportTicketingChangeLog>();

    [InverseProperty("SupportTicketStatus")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();

    [InverseProperty("SupportTicketStatus")]
    public virtual ICollection<TicketAssign> TicketAssigns { get; } = new List<TicketAssign>();
}
