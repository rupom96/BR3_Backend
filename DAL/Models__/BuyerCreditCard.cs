using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_CreditCard")]
[Index("BuyerId", "CreditCardNo", "NameOnCard", "ExpiryMonth", "ExpiryYear", Name = "NonClusteredIndex-20150606-160051")]
public partial class BuyerCreditCard
{
    [Key]
    public long BuyerCreditCardId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? CreditCardNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NameOnCard { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? CardAddress { get; set; }

    public int? ExpiryMonth { get; set; }

    public int? ExpiryYear { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerCreditCards")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerCreditCards")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
