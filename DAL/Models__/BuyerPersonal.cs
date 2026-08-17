using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Personal")]
[Index("BuyerId", Name = "NonClusteredIndex-20150505-183632")]
public partial class BuyerPersonal
{
    [Key]
    public long BuyerPersonalId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? FatherName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SpouseName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string Address1 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Address2 { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Zip { get; set; }

    public long CountryId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string Phone { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Mobile { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime? BirthDay { get; set; }

    [Column(TypeName = "date")]
    public DateTime? Anniversary { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [Column("NIDNumber")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Nidnumber { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? JoiningDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Gender { get; set; }

    public int? FamilyMember { get; set; }

    public bool? Married { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerPersonals")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("BuyerPersonals")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerPersonals")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
