using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Language")]
public partial class Language
{
    [Key]
    public long LanguageId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [InverseProperty("Language")]
    public virtual ICollection<Caption> Captions { get; } = new List<Caption>();

    [InverseProperty("Language")]
    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Languages")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("Language")]
    public virtual ICollection<HelpTextFile> HelpTextFiles { get; } = new List<HelpTextFile>();

    [InverseProperty("Language")]
    public virtual ICollection<HelpVideoFile> HelpVideoFiles { get; } = new List<HelpVideoFile>();

    [InverseProperty("Language")]
    public virtual ICollection<MultiLanguageCaption> MultiLanguageCaptions { get; } = new List<MultiLanguageCaption>();
}
