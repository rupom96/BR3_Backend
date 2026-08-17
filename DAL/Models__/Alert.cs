using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Alert")]
public partial class Alert
{
    [Key]
    public long AlertId { get; set; }

    public long UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string AlertName { get; set; } = null!;

    public long DaysAllowed { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Alerts")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Alerts")]
    public virtual SecurityUser User { get; set; } = null!;
}
