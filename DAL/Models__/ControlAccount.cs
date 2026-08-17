using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ControlAccount")]
[Index("CompanyId", "LocationId", Name = "NonClusteredIndex-20150505-171348")]
public partial class ControlAccount
{
    [Key]
    public long ControlAccountId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public int AccGroupId { get; set; }

    public long AccSubGroupId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AccGroupId")]
    [InverseProperty("ControlAccounts")]
    public virtual AccGroup AccGroup { get; set; } = null!;

    [ForeignKey("AccSubGroupId")]
    [InverseProperty("ControlAccounts")]
    public virtual AccSubGroup AccSubGroup { get; set; } = null!;

    [InverseProperty("ControlAccount")]
    public virtual ICollection<Account> Accounts { get; } = new List<Account>();

    [InverseProperty("ControlAccount")]
    public virtual ICollection<CashAndBankIdentification> CashAndBankIdentifications { get; } = new List<CashAndBankIdentification>();

    [ForeignKey("CompanyId")]
    [InverseProperty("ControlAccounts")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("ControlAccounts")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ControlAccounts")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("ControlAccount")]
    public virtual ICollection<SubsidiaryAccount> SubsidiaryAccounts { get; } = new List<SubsidiaryAccount>();
}
