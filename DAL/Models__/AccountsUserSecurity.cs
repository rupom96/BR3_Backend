using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Accounts_UserSecurity")]
public partial class AccountsUserSecurity
{
    [Key]
    public long AccountsUserSecurityId { get; set; }

    public long SecurityUserId { get; set; }

    public long AccountsId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ControlStatus { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("AccountsUserSecurities")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("AccountsUserSecurities")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("AccountsUserSecurityEnteredByNavigations")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("SecurityUserId")]
    [InverseProperty("AccountsUserSecuritySecurityUsers")]
    public virtual SecurityUser SecurityUser { get; set; } = null!;
}
