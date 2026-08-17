using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SubsidiaryAccount")]
public partial class SubsidiaryAccount
{
    [Key]
    public long SubsidiaryAccountId { get; set; }

    public int AccGroupId { get; set; }

    public long AccSubGroupId { get; set; }

    public long ControlAccountId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("AccGroupId")]
    [InverseProperty("SubsidiaryAccounts")]
    public virtual AccGroup AccGroup { get; set; } = null!;

    [ForeignKey("AccSubGroupId")]
    [InverseProperty("SubsidiaryAccounts")]
    public virtual AccSubGroup AccSubGroup { get; set; } = null!;

    [InverseProperty("SubsidiaryAccount")]
    public virtual ICollection<Account> Accounts { get; } = new List<Account>();

    [InverseProperty("SubsidiaryAccount")]
    public virtual ICollection<CashAndBankIdentification> CashAndBankIdentifications { get; } = new List<CashAndBankIdentification>();

    [ForeignKey("CompanyId")]
    [InverseProperty("SubsidiaryAccounts")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ControlAccountId")]
    [InverseProperty("SubsidiaryAccounts")]
    public virtual ControlAccount ControlAccount { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SubsidiaryAccounts")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("SubsidiaryAccounts")]
    public virtual Location Location { get; set; } = null!;
}
