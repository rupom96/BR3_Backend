using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DebitNoteDetailSerial")]
public partial class DebitNoteDetailSerial
{
    [Key]
    public long DebitNoteDetailSerialId { get; set; }

    public long DebitNoteDetailId { get; set; }

    public long DebitNoteId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("DebitNoteId")]
    [InverseProperty("DebitNoteDetailSerials")]
    public virtual DebitNote DebitNote { get; set; } = null!;

    [ForeignKey("DebitNoteDetailId")]
    [InverseProperty("DebitNoteDetailSerials")]
    public virtual DebitNoteDetail DebitNoteDetail { get; set; } = null!;
}
