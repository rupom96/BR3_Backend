using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ComplainReceivedDetailProblem")]
[Index("ComplainReceivedId", Name = "_dta_index_ComplainReceivedDetailProblem_20_1474104292__K3_4")]
[Index("ComplainReceivedDetailId", "ComplainReceivedId", "ProblemId", Name = "hyju")]
public partial class ComplainReceivedDetailProblem
{
    [Key]
    [Column("ComplainReceivedDetailProblemID")]
    public long ComplainReceivedDetailProblemId { get; set; }

    public long ComplainReceivedDetailId { get; set; }

    public long ComplainReceivedId { get; set; }

    public long ProblemId { get; set; }

    [ForeignKey("ComplainReceivedId")]
    [InverseProperty("ComplainReceivedDetailProblems")]
    public virtual ComplainReceived ComplainReceived { get; set; } = null!;

    [ForeignKey("ComplainReceivedDetailId")]
    [InverseProperty("ComplainReceivedDetailProblems")]
    public virtual ComplainReceivedDetail ComplainReceivedDetail { get; set; } = null!;

    [ForeignKey("ProblemId")]
    [InverseProperty("ComplainReceivedDetailProblems")]
    public virtual Problem Problem { get; set; } = null!;
}
