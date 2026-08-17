using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DebitNoteDetail")]
public partial class DebitNoteDetail
{
    [Key]
    public long DebitNoteDetailId { get; set; }

    public long DebitNoteId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public long UnitTypeId { get; set; }

    public double Price { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double CurrencyRate { get; set; }

    [ForeignKey("DebitNoteId")]
    [InverseProperty("DebitNoteDetails")]
    public virtual DebitNote DebitNote { get; set; } = null!;

    [InverseProperty("DebitNoteDetail")]
    public virtual ICollection<DebitNoteDetailSerial> DebitNoteDetailSerials { get; } = new List<DebitNoteDetailSerial>();

    [ForeignKey("ProductId")]
    [InverseProperty("DebitNoteDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("DebitNoteDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
