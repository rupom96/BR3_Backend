using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("WeeklyHoliday")]
public partial class WeeklyHoliday
{
    [Key]
    public long WeeklyHolidayId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string WeekName { get; set; } = null!;

    public int Year { get; set; }

    public long? ProjectId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("WeeklyHolidays")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("WeeklyHolidays")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("WeeklyHolidays")]
    public virtual Project? Project { get; set; }
}
