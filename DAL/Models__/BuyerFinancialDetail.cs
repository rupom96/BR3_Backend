using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Financial_Detail")]
public partial class BuyerFinancialDetail
{
    [Key]
    public long BuyerFinancialDetailId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string InvoiceNoM { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime InvoiceDate { get; set; }

    public double Amount { get; set; }
}
