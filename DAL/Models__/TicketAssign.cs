using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TicketAssign")]
public partial class TicketAssign
{
    [Key]
    public long TicketAssignId { get; set; }

    public long? SupportTicketingId { get; set; }

    public long? ExistingAssign { get; set; }

    public long? AssignTo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? InternalNote { get; set; }

    public long? SupportTicketStatusId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AssignDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndTime { get; set; }

    [ForeignKey("AssignTo")]
    [InverseProperty("TicketAssignAssignToNavigations")]
    public virtual Employee? AssignToNavigation { get; set; }

    [ForeignKey("ExistingAssign")]
    [InverseProperty("TicketAssignExistingAssignNavigations")]
    public virtual Employee? ExistingAssignNavigation { get; set; }

    [ForeignKey("SupportTicketStatusId")]
    [InverseProperty("TicketAssigns")]
    public virtual SupportTicketStatus? SupportTicketStatus { get; set; }

    [ForeignKey("SupportTicketingId")]
    [InverseProperty("TicketAssigns")]
    public virtual SupportTicketing? SupportTicketing { get; set; }
}
