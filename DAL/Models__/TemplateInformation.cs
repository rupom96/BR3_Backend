using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TemplateInformation")]
public partial class TemplateInformation
{
    [Key]
    public long TemplateInfoId { get; set; }

    public long? BiznessEventId { get; set; }

    public long? BiznessEventTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TemplateTitle { get; set; } = null!;

    [Unicode(false)]
    public string TemplateDetails { get; set; } = null!;

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("TemplateInformations")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("TemplateInformations")]
    public virtual BiznessEventType? BiznessEventType { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TemplateInformations")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("TemplateInformations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("TemplateInformations")]
    public virtual Location Location { get; set; } = null!;
}
