using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class ContraAccount
{
    [Key]
    public long ContraAccountsId { get; set; }

    public long AccountsId { get; set; }

    public long ContraId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("ContraAccountAccounts")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("ContraAccounts")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ContraId")]
    [InverseProperty("ContraAccountContras")]
    public virtual Account Contra { get; set; } = null!;
}
