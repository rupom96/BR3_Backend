using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketType")]
public partial class SupportTicketType
{
    [Key]
    public long SupportTicketTypeId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string TypeName { get; set; } = null!;

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SupportTicketTypes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("SupportTicketType")]
    public virtual ICollection<SupportTicketingChangeLog> SupportTicketingChangeLogs { get; } = new List<SupportTicketingChangeLog>();

    [InverseProperty("SupportTicketType")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();
}
