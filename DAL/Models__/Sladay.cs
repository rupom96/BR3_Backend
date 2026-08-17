using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SLADays")]
public partial class Sladay
{
    [Key]
    [Column("SLADaysId")]
    public long SladaysId { get; set; }

    [Column("SLAId")]
    public long Slaid { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [ForeignKey("Slaid")]
    [InverseProperty("Sladays")]
    public virtual Sla Sla { get; set; } = null!;
}
