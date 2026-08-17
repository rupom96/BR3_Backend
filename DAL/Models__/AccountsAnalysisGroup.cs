using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Accounts_AnalysisGroup")]
public partial class AccountsAnalysisGroup
{
    [Key]
    public long AnalysisGroupId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [InverseProperty("AnalysisGroup")]
    public virtual ICollection<AccountsAnalysisHead> AccountsAnalysisHeads { get; } = new List<AccountsAnalysisHead>();

    [ForeignKey("CompanyId")]
    [InverseProperty("AccountsAnalysisGroups")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("AccountsAnalysisGroups")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("AccountsAnalysisGroups")]
    public virtual Location Location { get; set; } = null!;
}
