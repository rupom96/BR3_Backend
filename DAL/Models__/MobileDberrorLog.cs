using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Mobile_DBErrorLog")]
public partial class MobileDberrorLog
{
    [Key]
    [Column("DBErrorLogId")]
    public long DberrorLogId { get; set; }

    public string? Message { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileDberrorLogs")]
    public virtual Company Company { get; set; } = null!;
}
