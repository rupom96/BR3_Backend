using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Accounts_AnalysisHead")]
public partial class AccountsAnalysisHead
{
    [Key]
    public long AnalysisHeadId { get; set; }

    public long AnalysisGroupId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? Notes { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [InverseProperty("AnalysisHead")]
    public virtual ICollection<AccountsAnalysisHeadAssign> AccountsAnalysisHeadAssigns { get; } = new List<AccountsAnalysisHeadAssign>();

    [InverseProperty("AnalysisHead")]
    public virtual ICollection<AccountsAnalysisTransaction> AccountsAnalysisTransactions { get; } = new List<AccountsAnalysisTransaction>();

    [ForeignKey("AnalysisGroupId")]
    [InverseProperty("AccountsAnalysisHeads")]
    public virtual AccountsAnalysisGroup AnalysisGroup { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("AccountsAnalysisHeads")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("AccountsAnalysisHeads")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("AccountsAnalysisHeads")]
    public virtual Location Location { get; set; } = null!;
}
