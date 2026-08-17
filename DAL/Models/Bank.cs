using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;


public class Bank
{
    [Key]
    public long BankId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string BankName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? AccountNo { get; set; }
    public long? AccountsId { get; set; }
    [StringLength(50)]
    [Unicode(false)]
    public string Address1 { get; set; } = null!;
    [StringLength(10)]
    public string? Address2 { get; set; }
    public long CountryId { get; set; }
    [StringLength(20)]
    [Unicode(false)]
    public string? Fax { get; set; }
    [StringLength(30)]
    [Unicode(false)]
    public string Phone { get; set; } = null!;
    [StringLength(40)]
    [Unicode(false)]
    public string Email { get; set; } = null!;
    [StringLength(30)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }
    [StringLength(30)]
    [Unicode(false)]
    public string? CellPhone { get; set; }
    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }
    [StringLength(1)]
    [Unicode(false)]
    public string? InterestMarge { get; set; }
    [Column("LCAccount")]
    public long? Lcaccount { get; set; }
    [Column("LTRAccount")]
    public long? Ltraccount { get; set; }
    public long? DutyAccount { get; set; }
    public bool ChequeSendingBank { get; set; }
    public long CompanyId { get; set; }
    public long EnteredBy { get; set; }
    public long? PrincipalBankId { get; set; }
    public long? AsBankId { get; set; }
    public long? EMIAccount { get; set; }
    public long? BankChargeAccount { get; set; }


}
