using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AccSubGroup")]
[Index("Code", "Name", "LocationId", "CompanyId", Name = "Ind")]
public partial class AccSubGroup
{
    [Key]
    public long AccSubGroupId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public int AccGroupId { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AccGroupId")]
    [InverseProperty("AccSubGroups")]
    public virtual AccGroup AccGroup { get; set; } = null!;

    [InverseProperty("AccSubGroup")]
    public virtual ICollection<Account> Accounts { get; } = new List<Account>();

    [InverseProperty("AccSubGroup")]
    public virtual ICollection<ControlAccount> ControlAccounts { get; } = new List<ControlAccount>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("AccSubGroups")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("AccSubGroups")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("AccSubGroup")]
    public virtual ICollection<SubsidiaryAccount> SubsidiaryAccounts { get; } = new List<SubsidiaryAccount>();
}
