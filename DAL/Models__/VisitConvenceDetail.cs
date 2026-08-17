using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VisitConvenceDetail")]
public partial class VisitConvenceDetail
{
    [Key]
    public long VisitConvenceDetailId { get; set; }

    public long VisitConvenceId { get; set; }

    public long VisitExecutionDetailId { get; set; }

    public double VisitCostTotal { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("VisitConvenceDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("VisitConvenceId")]
    [InverseProperty("VisitConvenceDetails")]
    public virtual VisitConvence VisitConvence { get; set; } = null!;

    [ForeignKey("VisitExecutionDetailId")]
    [InverseProperty("VisitConvenceDetails")]
    public virtual VisitExecutionDetail VisitExecutionDetail { get; set; } = null!;
}
