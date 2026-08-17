using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("HelpVideoFile")]
public partial class HelpVideoFile
{
    [Key]
    public long HelpVideoFileId { get; set; }

    public long BiznessEventId { get; set; }

    [StringLength(50)]
    public string Caption { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string FilePath { get; set; } = null!;

    public long? LanguageId { get; set; }

    [ForeignKey("LanguageId")]
    [InverseProperty("HelpVideoFiles")]
    public virtual Language? Language { get; set; }
}
