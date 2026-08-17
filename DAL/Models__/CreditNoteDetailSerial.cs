using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CreditNoteDetailSerial")]
[Index("CreditNoteDetailSerialId", "CreditNoteDetailId", "SerialNo", Name = "NonClusteredIndex-20150531-134209")]
[Index("SerialNo", Name = "NonClusteredIndex-20150531-134220")]
public partial class CreditNoteDetailSerial
{
    [Key]
    public long CreditNoteDetailSerialId { get; set; }

    public long CreditNoteDetailId { get; set; }

    public long CreditNoteId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CreditNoteId")]
    [InverseProperty("CreditNoteDetailSerials")]
    public virtual CreditNote CreditNote { get; set; } = null!;

    [ForeignKey("CreditNoteDetailId")]
    [InverseProperty("CreditNoteDetailSerials")]
    public virtual CreditNoteDetail CreditNoteDetail { get; set; } = null!;
}
