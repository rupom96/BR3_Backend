using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DevelopmentTool")]
public partial class DevelopmentTool
{
    [Key]
    public long DevelopmentToolId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string DevelopmentToolName { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }
}
