using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VoucherConfigBackgroundDetail")]
public partial class VoucherConfigBackgroundDetail
{
    [Key]
    public long VoucherConfigBackgroundDetailId { get; set; }

    public long SelectionId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Combolist { get; set; } = null!;
}
