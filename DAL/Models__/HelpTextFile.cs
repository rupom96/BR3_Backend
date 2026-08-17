using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("HelpTextFile")]
public partial class HelpTextFile
{
    [Key]
    public long HelpFileTextId { get; set; }

    public long BiznessEventId { get; set; }

    [StringLength(50)]
    public string Caption { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string FilePath { get; set; } = null!;

    public long LanguageId { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("HelpTextFiles")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("LanguageId")]
    [InverseProperty("HelpTextFiles")]
    public virtual Language Language { get; set; } = null!;
}
