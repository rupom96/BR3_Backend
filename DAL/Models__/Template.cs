using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Template")]
public partial class Template
{
    [Key]
    public long TemplateId { get; set; }

    public long ModuleId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string BinznessEventName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string TermsType { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DaateOfentry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Cancelled { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    [StringLength(5000)]
    [Unicode(false)]
    public string? TermDetails { get; set; }

    public long? CompanyId { get; set; }

    public long? LocaationId { get; set; }

    [ForeignKey("ModuleId")]
    [InverseProperty("Templates")]
    public virtual SecurityModule Module { get; set; } = null!;
}
