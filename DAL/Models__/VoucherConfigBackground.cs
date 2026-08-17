using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VoucherConfigBackground")]
public partial class VoucherConfigBackground
{
    [Key]
    public long VoucherConfigBackgroundId { get; set; }

    public long EventId { get; set; }

    public long EventTypeId { get; set; }

    public bool Optional { get; set; }

    [StringLength(30)]
    public string Head { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string? DrCr { get; set; }

    public long SelectionId { get; set; }
}
