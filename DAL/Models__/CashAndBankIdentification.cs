using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CashAndBankIdentification")]
public partial class CashAndBankIdentification
{
    [Key]
    public long IdentificationId { get; set; }

    /// <summary>
    /// Cash/Bank
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string IdentificationType { get; set; } = null!;

    public long? ControlAccountId { get; set; }

    public long? SubsidiaryAccountId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CashAndBankIdentifications")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ControlAccountId")]
    [InverseProperty("CashAndBankIdentifications")]
    public virtual ControlAccount? ControlAccount { get; set; }

    [ForeignKey("SubsidiaryAccountId")]
    [InverseProperty("CashAndBankIdentifications")]
    public virtual SubsidiaryAccount? SubsidiaryAccount { get; set; }
}
