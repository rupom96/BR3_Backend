using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Caption")]
public partial class Caption
{
    [Key]
    public long CaptionId { get; set; }

    public long ControlId { get; set; }

    [Column("Caption")]
    [StringLength(50)]
    [Unicode(false)]
    public string Caption1 { get; set; } = null!;

    public long CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "date")]
    public DateTime DateOfEntry { get; set; }

    public long LanguageId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Captions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ControlId")]
    [InverseProperty("Captions")]
    public virtual Control Control { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("Captions")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("LanguageId")]
    [InverseProperty("Captions")]
    public virtual Language Language { get; set; } = null!;
}
