using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReplacementOutDetailProblem")]
public partial class ReplacementOutDetailProblem
{
    [Key]
    [Column("ReplacementOutDetailProblemID")]
    public long ReplacementOutDetailProblemId { get; set; }

    public long ReplacementOutDetailId { get; set; }

    public long ReplacementOutId { get; set; }

    public long ProblemId { get; set; }

    [ForeignKey("ProblemId")]
    [InverseProperty("ReplacementOutDetailProblems")]
    public virtual Problem Problem { get; set; } = null!;
}
