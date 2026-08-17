using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Accounts_AnalysisHeadAssign")]
public partial class AccountsAnalysisHeadAssign
{
    [Key]
    public long AccountAnalysisAssignId { get; set; }

    public long AnalysisHeadId { get; set; }

    public long AccountsId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string AnalysisLayer { get; set; } = null!;

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("AccountsAnalysisHeadAssigns")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("AnalysisHeadId")]
    [InverseProperty("AccountsAnalysisHeadAssigns")]
    public virtual AccountsAnalysisHead AnalysisHead { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("AccountsAnalysisHeadAssigns")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
