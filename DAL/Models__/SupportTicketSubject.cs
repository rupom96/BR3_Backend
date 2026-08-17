using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SupportTicketSubject")]
public partial class SupportTicketSubject
{
    [Key]
    public long SupportTicketSubjectId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string Subject { get; set; } = null!;

    [InverseProperty("SupportTicketSubject")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();
}
