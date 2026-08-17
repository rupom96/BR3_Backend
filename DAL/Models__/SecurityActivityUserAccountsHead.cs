using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityActivity_UserAccountsHead")]
public partial class SecurityActivityUserAccountsHead
{
    [Key]
    [Column("SeccurityActivity_UserAccountsHeadId")]
    public long SeccurityActivityUserAccountsHeadId { get; set; }

    public long? UserId { get; set; }

    public long? AccountsId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("SecurityActivityUserAccountsHeads")]
    public virtual Account? Accounts { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityActivityUserAccountsHeads")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("SecurityActivityUserAccountsHeads")]
    public virtual SecurityUser? User { get; set; }
}
