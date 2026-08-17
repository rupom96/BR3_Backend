using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AppFixedValue")]
public partial class AppFixedValue
{
    [Key]
    public long AppFixedValueId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TableName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string ColumnName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string DefaultValue { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("AppFixedValues")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
