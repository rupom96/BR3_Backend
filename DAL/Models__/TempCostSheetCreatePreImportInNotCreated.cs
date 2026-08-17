using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_CostSheetCreatePreImportInNotCreated")]
public partial class TempCostSheetCreatePreImportInNotCreated
{
    [Key]
    public long Id { get; set; }

    [Column("LCNo")]
    [StringLength(50)]
    public string? Lcno { get; set; }

    [Column("LCDate", TypeName = "datetime")]
    public DateTime? Lcdate { get; set; }

    public long? PendingDays { get; set; }

    [StringLength(500)]
    public string? CompanyName { get; set; }

    public string? Address { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }
}
