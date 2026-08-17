using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Business")]
[Index("BuyerId", Name = "Ind")]
public partial class BuyerBusiness
{
    [Key]
    public long BuyerBusinessId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string Address1 { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Address2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Zip { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string? Mobile1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Mobile2 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Mobile3 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? BusinessNature { get; set; }

    [Column("TINNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Tinno { get; set; }

    [Column("VATNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Vatno { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TradeLicenseNo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string CompanyType { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? SalesTaxCode { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TradeLicenseValidityDate { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? OwnersName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerBusinesses")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("BuyerBusinesses")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerBusinesses")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
