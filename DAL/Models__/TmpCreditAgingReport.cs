using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tmpCreditAgingReport")]
public partial class TmpCreditAgingReport
{
    [Key]
    public Guid RowId { get; set; }

    public long BuyerId { get; set; }

    public long SlotPosition { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal Amount { get; set; }

    public long CompanyId { get; set; }

    public long UserId { get; set; }
}
