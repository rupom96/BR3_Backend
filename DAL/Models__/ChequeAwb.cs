using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChequeAWB")]
[Index("ChequeAwbid", "CollectionId", "ChequeNo", "CompanyId", "LocationId", Name = "Ind1")]
[Index("CollectionId", "ChequeNo", "BuyerId", "ChequeDate", "AdjustmentDate", "CompanyId", Name = "Ind2")]
[Index("BuyerId", "CollectionId", Name = "fshyr")]
[Index("CollectionId", "ChequeNo", Name = "serg")]
public partial class ChequeAwb
{
    [Key]
    [Column("ChequeAWBId")]
    public long ChequeAwbid { get; set; }

    public Guid CollectionId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string ChequeNo { get; set; } = null!;

    public double ChequeAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ChequeDate { get; set; }

    public long BankId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime AdjustmentDate { get; set; }

    public long BuyerId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("ChequeAwbs")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("BuyerId")]
    [InverseProperty("ChequeAwbs")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CollectionId")]
    [InverseProperty("ChequeAwbs")]
    public virtual Collection Collection { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("ChequeAwbs")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("ChequeAwbs")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ChequeAwbs")]
    public virtual Location Location { get; set; } = null!;
}
