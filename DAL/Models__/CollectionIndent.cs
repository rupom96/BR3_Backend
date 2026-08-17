using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Collection_Indent")]
public partial class CollectionIndent
{
    [Key]
    public Guid CollectionIndentId { get; set; }

    public Guid CollectionId { get; set; }

    public long IndentId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string IndentNo { get; set; } = null!;

    public double IndentTotal { get; set; }

    public double PreviousDue { get; set; }

    public double PaidAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullPaid { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CollectionId")]
    [InverseProperty("CollectionIndents")]
    public virtual Collection Collection { get; set; } = null!;

    [ForeignKey("IndentId")]
    [InverseProperty("CollectionIndents")]
    public virtual IndentDistributor Indent { get; set; } = null!;
}
