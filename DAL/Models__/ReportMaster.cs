using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReportMaster")]
public partial class ReportMaster
{
    [Key]
    public long ReportMasterId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Title { get; set; }

    [Unicode(false)]
    public string? Query { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MenuName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MenuParentId { get; set; }

    [Column("RDLCFileName")]
    [Unicode(false)]
    public string? RdlcfileName { get; set; }
}
