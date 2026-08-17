using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ThinksToDo")]
public partial class ThinksToDo
{
    [Key]
    [Column("ThinksTodoID")]
    public long ThinksTodoId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Subject { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AlertDateTime { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Remainder { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Active { get; set; } = null!;

    public double? AlertDuration { get; set; }

    public long EntryBy { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ThinksToDos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("ThinksToDos")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ThinksToDos")]
    public virtual Location Location { get; set; } = null!;
}
