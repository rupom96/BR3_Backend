using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Control")]
public partial class Control
{
    [Key]
    public long ControlId { get; set; }

    [StringLength(250)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime? DateOfEntry { get; set; }

    [InverseProperty("Control")]
    public virtual ICollection<Caption> Captions { get; } = new List<Caption>();

    [InverseProperty("Control")]
    public virtual ICollection<MultiLanguageCaption> MultiLanguageCaptions { get; } = new List<MultiLanguageCaption>();
}
