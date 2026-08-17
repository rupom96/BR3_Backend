using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityMenu_VersionExecuted")]
public partial class SecurityMenuVersionExecuted
{
    [Key]
    public long SecurityMenuVersionExecutedId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string VersionNumber { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ExecutionDate { get; set; }
}
