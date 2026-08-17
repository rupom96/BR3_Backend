using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Reason")]
public partial class Reason
{
    [Key]
    public long ReasonId { get; set; }

    public long BiznessEventId { get; set; }

    [Column("Reason")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Reason1 { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ReasonDetail { get; set; }

    public long? CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("Reasons")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("Reasons")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("Reasons")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("Reason")]
    public virtual ICollection<SalesReturn> SalesReturns { get; } = new List<SalesReturn>();
}
