using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class BuyerPaymentTerm
{
    [Key]
    public long BuyerPaymentTermsId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string PaymentTerms { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long EntryBy { get; set; }
}
