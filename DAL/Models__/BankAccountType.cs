using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BankAccountType")]
public partial class BankAccountType
{
    [Key]
    [Column("batID")]
    public long BatId { get; set; }

    [Column("batName")]
    [StringLength(50)]
    [Unicode(false)]
    public string BatName { get; set; } = null!;

    public long CompanyId { get; set; }

    [InverseProperty("AccountTypeNavigation")]
    public virtual ICollection<BuyerFinancial> BuyerFinancials { get; } = new List<BuyerFinancial>();

    [ForeignKey("CompanyId")]
    [InverseProperty("BankAccountTypes")]
    public virtual Company Company { get; set; } = null!;
}
