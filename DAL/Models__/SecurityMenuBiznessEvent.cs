using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityMenuBiznessEvent")]
public partial class SecurityMenuBiznessEvent
{
    [Key]
    public long SecurityMenuBiznessEventId { get; set; }

    public long? BiznessEventId { get; set; }

    public bool IsMenu { get; set; }

    public long? MenuId { get; set; }

    [StringLength(50)]
    public string NonFunctionalEventName { get; set; } = null!;

    [ForeignKey("BiznessEventId")]
    [InverseProperty("SecurityMenuBiznessEvents")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("MenuId")]
    [InverseProperty("SecurityMenuBiznessEvents")]
    public virtual SecurityMenu? Menu { get; set; }
}
