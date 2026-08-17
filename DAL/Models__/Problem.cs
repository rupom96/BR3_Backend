using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Problem")]
[Index("Name", Name = "Dc")]
[Index("ProblemId", "ProductGroupId", Name = "as")]
public partial class Problem
{
    [Key]
    public long ProblemId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string ProblemNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long ProductGroupId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Problems")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Problem")]
    public virtual ICollection<ComplainReceivedDetailProblem> ComplainReceivedDetailProblems { get; } = new List<ComplainReceivedDetailProblem>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Problems")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("Problems")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;

    [InverseProperty("Problem")]
    public virtual ICollection<ReplacementOutDetailProblem> ReplacementOutDetailProblems { get; } = new List<ReplacementOutDetailProblem>();
}
