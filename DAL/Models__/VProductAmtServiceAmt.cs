using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Keyless]
public partial class VProductAmtServiceAmt
{
    public long BuyerId { get; set; }

    public double TotalProductAmt { get; set; }

    public double TotalServiceAmt { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }
}
