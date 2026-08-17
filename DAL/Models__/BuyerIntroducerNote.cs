using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_IntroducerNote")]
public partial class BuyerIntroducerNote
{
    [Key]
    public long BuyerIntroducerId { get; set; }

    public long BuyerId { get; set; }

    [Column("Introducer1_Name")]
    [StringLength(30)]
    [Unicode(false)]
    public string Introducer1Name { get; set; } = null!;

    [Column("Introducer1_Address")]
    [StringLength(100)]
    [Unicode(false)]
    public string Introducer1Address { get; set; } = null!;

    [Column("Introducer1_Tel")]
    [StringLength(50)]
    [Unicode(false)]
    public string Introducer1Tel { get; set; } = null!;

    [Column("Introducer2_Name")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Introducer2Name { get; set; }

    [Column("Introducer2_Address")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Introducer2Address { get; set; }

    [Column("Introducer2_Tel")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Introducer2Tel { get; set; }

    [Column("Seconder1_Name")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Seconder1Name { get; set; }

    [Column("Seconder1_Address")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Seconder1Address { get; set; }

    [Column("Seconder1_Tel")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Seconder1Tel { get; set; }

    [Column("Seconder2_Name")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Seconder2Name { get; set; }

    [Column("Seconder2_Address")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Seconder2Address { get; set; }

    [Column("Seconder2_Tel")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Seconder2Tel { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Notes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerIntroducerNotes")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerIntroducerNotes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
