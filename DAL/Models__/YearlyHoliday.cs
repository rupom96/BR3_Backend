using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("YearlyHoliday")]
public partial class YearlyHoliday
{
    [Key]
    public long YearlyHolidayId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime Date { get; set; }

    public long? ProjectId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("YearlyHolidays")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("YearlyHolidays")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("YearlyHolidays")]
    public virtual Project? Project { get; set; }
}
