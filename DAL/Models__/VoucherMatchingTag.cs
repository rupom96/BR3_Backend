using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VoucherMatching_Tag")]
public partial class VoucherMatchingTag
{
    [Key]
    public long VoucherNoFormatTagId { get; set; }

    public long EventId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Tag { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string TagDescriptoin { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }
}
