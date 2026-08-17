using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultiLanguageCaption")]
public partial class MultiLanguageCaption
{
    [Key]
    public long MultiLanguageCaptionId { get; set; }

    public long ControlId { get; set; }

    public long LanguageId { get; set; }

    [StringLength(250)]
    public string Caption { get; set; } = null!;

    public long CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "date")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MultiLanguageCaptions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ControlId")]
    [InverseProperty("MultiLanguageCaptions")]
    public virtual Control Control { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("MultiLanguageCaptions")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("LanguageId")]
    [InverseProperty("MultiLanguageCaptions")]
    public virtual Language Language { get; set; } = null!;
}
